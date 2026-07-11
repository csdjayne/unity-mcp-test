using UnityEditor;

public static class SkywayStandaloneBuilder
{
    public static void Build()
    {
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SkywaySprint.unity" },
            locationPathName = "/Users/djayne/CodexMCPTest/Build/SkywaySprint.app",
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            throw new System.Exception("Skyway Sprint standalone build failed: " + report.summary.result);
        }
    }
}
