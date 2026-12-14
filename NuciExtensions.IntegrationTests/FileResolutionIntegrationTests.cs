using System;
using System.IO;

using FluentAssertions;

using NUnit.Framework;

namespace NuciExtensions.IntegrationTests
{
    /// <summary>
    /// End-to-end scenarios for file resolution through the process PATH, using portable temporary
    /// directories so the behaviour is verified on any host regardless of the machine's own PATH.
    /// </summary>
    [TestFixture]
    [NonParallelizable]
    public sealed class FileResolutionIntegrationTests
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
        public void GivenAnExecutablePlacedOnThePathVariable_WhenCheckingWhetherItExists_ThenTrueIsReturned()
        {
            string fileName = "nucilandia-tool";
            File.WriteAllText(Path.Combine(temporaryDirectory.FullName, fileName), string.Empty);

            FileExtensions.ExistsInPathVariable(fileName).Should().BeTrue();
        }

        [Test]
        public void GivenTwoDirectoriesOnThePathVariable_WhenCheckingForAFileInTheSecond_ThenTrueIsReturned()
        {
            DirectoryInfo secondaryDirectory = Directory.CreateTempSubdirectory();
            string fileName = "nucilandia-tool";

            try
            {
                File.WriteAllText(Path.Combine(secondaryDirectory.FullName, fileName), string.Empty);
                Environment.SetEnvironmentVariable(
                    "PATH",
                    string.Concat(
                        temporaryDirectory.FullName,
                        Path.PathSeparator,
                        secondaryDirectory.FullName));

                FileExtensions.ExistsInPathVariable(fileName).Should().BeTrue();
            }
            finally
            {
                secondaryDirectory.Delete(true);
            }
        }

        [Test]
        public void GivenAFileAbsentFromThePathVariable_WhenCheckingWhetherItExists_ThenFalseIsReturned()
        {
            FileExtensions.ExistsInPathVariable("definitely-not-present-tool").Should().BeFalse();
        }

        [Test]
        public void GivenAnEmptyPathVariable_WhenCheckingForAFile_ThenFalseIsReturned()
        {
            Environment.SetEnvironmentVariable("PATH", string.Empty);

            FileExtensions.ExistsInPathVariable("nucilandia-tool").Should().BeFalse();
        }

        [Test]
        public void GivenANullPathVariable_WhenCheckingForAFile_ThenFalseIsReturned()
        {
            Environment.SetEnvironmentVariable("PATH", null);

            FileExtensions.ExistsInPathVariable("nucilandia-tool").Should().BeFalse();
        }

        [Test]
        public void GivenAFullyQualifiedPath_WhenCheckingWhetherItExists_ThenTrueIsReturnedRegardlessOfPath()
        {
            Environment.SetEnvironmentVariable("PATH", null);

            string filePath = Path.Combine(temporaryDirectory.FullName, "nucilandia-tool");
            File.WriteAllText(filePath, string.Empty);

            FileExtensions.ExistsInPathVariable(filePath).Should().BeTrue();
        }

        [Test]
        public void GivenANullFileName_WhenCheckingWhetherItExists_ThenAnArgumentNullExceptionIsThrown()
        {
            Action act = () => FileExtensions.ExistsInPathVariable(null!);

            act.Should().Throw<ArgumentNullException>();
        }
    }
}
