open System.Text.Json
open Fake.Core
open Fake.Core.Xml
open Fake.DotNet
open Fake.IO
open Fake.IO.Globbing.Operators
open Fake.IO.FileSystemOperators

let execContext = Context.FakeExecutionContext.Create false "build.fsx" [ ]
Context.setExecutionContext (Context.RuntimeContext.Fake execContext)

let getExitCode (res: ProcessResult) = res.ExitCode

let failIfNonZero (exitCode: int) =
    if exitCode <> 0 then
        failwithf $"Failed with exit code %i{exitCode}"

module NpmPackages =

    let [<Literal>] muiMaterial = "@mui/material"
    let [<Literal>] muiLab = "@mui/lab"
    let [<Literal>] muiIconsMaterial = "@mui/icons-material"
    let [<Literal>] muiXDatePickers = "@mui/x-date-pickers"
    let [<Literal>] muiXDatePickersPro = "@mui/x-date-pickers-pro"


let root = __SOURCE_DIRECTORY__ </> ".."

let slnPath = root </> "Feliz.MaterialUI.sln"

let srcPath = root </> "src"


let muiGeneratorProjDirPath = srcPath </> "Feliz.Generator.MaterialUI"

let muiGeneratorReleaseAppPath = muiGeneratorProjDirPath </> "bin" </> "Release" </> "net7.0"


let docsAppDirPath = root </> "docs-app"

let muiLibProjectPath = srcPath </> "Feliz.MaterialUI" </> "Feliz.MaterialUI.fsproj"
let muiIconsLibProjectPath = srcPath </> "Feliz.MaterialUI.Icons" </> "Feliz.MaterialUI.Icons.fsproj"
let muiXDatePickersProjPath = srcPath </> "Feliz.MuiX.DatePickers" </> "Feliz.MuiX.DatePickers.fsproj"
let muiXDatePickersProProjPath = srcPath </> "Feliz.MuiX.DatePickersPro" </> "Feliz.MuiX.DatePickersPro.fsproj"

let packagedProjectDirs = [
    srcPath </> "Feliz.MaterialUI"
    srcPath </> "Feliz.MaterialUI.Icons"
    srcPath </> "Feliz.MuiX.DatePickers"
    srcPath </> "Feliz.MuiX.DatePickersPro"
]

let DotnetExecFromRoot command args =
    DotNet.exec (fun c -> { c with WorkingDirectory = root }) command args

Target.create "Clean" (fun _ ->
    !! $"{root}/**/bin"
    ++ $"{root}/**/obj"
    ++ $"{root}/**/dist"
    ++ $"{root}/**/deploy"
    ++ $"{root}/**/*.fable"
    -- $"{root}/**/node_modules/**"
    -- $"{__SOURCE_DIRECTORY__}/**"
    |> Shell.cleanDirs)

Target.create "CleanLibsOnly" (fun _ ->
    packagedProjectDirs
    |> List.iter (fun projDir ->
        !! $"{root}/dist"
        ++ $"{projDir}/bin"
        ++ $"{projDir}/obj"
        ++ $"{projDir}/dist"
        ++ $"{projDir}/deploy"
        ++ $"{projDir}/*.fable"
        -- $"{projDir}/node_modules/**"
        |> Shell.cleanDirs
    )
)

Target.create "DotNetRestore" (fun _ -> DotNet.restore id slnPath)

Target.create "Bundle" (fun _ ->
    Shell.mkdir "./deploy/public"

    DotNet.exec
        (fun c -> { c with WorkingDirectory = docsAppDirPath})
        "fable"
        "--noCache -s -o .build --run vite build --mode production -c ../vite.config.ts"
    |> getExitCode
    |> failIfNonZero
)

Target.create "BundleDebug" (fun _ ->
    Shell.mkdir "./deploy/public"

    DotNet.exec
        (fun c -> { c with WorkingDirectory = docsAppDirPath})
        "fable"
        "--noCache -s -o .build --run vite build --mode production -c ../vite.config.ts"
    |> getExitCode
    |> failIfNonZero
)

Target.create "RegenerateFromLive" (fun _ ->
    DotNet.exec
        // Set working directory to output directory to get same paths as when running in VS
        (fun c -> { c with WorkingDirectory = muiGeneratorReleaseAppPath })
        "run"
        "--project ../../.. -- --refresh"
    |> getExitCode
    |> failIfNonZero)

Target.create "RegenerateFromCache" (fun _ ->
    DotNet.exec
        // Set working directory to output directory to get same paths as when running in VS
        (fun c -> { c with WorkingDirectory = muiGeneratorReleaseAppPath })
        "run"
        "--project ../../.."
    |> getExitCode
    |> failIfNonZero)

Target.create "Docs:PnpmInstall" (fun _ ->
    Pnpm.install (fun c -> { c with WorkingDirectory = root }))

Target.create "Docs:Run" (fun _ ->
    Shell.mkdir "./deploy/public"

    DotNet.exec
        (fun c -> { c with WorkingDirectory = docsAppDirPath})
        "fable"
        "watch -s -o .build --run vite --mode development -c ../vite.config.ts"
    |> getExitCode
    |> failIfNonZero
)

