using AwesomeAssertions;
using SkyEditor.Core;
using SkyEditor.Core.FileTypes;
using SkyEditor.Core.MenuItems;
using SkyEditor.IO.Binary;
using SkyEditor.IO.FileSystem;
using Xunit;

namespace SkyEditor.Core.Tests.MenuItems
{
    public class EditorViewModelTests
    {
        private sealed class TestModule(params IFileType[] fileTypes) : SkyEditorModule
        {
            public override IEnumerable<IFileType> FileTypes { get; } = fileTypes;
        }

        private class BaseTestFileType(
            bool canLoad = true,
            bool canLoadDirectory = false,
            bool supportsDirectories = false,
            List<string>? extensions = null,
            List<string>? evaluationOrder = null) : FileTypeBase<string>
        {
            public override string Name => GetType().Name;
            public override List<string> FileExtensions { get; } = extensions ?? ["nds"];
            public override List<string> FileMimeTypes { get; } = ["application/octet-stream"];
            public override bool SupportsDirectories => supportsDirectories;

            public override Task<bool> CanLoad(BinaryFile file)
            {
                evaluationOrder?.Add(Name);
                return Task.FromResult(canLoad);
            }

            public override Task<string> Load(BinaryFile file)
            {
                return Task.FromResult(Name);
            }

            public override Task<bool> CanLoadDirectory(string path, IFileSystem fileSystem)
            {
                evaluationOrder?.Add(Name);
                return Task.FromResult(canLoadDirectory);
            }

            public override Task<string> LoadDirectory(string path, IFileSystem fileSystem)
            {
                return Task.FromResult(Name);
            }
        }

        private class DerivedTestFileType(
            bool canLoad = true,
            bool canLoadDirectory = false,
            bool supportsDirectories = false,
            List<string>? extensions = null,
            List<string>? evaluationOrder = null)
            : BaseTestFileType(canLoad, canLoadDirectory, supportsDirectories, extensions, evaluationOrder)
        {
        }

        private sealed class GrandchildTestFileType(
            bool canLoad = true,
            bool canLoadDirectory = false,
            bool supportsDirectories = false,
            List<string>? extensions = null,
            List<string>? evaluationOrder = null)
            : DerivedTestFileType(canLoad, canLoadDirectory, supportsDirectories, extensions, evaluationOrder)
        {
        }

        private class SiblingTestFileType(
            bool canLoad = true,
            List<string>? extensions = null,
            List<string>? evaluationOrder = null)
            : FileTypeBase<string>
        {
            public override string Name => GetType().Name;
            public override List<string> FileExtensions { get; } = extensions ?? ["nds"];
            public override List<string> FileMimeTypes { get; } = ["application/octet-stream"];

            public override Task<bool> CanLoad(BinaryFile file)
            {
                evaluationOrder?.Add(Name);
                return Task.FromResult(canLoad);
            }

            public override Task<string> Load(BinaryFile file) => Task.FromResult(Name);
        }

        [Fact]
        public async Task OpenFile_EvaluatesDerivedFileTypeBeforeBase_WhenBaseRegisteredFirst()
        {
            var evaluationOrder = new List<string>();
            var baseType = new BaseTestFileType(canLoad: true, evaluationOrder: evaluationOrder);
            var derivedType = new DerivedTestFileType(canLoad: true, evaluationOrder: evaluationOrder);

            var editor = new EditorViewModel();
            editor.RegisterModule(new TestModule(baseType, derivedType));

            var opened = await editor.OpenFile(new byte[] { 1, 2, 3 }, "game.nds");

            opened.Should().BeTrue();
            evaluationOrder.Should().Equal(nameof(DerivedTestFileType));
            editor.OpenFiles.Should().ContainSingle();
            editor.OpenFiles[0].FileType.Should().BeSameAs(derivedType);
        }

        [Fact]
        public async Task OpenFile_EvaluatesMultiLevelInheritanceFromMostDerivedToBase()
        {
            var evaluationOrder = new List<string>();
            var baseType = new BaseTestFileType(canLoad: true, evaluationOrder: evaluationOrder);
            var derivedType = new DerivedTestFileType(canLoad: false, evaluationOrder: evaluationOrder);
            var grandchildType = new GrandchildTestFileType(canLoad: false, evaluationOrder: evaluationOrder);

            var editor = new EditorViewModel();
            editor.RegisterModule(new TestModule(baseType, derivedType, grandchildType));

            var opened = await editor.OpenFile(new byte[] { 1, 2, 3 }, "game.nds");

            opened.Should().BeTrue();
            evaluationOrder.Should().Equal(
                nameof(GrandchildTestFileType),
                nameof(DerivedTestFileType),
                nameof(BaseTestFileType));
            editor.OpenFiles.Should().ContainSingle();
            editor.OpenFiles[0].FileType.Should().BeSameAs(baseType);
        }

        [Fact]
        public async Task OpenFile_StillPrioritizesMatchingExtensionBeforeInheritance()
        {
            var evaluationOrder = new List<string>();
            var baseMatchingExt = new BaseTestFileType(canLoad: true, extensions: ["nds"], evaluationOrder: evaluationOrder);
            var grandchildOtherExt = new GrandchildTestFileType(canLoad: true, extensions: ["bin"], evaluationOrder: evaluationOrder);

            var editor = new EditorViewModel();
            editor.RegisterModule(new TestModule(grandchildOtherExt, baseMatchingExt));

            var opened = await editor.OpenFile(new byte[] { 1, 2, 3 }, "game.nds");

            opened.Should().BeTrue();
            evaluationOrder.Should().Equal(nameof(BaseTestFileType));
            editor.OpenFiles.Should().ContainSingle();
            editor.OpenFiles[0].FileType.Should().BeSameAs(baseMatchingExt);
        }

        [Fact]
        public async Task OpenFile_PreservesRegistrationOrderForSameInheritanceDepth()
        {
            var evaluationOrder = new List<string>();
            var firstType = new BaseTestFileType(canLoad: false, evaluationOrder: evaluationOrder);
            var secondType = new SiblingTestFileType(canLoad: true, evaluationOrder: evaluationOrder);

            var editor = new EditorViewModel();
            editor.RegisterModule(new TestModule(firstType, secondType));

            var opened = await editor.OpenFile(new byte[] { 1, 2, 3 }, "game.nds");

            opened.Should().BeTrue();
            evaluationOrder.Should().Equal(nameof(BaseTestFileType), nameof(SiblingTestFileType));
            editor.OpenFiles[0].FileType.Should().BeSameAs(secondType);
        }

        [Fact]
        public async Task OpenDirectory_EvaluatesDerivedFileTypeBeforeBase_WhenBaseRegisteredFirst()
        {
            var evaluationOrder = new List<string>();
            var baseType = new BaseTestFileType(canLoadDirectory: true, supportsDirectories: true, evaluationOrder: evaluationOrder);
            var derivedType = new DerivedTestFileType(canLoadDirectory: true, supportsDirectories: true, evaluationOrder: evaluationOrder);

            var editor = new EditorViewModel();
            editor.RegisterModule(new TestModule(baseType, derivedType));

            var opened = await editor.OpenDirectory("rom_dir", new InMemoryFileSystem());

            opened.Should().BeTrue();
            evaluationOrder.Should().Equal(nameof(DerivedTestFileType));
            editor.OpenFiles.Should().ContainSingle();
            editor.OpenFiles[0].FileType.Should().BeSameAs(derivedType);
        }
    }
}
