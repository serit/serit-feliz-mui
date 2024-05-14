#r "nuget: Fun.Build, 1.1.2"
#r "nuget: Fake.IO.FileSystem, 6.0.0"

open System
open System.IO
open Fake.IO
open Fake.IO.FileSystemOperators
open Fun.Build

let apiKey = Environment.GetEnvironmentVariable "MUI_NUGET_KEY"
let pacakgeOutput = __SOURCE_DIRECTORY__ </> "artifacts" </> "package" </> "release"

let solutionFile = "mui.sln"
let deployDir = Path.getFullName "deploy"
let reportDir = Path.getFullName "reports"
let docsPath = Path.getFullName "docs-old/"

let restoreStage =
    stage "Restore" {
        run "dotnet tool restore"
        run $"dotnet restore --locked-mode %s{solutionFile} -tl"
    }

let clean (input: string seq) =
    async {
        input
        |> Seq.iter (fun dir ->
            if Directory.Exists(dir) then
                Directory.Delete(dir, true)
        )
    }

pipeline "BundleDebug" {
    workingDir __SOURCE_DIRECTORY__
    stage "Clean" {run (clean [|"deploy"; "reports"|])}
    restoreStage
    stage "Install" {run "pnpm i"}
    stage "Build" {
        workingDir docsPath
        run "dotnet fable --noCache -s -o .build --run vite build -c ../vite.config.js"
    }

    runIfOnlySpecified true
}
pipeline "Bundle" {
    workingDir __SOURCE_DIRECTORY__
    stage "Clean" {run (clean [|"deploy"; "reports"|])}
    restoreStage
    stage "Install" {run "pnpm i"}
    stage "CheckFormat" {run "dotnet fantomas docs-old build.fsx --check"}
    stage "Build" {
        workingDir docsPath
        run "dotnet fable --noCache -s -o .build --run vite build -c ../vite.config.js"
    }

    runIfOnlySpecified true
}

pipeline "Watch" {
    workingDir __SOURCE_DIRECTORY__
    stage "Clean" {run (clean [|"deploy"; "reports"|])}
    restoreStage
    stage "Install" {run "pnpm i"}
    stage "Docs" {
        workingDir docsPath
        run "dotnet fable watch -s -o .build --run vite -c ../vite.config.js"
    }

    runIfOnlySpecified false
}

pipeline "Build" {
    workingDir __SOURCE_DIRECTORY__
    stage "Clean" {run (clean [|"deploy"; "reports"|])}
    restoreStage
    stage "Install" {run "pnpm i"}
    stage "CheckFormat" {run "dotnet fantomas docs-old build.fsx --check"}
    stage "Build" {run "dotnet build -c Release ./mui.sln -tl"}
    stage "Pack" {run "dotnet pack --no-restore -c Release ./mui.sln -tl"}

    runIfOnlySpecified true
}

pipeline "Pack" {
    workingDir __SOURCE_DIRECTORY__
    stage "Clean" {run (clean [|"deploy"; "reports"|])}
    restoreStage
    stage "Pack" {run "dotnet pack --no-restore -c Release ./mui.sln -tl -o packages"}
    runIfOnlySpecified true
}

pipeline "Format" {
    workingDir __SOURCE_DIRECTORY__
    restoreStage
    stage "Fantomas" {run "dotnet fantomas docs-old build.fsx"}
    runIfOnlySpecified true
}

tryPrintPipelineCommandHelp ()
