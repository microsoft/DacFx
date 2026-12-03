# New SDK-style SQL project with Microsoft.Build.Sql

## Build

By default, the Microsoft.Build.Sql version is pinned in the `<Project>` element's `Sdk` attribute as `Microsoft.Build.Sql/<version>`; update the version after `/` to change the SQL build SDK version.

If you created this project with `--use-global-json`, it instead uses `<Project Sdk="Microsoft.Build.Sql">` and pins the version in the generated `global.json` under `msbuild-sdks`. Update that entry to change the SQL build SDK version.

The template does not merge existing `global.json` files. For an existing repository or solution, merge the `msbuild-sdks` entry into its root `global.json` and remove the generated project-level file. This preserves existing .NET SDK settings and makes the SQL build SDK version available when building the solution.

To build the project, run the following command:

```bash
dotnet build
```

🎉 Congrats! You have successfully built the project and now have a `dacpac` to deploy anywhere.

## Publish

To publish the project, the SqlPackage CLI or the SQL Database Projects extension for VS Code is required. The following command will publish the project to a local SQL Server instance:

```bash
sqlpackage /Action:Publish /SourceFile:bin/Debug/SqlProject1.dacpac /TargetServerName:localhost /TargetDatabaseName:SqlProject1
```

Learn more about authentication and other options for SqlPackage here: https://aka.ms/sqlpackage-ref

### Install SqlPackage CLI

If you would like to use the command-line utility SqlPackage.exe for deploying the `dacpac`, you can obtain it as a dotnet tool.  The tool is available for Windows, macOS, and Linux.

```bash
dotnet tool install -g microsoft.sqlpackage
```
