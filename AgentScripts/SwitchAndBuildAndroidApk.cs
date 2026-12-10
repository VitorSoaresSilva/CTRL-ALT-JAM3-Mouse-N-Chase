using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class SwitchAndBuildAndroidApk
{
    public static string SwitchOnly()
    {
        var ok = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        return $"switchOk={ok}; activeTarget={EditorUserBuildSettings.activeBuildTarget}; package={PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android)}";
    }

    public static string BuildDebugApk()
    {
        var sb = new StringBuilder();
        var projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
        var outputPath = Path.Combine(projectRoot, "Builds", "Android", "MouseNChase-debug.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            return "error=scripts_still_compiling_or_updating";

        sb.AppendLine("beforeTarget=" + EditorUserBuildSettings.activeBuildTarget);
        var switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        sb.AppendLine("switchOk=" + switched);
        sb.AppendLine("activeTarget=" + EditorUserBuildSettings.activeBuildTarget);

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            return sb.AppendLine("error=failed_to_switch_to_android").ToString();

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            return sb.AppendLine("error=compiling_after_switch").ToString();

        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildType = AndroidBuildType.Debug;

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        sb.AppendLine("sceneCount=" + scenes.Length);
        foreach (var scene in scenes)
            sb.AppendLine("scene=" + scene);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.Development | BuildOptions.AllowDebugging,
        };

        var report = BuildPipeline.BuildPlayer(options);
        sb.AppendLine("result=" + report.summary.result);
        sb.AppendLine("totalErrors=" + report.summary.totalErrors);
        sb.AppendLine("totalWarnings=" + report.summary.totalWarnings);
        sb.AppendLine("outputPath=" + report.summary.outputPath);
        sb.AppendLine("sizeBytes=" + report.summary.totalSize);
        sb.AppendLine("fileExists=" + File.Exists(outputPath));
        if (File.Exists(outputPath))
            sb.AppendLine("fileBytes=" + new FileInfo(outputPath).Length);

        foreach (var step in report.steps)
        {
            foreach (var msg in step.messages)
            {
                if (msg.type == LogType.Error || msg.type == LogType.Exception)
                    sb.AppendLine("buildError=" + msg.content);
            }
        }

        return sb.ToString();
    }
}
