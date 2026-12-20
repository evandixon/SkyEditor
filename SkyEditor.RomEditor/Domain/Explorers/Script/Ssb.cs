using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using SkyEditor.RomEditor.CustomEncoding;
using SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes;
using SkyEditor.RomEditor.Domain.Explorers.Script.SsbScriptTypes.Commands;
using System.Reflection;

namespace SkyEditor.RomEditor.Domain.Explorers.Script
{
    public partial class Ssb
    {
        public Ssb()
        {
            CurrentCommandInfo = GetSkyCommandInfo();
        }

        public List<LogicalCommand> Commands { get; set; } = new List<LogicalCommand>();
        public List<string> Constants { get; set; } = new List<string>();
        public List<string> English { get; set; } = new List<string>();
        public List<string> French { get; set; } = new List<string>();
        public List<string> German { get; set; } = new List<string>();
        public List<string> Italian { get; set; } = new List<string>();
        public List<string> Spanish { get; set; } = new List<string>();
        public bool IsMultiLang { get; set; }

        private List<int> UnreferencedConstantIndexes { get; set; } = new List<int>();
        private List<int> UnreferencedStringIndexes { get; set; } = new List<int>();
        private List<int> AvailableConstantIndexes { get; set; } = new List<int>();
        private List<int> AvailableStringIndexes { get; set; } = new List<int>();
        private List<RawCommand> GotoTargetCommands { get; set; } = new List<RawCommand>();

        public static async Task<Ssb> OpenFile(string filename, IFileSystem provider)
        {
            using var file = new BinaryFile(filename, provider);
            return await OpenFile(file).ConfigureAwait(false);
        }