// start process which publishes the docs project into binaries for production
Target.create "Docs:Bundle" (fun _ ->
    Shell.mkdir "./deploy/public"

    DotNet.exec
        (fun c -> { c with WorkingDirectory = docsAppDirPath})
        "fable"
        "--noCache -s -o .build --run vite build --mode production -c ../vite.config.ts"
    |> getExitCode
    |> failIfNonZero
)

Target.create "Docs:Publish" (fun _ ->
    Shell.Exec("node", "publish.js", docsAppDirPath)
    |> failIfNonZero)

Target.create "UpdatePackages" (fun _ ->
    Pnpm.exec [ "up" ] (fun c -> { c with WorkingDirectory = root })

    DotnetExecFromRoot "femto" $"--resolve {docsAppDirPath}"
    |> getExitCode
    |> failIfNonZero)

Target.create "UpdateFemtoVersionMetadata" (fun _ ->
    let pnpm = ProcessUtils.findFilesOnPath "pnpm" |> Seq.head

    let getLatestNpmPackageStableVersion (packageName: string) =
        CreateProcess.fromRawCommand
            pnpm
            [ "show"
              packageName
              "versions"
              "--json" ]
        |> CreateProcess.withWorkingDirectory docsAppDirPath
        |> CreateProcess.redirectOutput
        |> Proc.run
        |> fun r -> r.Result.Output
        |> fun s ->
            printfn $"%s{s}"
            s
        |> JsonSerializer.Deserialize<seq<string>>
        |> Seq.map SemVer.parse
        |> Seq.filter (fun v -> v.PreRelease.IsNone)
        |> Seq.last

    let latestCoreStableVersion =
        NpmPackages.muiMaterial |> getLatestNpmPackageStableVersion

    let latestLabVersion =
        CreateProcess.fromRawCommand
            pnpm
            [ "show"
              NpmPackages.muiLab
              "version" ]
        |> CreateProcess.withWorkingDirectory docsAppDirPath
        |> CreateProcess.redirectOutput
        |> Proc.run
        |> fun r -> r.Result.Output
        |> SemVer.parse

    let latestIconsStableVersion =
        NpmPackages.muiIconsMaterial |> getLatestNpmPackageStableVersion

    let latestDatePickersStableVersion =
        NpmPackages.muiXDatePickers |> getLatestNpmPackageStableVersion

    let latestDatePickersProStableVersion =
        NpmPackages.muiXDatePickersPro |> getLatestNpmPackageStableVersion

    let muiV = latestCoreStableVersion
    let iconsV = latestIconsStableVersion
    let datepickersV = latestDatePickersStableVersion
    let datepickersProV = latestDatePickersProStableVersion

    poke
        muiLibProjectPath
        $"//NpmPackage[@Name='{NpmPackages.muiMaterial}']/@Version"
        $"gte %i{muiV.Major}.%i{muiV.Minor} lt %i{muiV.Major + 1u}"

    poke
        muiLibProjectPath
        $"//NpmPackage[@Name='{NpmPackages.muiLab}']/@Version"
        latestLabVersion.AsString

    poke
        muiIconsLibProjectPath
        $"//NpmPackage[@Name='{NpmPackages.muiIconsMaterial}']/@Version"
        $"gte %i{iconsV.Major}.%i{iconsV.Minor} lt %i{iconsV.Major + 1u}"

    poke
        muiXDatePickersProjPath
        $"//NpmPackage[@Name='{NpmPackages.muiXDatePickers}']/@Version"
        $"gte %i{datepickersV.Major}.%i{datepickersV.Minor} lt %i{datepickersV.Major + 1u}"

    poke
        muiXDatePickersProProjPath
        $"//NpmPackage[@Name='{NpmPackages.muiXDatePickersPro}']/@Version"
        $"gte %i{datepickersProV.Major}.%i{datepickersProV.Minor} lt %i{datepickersProV.Major + 1u}"
)

Target.create "Pack" (fun _ ->
    DotnetExecFromRoot "pack" $"{slnPath} -o packages"
    |> getExitCode
    |> failIfNonZero)

Target.create "RegularMaintenance" ignore


open Fake.Core.TargetOperators

let dependencies = [
    "CleanLibsOnly" ==> "DotNetRestore" ==> "Bundle" ==> "Pack"

    "Bundle" ==> "RegenerateFromLive"

    "Bundle" ==> "RegenerateFromCache"

    "Bundle" ==> "Pack"

    "UpdateFemtoVersionMetadata"
        ==> "UpdatePackages"
        ==> "RegenerateFromLive"
        ==> "RegularMaintenance"

    "DotNetRestore" ==> "Docs:Run"

    "Docs:PnpmInstall" ==> "Docs:Run"

    "DotNetRestore" ==> "Docs:Bundle"

    "Docs:PnpmInstall" ==> "Docs:Bundle"

    "DotNetRestore" ==> "BundleDebug"

    "Docs:PnpmInstall" ==> "BundleDebug"

    "Bundle" ==> "Docs:Bundle"

    "Docs:Bundle" ==> "Docs:Publish"
]


[<EntryPoint>]
let main args =
    try
        match args with
        | [| target |] -> Target.runOrDefault target
        | _ -> Target.runOrDefault "Bundle"
        0
    with e ->
        printfn $"%A{e}"
        1
