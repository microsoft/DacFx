# Microsoft.Build.Sql.Templates

SQL projects templates for a new project and a sample code analysis rule.

📗 Learn more about SQL projects at https://learn.microsoft.com/sql/tools/sql-database-projects/sql-database-projects

## Installing the templates

The templates are available on [NuGet](https://www.nuget.org/packages/Microsoft.Build.Sql.Templates/).  To install the templates, run the following command:

```bash
dotnet new install Microsoft.Build.Sql.Templates
```

Microsoft.Build.Sql projects and code analysis rules can be created using the `mssqlproj` and `sqlcodeanalysis` templates, respectively. Both projects require .NET SDK 8 or higher.

The SQL project template also supports the existing `sqlproj` short name. Prefer `mssqlproj` to avoid ambiguity when other installed template packages also use `sqlproj`.

## Using the templates

### SQL project

By default, the template pins the Microsoft.Build.Sql version in the `.sqlproj` file using `<Project Sdk="Microsoft.Build.Sql/<version>">` and does not create a `global.json`.

Creating a new project "AdventureWorks" (`-n` or `--name`):

```bash
dotnet new mssqlproj -n "AdventureWorks"
```

To pin the SQL build SDK version in a new `global.json` instead, use `--use-global-json`:

```bash
dotnet new mssqlproj -n "AdventureWorks" --use-global-json
```

This creates a `.sqlproj` using `<Project Sdk="Microsoft.Build.Sql">` and a sibling `global.json` with the version under `msbuild-sdks`. It does not merge entries into existing files or search parent directories for a `global.json`. If a different `global.json` already exists at the output path, `dotnet new` refuses to overwrite it unless `--force` is specified; do not use `--force` to merge settings.

For an existing repository or solution, merge the generated `msbuild-sdks` entry into its root `global.json` and remove the generated project-level file. This preserves existing .NET SDK settings and makes the SQL build SDK version available when building the solution.

SDK versions are managed separately from NuGet Central Package Management: use `global.json` for a shared SQL build SDK version, not `Directory.Packages.props`.

Displaying help information for the SQL project template (`-h`):

```bash
dotnet new mssqlproj -h
```


Creating a new project "AdventureWorksLT" for Azure SQL Database (`-tp` or `--target-platform`):

```bash
dotnet new mssqlproj -n "AdventureWorksLT" -tp "SqlAzureV12"
```

Creating a new project "AdventureWorks" with a `.gitignore` file (-g):

```bash
dotnet new mssqlproj -n "AdventureWorks" -g
```

### New sample code analysis rule

Creating a new sample code analysis rule "WaitForDelay" (`-n` or `--name`):

```bash
dotnet new sqlcodeanalysis -n "WaitForDelay"
```

Displaying help information for the SQL code analysis template (`-h`):

```bash
dotnet new sqlcodeanalysis -h
```


## Building the templates

If you want to customize or contribute to the templates, you will need to build and install the templates locally. The following instructions will help you get started.

The templates automatically generate a nupkg on build. To build and install the nupkg locally, run the following command:

```bash
dotnet build
dotnet new install bin/Debug/Microsoft.Build.Sql.Templates.1.0.0.nupkg
```

To uninstall the templates

```bash
dotnet new uninstall Microsoft.Build.Sql.Templates
```


## Resources

- [Primary documentation](https://aka.ms/sqlprojects)
- [CI/CD workflow samples](https://aka.ms/sqlprojects-samples)
- [GitHub repository](https://github.com/microsoft/dacfx)