        public static async Task<Ssb> OpenFile(IBinaryDataAccessor f)
        {
            var ssb = new Ssb();

            int offset = 0;
            int numConstants = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int numStrings = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int stringTableOffset = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int sizeConstants = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int sizeEnglish = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int sizeFrench = 0;
            int sizeGerman = 0;
            int sizeItalian = 0;
            int sizeSpanish = 0;

            int dataBlockOffset = offset + 2;
            int checkWord = await f.ReadInt16Async(dataBlockOffset).ConfigureAwait(false);
            ssb.IsMultiLang = f.Length > (dataBlockOffset + checkWord * 2 + sizeEnglish * 2 + checkWord * 2);

            if (ssb.IsMultiLang)
            {
                sizeFrench = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
                sizeGerman = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
                sizeItalian = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
                sizeSpanish = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
                dataBlockOffset = offset;
            }
            else
            {
                offset += 2;
            }

            int dataWordLength = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;
            int numGroups = await f.ReadInt16Async(offset).ConfigureAwait(false); offset += 2;

            var groupDefinitions = new List<CommandGroup>();
            var groupPointerDictionary = new Dictionary<int, List<CommandGroup>>();
            for (int count = 0; count < numGroups; count++)
            {
                int ptrScript = 0xC + (await f.ReadInt16Async(offset).ConfigureAwait(false)) * 2; offset += 2;
                ushort type = await f.ReadUInt16Async(offset).ConfigureAwait(false); offset += 2;
                ushort unknownGroupData = await f.ReadUInt16Async(offset).ConfigureAwait(false); offset += 2;

                var g = new CommandGroup { Type = type, Unknown = unknownGroupData };
                groupDefinitions.Add(g);

                if (!groupPointerDictionary.TryGetValue(ptrScript, out var list))
                {
                    list = new List<CommandGroup>();
                    groupPointerDictionary[ptrScript] = list;
                }
                list.Add(g);
            }

            int commandOffset = offset;

            // Load Strings
            int stringStart = dataBlockOffset + stringTableOffset * 2;
            await LoadStringListAsync(numConstants, stringStart, f, ssb.Constants, true).ConfigureAwait(false);

            stringStart = dataBlockOffset + stringTableOffset * 2 + sizeConstants * 2;
            await LoadStringListAsync(numStrings, stringStart, f, ssb.English, false).ConfigureAwait(false);

            if (ssb.IsMultiLang)
            {
                stringStart += sizeEnglish * 2;
                await LoadStringListAsync(numStrings, stringStart, f, ssb.French, false).ConfigureAwait(false);

                stringStart += sizeFrench * 2;
                await LoadStringListAsync(numStrings, stringStart, f, ssb.German, false).ConfigureAwait(false);

                stringStart += sizeGerman * 2;
                await LoadStringListAsync(numStrings, stringStart, f, ssb.Italian, false).ConfigureAwait(false);

                stringStart += sizeItalian * 2;
                await LoadStringListAsync(numStrings, stringStart, f, ssb.Spanish, false).ConfigureAwait(false);
            }

            ssb.UnreferencedConstantIndexes = Enumerable.Range(0, ssb.Constants.Count).ToList();
            ssb.UnreferencedStringIndexes = Enumerable.Range(0, ssb.English.Count).ToList();

            // Load commands
            var rawCommands = new List<RawCommand>();
            var commandLocations = new Dictionary<int, int>();
            int currentCommandStart = commandOffset;
            var gotoPhysicalPointers = new List<int>();
            while (currentCommandStart < dataWordLength * 2 + dataBlockOffset)
            {
                if (groupPointerDictionary.TryGetValue(currentCommandStart, out var groups))
                {
                    foreach (var item in groups)
                    {
                        item.CommandNumber = (ushort)rawCommands.Count;
                    }
                }

                commandLocations[rawCommands.Count] = ssb.IsMultiLang
                    ? (currentCommandStart - 0x12) / 2
                    : (currentCommandStart - 0xC) / 2;

                ushort commandId = await f.ReadUInt16Async(currentCommandStart).ConfigureAwait(false);
                int paramSize = ssb.CurrentCommandInfo.First(d => d.CommandID == commandId).ParameterCount;
                var cmdParams = new List<ushort>(paramSize);
                for (int i = 1; i <= paramSize; i++)
                {
                    cmdParams.Add(await f.ReadUInt16Async(currentCommandStart + i * 2).ConfigureAwait(false));
                }
                var newCmd = ssb.CreateCommand(commandId, cmdParams);
                rawCommands.Add(newCmd);
                currentCommandStart += paramSize * 2 + 2;

                if (ssb.GotoTargetCommands.Contains(newCmd))
                {
                    foreach (var prop in newCmd.GetType().GetProperties())
                    {
                        foreach (var attribute in prop.GetCustomAttributes(true))
                        {
                            if (attribute is CommandParameterAttribute paramAttr && prop.PropertyType == typeof(GotoTarget))
                            {
                                ushort physical = newCmd.Params[paramAttr.Index];
                                if (!gotoPhysicalPointers.Contains(physical))
                                {
                                    gotoPhysicalPointers.Add(physical);
                                }
                            }
                        }
                    }
                }
            }

            // Process pass 1
            var processPass1 = new List<LogicalCommand>();
            var gotoLabelIndexes = new Dictionary<int, int>();
            ushort groupIndex = 0;
            int gotoIndex = 0;
            for (int count = 0; count < rawCommands.Count; count++)
            {
                var group = groupDefinitions.FirstOrDefault(g => g.CommandNumber == count);
                if (group != null)
                {
                    processPass1.Add(new GroupLabel { GroupIndex = groupIndex, Type = group.Type, Unknown = group.Unknown });
                    groupIndex++;
                }

                if (gotoPhysicalPointers.Contains(commandLocations[count]))
                {
                    processPass1.Add(new GotoLabel { Name = GetPass1GotoLabelName(gotoIndex) });
                    gotoLabelIndexes[count] = processPass1.Count - 1;
                    gotoIndex++;
                }
                processPass1.Add(rawCommands[count]);
            }

            foreach (var item in processPass1)
            {
                if (item is RawCommand rawCmd && ssb.GotoTargetCommands.Contains(rawCmd))
                {
                    foreach (var prop in rawCmd.GetType().GetProperties())
                    {
                        foreach (var attribute in prop.GetCustomAttributes(true))
                        {
                            if (attribute is CommandParameterAttribute paramAttr && prop.PropertyType == typeof(GotoTarget))
                            {
                                ushort rawAddress = rawCmd.Params[paramAttr.Index];
                                int rawCommandIndex = commandLocations.First(i => i.Value == rawAddress).Key;
                                int labelIndex = gotoLabelIndexes[rawCommandIndex];
                                prop.SetValue(rawCmd, new GotoTarget { LabelName = GetPass1GotoLabelName(labelIndex) });
                            }
                        }
                    }
                }
            }

            ssb.Commands = processPass1;
            return ssb;
        }

