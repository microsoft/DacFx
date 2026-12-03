// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using NUnit.Framework;
using NuGet.Packaging;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

namespace Microsoft.Build.Sql.Tests
{
    [TestFixture]
    public sealed class TemplateTests : DotnetTestBase
    {
        private const string TemplatesPackageId = "Microsoft.Build.Sql.Templates";

        /// <summary>
        /// Gets the path to the locally built Microsoft.Build.Sql.Templates nupkg file.
        /// </summary>
        private static string GetLocalTemplatePackagePath()
        {
            var packageFiles = Directory.GetFiles(LocalNugetSource, $"{TemplatesPackageId}.*.nupkg");
            if (packageFiles.Length == 0)
            {
                throw new FileNotFoundException($"Could not find {TemplatesPackageId} package in {LocalNugetSource}. Make sure to build the Microsoft.Build.Sql.Templates project first.");
            }
            // Return the first matching package (there should typically be only one)
            return packageFiles[0];
        }

        /// <summary>
        /// Installs the template package from locally built nupkg for use by tests
        /// </summary>
        [OneTimeSetUp]
        public void ClassSetup()
        {
            base.EnvironmentSetup();

            string templatePackagePath = GetLocalTemplatePackagePath();
            TestContext.WriteLine($"Installing template from: {templatePackagePath}");

            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand($"new install \"{templatePackagePath}\"", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "Template install failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);
        }

        /// <summary>
        /// Uninstalls the template package after all tests have run
        /// </summary>
        [OneTimeTearDown]
        public void ClassCleanup()
        {
            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand($"new uninstall {TemplatesPackageId}", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "Template uninstall failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);
        }

        [Test]
        [Description("Verifies installation of the template")]
        public void VerifyTemplateInstallation()
        {
            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand("new --list", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "dotnet new sqlproj failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);

            // Verify our template is in the list of installed templates
            StringAssert.Contains("SQL Server Database Project", stdOutput);
        }

        [Test]
        [Description("Verifies database project template")]
        public void VerifySqlprojTemplate()
        {
            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand("new sqlproj", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "dotnet new sqlproj failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);

            // Default project name is the name of the folder
            FileAssert.Exists(Path.Combine(this.WorkingDirectory, "VerifySqlprojTemplate.sqlproj"));
        }

        [TestCase("sqlproj", false)]
        [TestCase("mssqlproj", false)]
        [TestCase("sqlproj", true)]
        [TestCase("mssqlproj", true)]
        [Description("Verifies SDK version placement for both SQL project aliases and version modes")]
        public void VerifySqlprojTemplateWithCustomName(string shortName, bool useGlobalJson)
        {
            string stdOutput, stdError;
            string options = useGlobalJson ? " --use-global-json" : "";
            int exitCode = this.RunGenericDotnetCommand($"new {shortName} --name ThisTestProject{options}", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, $"dotnet new {shortName} failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);

            string projectFilePath = Path.Combine(this.WorkingDirectory, "ThisTestProject", "ThisTestProject.sqlproj");
            FileAssert.Exists(projectFilePath);
            var doc = XDocument.Load(projectFilePath);
            Assert.IsNull(doc.Root!.Element("Sdk"), "The SDK must be specified on the Project element.");
            string globalJsonPath = Path.Combine(Path.GetDirectoryName(projectFilePath)!, "global.json");
            using var packageReader = new PackageArchiveReader(GetLocalTemplatePackagePath());
            string expectedVersion = packageReader.GetIdentity().Version.ToNormalizedString();
            if (useGlobalJson)
            {
                Assert.AreEqual("Microsoft.Build.Sql", doc.Root!.Attribute("Sdk")?.Value);
                FileAssert.Exists(globalJsonPath);
                using var globalJson = JsonDocument.Parse(File.ReadAllText(globalJsonPath));
                Assert.AreEqual(expectedVersion,
                    globalJson.RootElement.GetProperty("msbuild-sdks").GetProperty("Microsoft.Build.Sql").GetString(),
                    "global.json must contain the SDK version stamped into the template package.");
            }
            else
            {
                Assert.AreEqual($"Microsoft.Build.Sql/{expectedVersion}", doc.Root.Attribute("Sdk")?.Value,
                    "The project must contain the SDK version stamped into the template package.");
                FileAssert.DoesNotExist(globalJsonPath);
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        [Description("Verifies existing global.json settings are preserved")]
        public void VerifySqlprojTemplateWithExistingGlobalJson(bool useGlobalJson)
        {
            string outputDirectory = Path.Combine(this.WorkingDirectory, "ThisTestProject");
            Directory.CreateDirectory(outputDirectory);
            string globalJsonPath = Path.Combine(outputDirectory, "global.json");
            const string existingSettings = "{\"sdk\":{\"version\":\"8.0.100\"},\"msbuild-sdks\":{\"Other.Sdk\":\"1.2.3\"}}";
            File.WriteAllText(globalJsonPath, existingSettings);

            string options = useGlobalJson ? " --use-global-json" : "";
            int exitCode = this.RunGenericDotnetCommand(
                $"new mssqlproj --name ThisTestProject --output ThisTestProject{options}", out string stdOutput, out string stdError);

            Assert.AreEqual(existingSettings, File.ReadAllText(globalJsonPath),
                "The template must not overwrite or merge an existing global.json.");
            string projectFilePath = Path.Combine(outputDirectory, "ThisTestProject.sqlproj");
            if (useGlobalJson)
            {
                Assert.AreNotEqual(0, exitCode, "Conflicting global.json content must require explicit overwrite.");
                StringAssert.Contains("global.json", stdOutput + stdError);
                FileAssert.DoesNotExist(projectFilePath);
            }
            else
            {
                Assert.AreEqual(0, exitCode, "dotnet new mssqlproj failed with error " + stdError);
                Assert.AreEqual(string.Empty, stdError);
                FileAssert.Exists(projectFilePath);
            }
        }

        [Test]
        [Description("Verifies database project template with specific target platform")]
        public void VerifySqlprojTemplateWithTargetPlatform()
        {
            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand("new sqlproj --target-platform SqlAzureV12", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "dotnet new sqlproj failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);

            this.DatabaseProjectName = "VerifySqlprojTemplateWithTargetPlatform";
            this.VerifyTargetPlatform("SqlAzureV12");
        }

        [Test]
        [Description("Verifies the database project template includes a valid project GUID")]
        public void VerifySqlprojTemplateIncludesProjectGuid()
        {
            string stdOutput, stdError;
            int exitCode = this.RunGenericDotnetCommand("new sqlproj", out stdOutput, out stdError);
            Assert.AreEqual(0, exitCode, "dotnet new sqlproj failed with error " + stdError);
            Assert.AreEqual(string.Empty, stdError);

            // Verify the project GUID is present and valid in the generated .sqlproj file
            string projectFilePath = Path.Combine(this.WorkingDirectory, "VerifySqlprojTemplateIncludesProjectGuid.sqlproj");
            FileAssert.Exists(projectFilePath);

            // Parse as XML to properly extract the ProjectGuid element
            var doc = XDocument.Load(projectFilePath);
            var projectGuidElement = doc.Descendants("ProjectGuid").FirstOrDefault();

            Assert.IsNotNull(projectGuidElement, "ProjectGuid element should exist in the .sqlproj file");
            Assert.IsNotEmpty(projectGuidElement!.Value, "ProjectGuid should not be empty");

            // Verify the value is a valid GUID format
            Assert.IsTrue(
                Guid.TryParse(projectGuidElement!.Value, out Guid parsedGuid),
                $"ProjectGuid value '{projectGuidElement!.Value}' is not a valid GUID format");

            Assert.AreNotEqual(Guid.Empty, parsedGuid, "ProjectGuid should not be an empty GUID");
        }
    }
}