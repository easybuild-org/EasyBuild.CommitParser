module EasyBuild.Commands.Release

open Spectre.Console.Cli
open EasyBuild.Workspace
open EasyBuild.Tools.DotNet

type ReleaseSettings() =
    inherit CommandSettings()

type ReleaseCommand() =
    inherit Command<ReleaseSettings>()
    interface ICommandLimiter<ReleaseSettings>

    override __.Execute(context, settings) =
        Test.TestCommand().Execute(context, Test.TestSettings()) |> ignore

        let nupkgPath = DotNet.pack (workingDirectory = Workspace.src.``.``)

        DotNet.nugetPush (nupkgPath, skipDuplicate = true)

        0