        private static string GetPass1GotoLabelName(int labelIndex) => $"Goto-{labelIndex}";

        public byte[] ToByteArray()
        {
            AvailableConstantIndexes = new List<int>();
            AvailableStringIndexes = new List<int>();

            bool constantRemove = true;
            for (int count = Constants.Count - 1; count >= 0; count--)
            {
                if (constantRemove)
                {
                    if (UnreferencedConstantIndexes.Contains(count))
                    {
                        constantRemove = false;
                    }
                    else
                    {
                        Constants.RemoveAt(count);
                    }
                }
                else if (!UnreferencedConstantIndexes.Contains(count))
                {
                    Constants[count] = string.Empty;
                    AvailableConstantIndexes.Add(count);
                }
            }

            bool stringRemove = true;
            for (int count = English.Count - 1; count >= 0; count--)
            {
                if (stringRemove)
                {
                    if (UnreferencedStringIndexes.Contains(count))
                    {
                        stringRemove = false;
                    }
                    else
                    {
                        English.RemoveAt(count);
                        if (IsMultiLang)
                        {
                            French.RemoveAt(count);
                            German.RemoveAt(count);
                            Italian.RemoveAt(count);
                            Spanish.RemoveAt(count);
                        }
                    }
                }
                else if (!UnreferencedStringIndexes.Contains(count))
                {
                    English[count] = string.Empty;
                    if (IsMultiLang)
                    {
                        French[count] = string.Empty;
                        German[count] = string.Empty;
                        Italian[count] = string.Empty;
                        Spanish[count] = string.Empty;
                    }
                    AvailableStringIndexes.Add(count);
                }
            }

            var rawCommands = new List<RawCommand>();
            int rawCommandPointerTmp = 0;
            var groupDefinitions = new List<CommandGroup>();
            var gotoLabels = new Dictionary<string, int>();
            var gotoRawPointers = new Dictionary<int, int>();
            var gotoCommandData = new Dictionary<RawCommand, PropertyInfo>();

            foreach (var cmd in Commands)
            {
                if (cmd is RawCommand rawCmd)
                {
                    rawCommands.Add(rawCmd);
                    rawCommandPointerTmp += 1 + rawCmd.Params.Count;

                    foreach (var prop in rawCmd.GetType().GetProperties())
                    {
                        foreach (var attribute in prop.GetCustomAttributes(true))
                        {
                            if (attribute is CommandParameterAttribute && prop.PropertyType == typeof(GotoTarget))
                            {
                                gotoCommandData.Add(rawCmd, prop);
                            }
                        }
                    }
                }
                else if (cmd is GotoLabel gotoLabel)
                {
                    gotoLabels.Add(gotoLabel.Name, rawCommands.Count);
                    gotoRawPointers.Add(rawCommands.Count, rawCommandPointerTmp);
                }
                else if (cmd is GroupLabel groupLabel)
                {
                    groupDefinitions.Add(new CommandGroup
                    {
                        CommandNumber = (ushort)rawCommands.Count,
                        Type = groupLabel.Type,
                        Unknown = groupLabel.Unknown
                    });
                }
            }

            foreach (var item in gotoCommandData)
            {
                foreach (var attribute in item.Value.GetCustomAttributes(true))
                {
                    if (attribute is CommandParameterAttribute paramAttr)
                    {
                        var target = (GotoTarget)item.Value.GetValue(item.Key)!;
                        int logicalPointer = gotoLabels[target.LabelName];
                        int physicalPointer = gotoRawPointers[logicalPointer];
                        item.Key.Params[paramAttr.Index] = (ushort)physicalPointer;
                    }
                }
            }

            var groupsSection = new List<byte>();
            var commandsSection = new List<byte>();
            int commandOffset = 2 + 3 * groupDefinitions.Count;
            for (int count = 0; count < rawCommands.Count; count++)
            {
                var item = rawCommands[count];
                byte[] buffer = GetCommandBytes(item);
                commandsSection.AddRange(buffer);

                var group = groupDefinitions.FirstOrDefault(g => g.CommandNumber == count);
                if (group != null)
                {
                    groupsSection.AddRange(BitConverter.GetBytes((ushort)commandOffset));
                    groupsSection.AddRange(BitConverter.GetBytes(group.Type));
                    groupsSection.AddRange(BitConverter.GetBytes(group.Unknown));
                }

                commandOffset += buffer.Length / 2;
            }

            var data = new List<byte>();
            data.AddRange(BitConverter.GetBytes((ushort)((groupsSection.Count + commandsSection.Count) / 2 + 2)));
            data.AddRange(BitConverter.GetBytes((ushort)groupDefinitions.Count));
            data.AddRange(groupsSection);
            data.AddRange(commandsSection);

            var constantsTable = GenerateStringTable(Constants, 0);
            ushort constantsWords = (ushort)(constantsTable.Count / 2);
            var englishTable = GenerateStringTable(English, constantsWords);
            var frenchTable = GenerateStringTable(French, constantsWords);
            var germanTable = GenerateStringTable(German, constantsWords);
            var italianTable = GenerateStringTable(Italian, constantsWords);
            var spanishTable = GenerateStringTable(Spanish, constantsWords);

            var header = new List<byte>();
            header.AddRange(BitConverter.GetBytes((ushort)Constants.Count));
            header.AddRange(BitConverter.GetBytes((ushort)English.Count));
            ushort tableOffset = Constants.Count == 0
                ? (ushort)(data.Count / 2)
                : (ushort)(data.Count / 2 + Constants.Count * 2);
            header.AddRange(BitConverter.GetBytes(tableOffset));
            header.AddRange(BitConverter.GetBytes((ushort)(constantsTable.Count / 2)));
            header.AddRange(BitConverter.GetBytes((ushort)(englishTable.Count / 2)));
            if (IsMultiLang)
            {
                header.AddRange(BitConverter.GetBytes((ushort)(frenchTable.Count / 2)));
                header.AddRange(BitConverter.GetBytes((ushort)(germanTable.Count / 2)));
                header.AddRange(BitConverter.GetBytes((ushort)(italianTable.Count / 2)));
                header.AddRange(BitConverter.GetBytes((ushort)(spanishTable.Count / 2)));
            }
            else
            {
                header.AddRange(new byte[] { 0, 0 });
            }

            var result = new List<byte>();
            result.AddRange(header);
            result.AddRange(data);
            result.AddRange(constantsTable);
            result.AddRange(englishTable);
            result.AddRange(frenchTable);
            result.AddRange(germanTable);
            result.AddRange(italianTable);
            result.AddRange(spanishTable);
            return result.ToArray();
        }

