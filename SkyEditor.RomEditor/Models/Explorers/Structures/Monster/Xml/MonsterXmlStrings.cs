using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace SkyEditor.RomEditor.Models.Explorers.Structures.Monster.Xml
{
    public sealed class MonsterXmlStrings : IXmlSerializable
    {
        public Dictionary<string, (string Name, string Category)> Languages { get; } = new();

        public XmlSchema? GetSchema() => null;

        public void ReadXml(XmlReader reader)
        {
            if (reader.IsEmptyElement)
            {
                reader.ReadStartElement();
                return;
            }

            reader.ReadStartElement();
            while (reader.NodeType == XmlNodeType.Element)
            {
                string lang = reader.Name;
                string name = string.Empty;
                string category = string.Empty;

                if (!reader.IsEmptyElement)
                {
                    reader.ReadStartElement();
                    while (reader.NodeType == XmlNodeType.Element)
                    {
                        if (reader.Name == "Name") name = reader.ReadElementContentAsString();
                        else if (reader.Name == "Category") category = reader.ReadElementContentAsString();
                        else reader.Skip();
                    }
                    reader.ReadEndElement();
                }
                else
                {
                    reader.ReadStartElement();
                }

                Languages[lang] = (name, category);
            }
            reader.ReadEndElement();
        }

        public void WriteXml(XmlWriter writer)
        {
            foreach (var (lang, (name, category)) in Languages)
            {
                writer.WriteStartElement(lang);
                writer.WriteElementString("Name", name);
                writer.WriteElementString("Category", category);
                writer.WriteEndElement();
            }
        }
    }
}
