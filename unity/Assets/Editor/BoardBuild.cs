using System;
using System.IO;
using Liquidity.Board;
using Liquidity.Simulation;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;

namespace Liquidity.Editor
{
    public static class BoardBuild
    {
        private const string ScenePath = "Assets/Liquidity/Board.unity";

        public static void WriteReplay()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var board = Array.Find(scene.GetRootGameObjects(), root => root.GetComponent<LiquidityBoard>() != null);
            if (board == null || board.GetComponent<UIDocument>().panelSettings == null)
                throw new InvalidOperationException("The board scene has no UI panel settings.");

            string path = GetArgument("-liquidityReplayReport");
            using var writer = new StreamWriter(path);
            foreach (Settlement settlement in BundledReplay.Run())
                SettlementReport.Write(writer, settlement);
        }

        public static void BuildWindows()
        {
            string path = GetArgument("-liquidityBuildPath");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            BuildReport report = BuildPipeline.BuildPlayer(new[] { ScenePath }, path,
                BuildTarget.StandaloneWindows64, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Player build ended with {report.summary.result}.");
        }

        private static string GetArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            if (index < 0 || index >= args.Length - 1)
                throw new ArgumentException($"Missing value after {name}.");
            return args[index + 1];
        }
    }
}