        public async Task Save(string filename, IFileSystem provider)
        {
            await provider.WriteAllBytesAsync(filename, ToByteArray()).ConfigureAwait(false);
        }

        private static async Task LoadStringListAsync(int numStrings, int stringStart, IBinaryDataAccessor f, List<string> target, bool isConstantTable)
        {
            var encoding = new Pmd2StringEncoding();
            int stringPosition = stringStart;
            if (!isConstantTable)
            {
                stringPosition += 2 * numStrings;
            }
            for (int count = 0; count < numStrings; count++)
            {
                string s = await f.ReadNullTerminatedStringAsync(stringPosition, encoding).ConfigureAwait(false);
                stringPosition += encoding.GetByteCount(s) + 1;
                target.Add(s);
            }
        }

        private static List<byte> GenerateStringTable(List<string> sourceDictionary, ushort sizeConstantsWords)
        {
            var encoding = new Pmd2StringEncoding();
            var stringSection = new List<byte>();
            var pointerSection = new List<byte>();
            ushort offset = (ushort)(sourceDictionary.Count * 2 + sizeConstantsWords * 2);
            foreach (var rawItem in sourceDictionary)
            {
                string item = rawItem ?? string.Empty;
                pointerSection.AddRange(BitConverter.GetBytes(offset));
                byte[] buffer = encoding.GetBytes(item.Replace("\r\n", "\n"));
                stringSection.AddRange(buffer);
                stringSection.Add(0);
                offset = (ushort)(offset + buffer.Length + 1);
            }

            if (stringSection.Count % 2 == 1)
            {
                stringSection.Add(0);
            }

            var result = new List<byte>(pointerSection.Count + stringSection.Count);
            result.AddRange(pointerSection);
            result.AddRange(stringSection);
            return result;
        }

        public static bool IsOfType(string? filename)
        {
            return filename?.EndsWith(".ssb", StringComparison.OrdinalIgnoreCase) ?? false;
        }
    }
}
