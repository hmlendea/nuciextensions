using System;
using System.IO;

using NUnit.Framework;

namespace NuciExtensions.UnitTests
{
    [TestFixture]
    public sealed class FileExtensionsTests
    {
        private string originalPathVariable = string.Empty;
        private DirectoryInfo temporaryDirectory = null!;

        [SetUp]
        public void SetUp()
        {
            string? pathVariable = Environment.GetEnvironmentVariable("PATH");

            if (pathVariable is not null)
            {
                originalPathVariable = pathVariable;
            }

            temporaryDirectory = Directory.CreateTempSubdirectory();
            Environment.SetEnvironmentVariable("PATH", temporaryDirectory.FullName);
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                Environment.SetEnvironmentVariable("PATH", originalPathVariable);
            }
            finally
            {
                if (temporaryDirectory.Exists)
                {
                    temporaryDirectory.Delete(true);
                }
            }
        }

        [Test]
        public void GivenAFileInThePathVariable_WhenCheckingWhetherItExists_ThenTrueIsReturned()
        {
            string fileName = Path.GetRandomFileName();
            File.WriteAllText(
                Path.Combine(temporaryDirectory.FullName, fileName),
                string.Empty);

            Assert.That(FileExtensions.ExistsInPathVariable(fileName));
        }

        [Test]
        [TestCase("test.exe")]
        [TestCase("script.sh")]
        [TestCase("app")]
        [TestCase("file.txt")]
        public void GivenAFileInThePathVariable_WhenCheckingWhetherItExists_ThenTrueIsReturned_Parameterised(string fileName)
        {
            File.WriteAllText(
                Path.Combine(temporaryDirectory.FullName, fileName),
                string.Empty);

            Assert.That(FileExtensions.ExistsInPathVariable(fileName));
        }

        [Test]
        public void GivenAnExistingFilePath_WhenCheckingWhetherItExists_ThenTrueIsReturned()
        {
            string filePath = Path.Combine(
                temporaryDirectory.FullName,
                Path.GetRandomFileName());
            File.WriteAllText(filePath, string.Empty);

            Assert.That(FileExtensions.ExistsInPathVariable(filePath));
        }

        [Test]
        [TestCase("test.exe")]
        [TestCase("script.sh")]
        [TestCase("app")]
        [TestCase("file.txt")]
        public void GivenAnExistingFilePath_WhenCheckingWhetherItExists_ThenTrueIsReturned_Parameterised(string fileName)
        {
            string filePath = Path.Combine(temporaryDirectory.FullName, fileName);
            File.WriteAllText(filePath, string.Empty);

            Assert.That(FileExtensions.ExistsInPathVariable(filePath));
        }

        [Test]
        public void GivenAMissingFile_WhenCheckingWhetherItExists_ThenFalseIsReturned()
        {
            string fileName = Path.GetRandomFileName();

            Assert.That(!FileExtensions.ExistsInPathVariable(fileName));
        }

        [Test]
        public void GivenAnEmptyPathVariable_WhenCheckingForAMissingFile_ThenFalseIsReturned()
        {
            string fileName = Path.GetRandomFileName();
            Environment.SetEnvironmentVariable("PATH", string.Empty);

            Assert.That(!FileExtensions.ExistsInPathVariable(fileName));
        }

        [Test]
        public void GivenANullPathVariable_WhenCheckingForAMissingFile_ThenFalseIsReturned()
        {
            string fileName = Path.GetRandomFileName();
            Environment.SetEnvironmentVariable("PATH", null);

            Assert.That(!FileExtensions.ExistsInPathVariable(fileName));
        }

        [Test]
        public void GivenANullFileName_WhenCheckingWhetherItExists_ThenAnArgumentNullExceptionIsThrown()
        {
            string? fileName = null;

            Assert.That(
                () => FileExtensions.ExistsInPathVariable(fileName!),
                Throws.TypeOf<ArgumentNullException>());
        }
    }
}
