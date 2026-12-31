using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MadankarAndroidBuild
{
    [MenuItem("MADANKAR 2/Build Android APK")]
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera");
        camera.tag = "MainCamera";
        camera.AddComponent<Camera>();
        camera.AddComponent<AudioListener>();
        var bootstrap = new GameObject("MADANKAR 2 Runtime");
        bootstrap.AddComponent<MiningGameBootstrap>();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MADANKAR2_MVP.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MADANKAR2_MVP.unity", true) };

        PlayerSettings.productName = "معدنکار ۲";
        PlayerSettings.companyName = "Andromax Iran";
        PlayerSettings.applicationIdentifier = "com.andromaxiran.madankar2";
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        string keyPath = Environment.GetEnvironmentVariable("ANDROID_KEYSTORE_PATH");
        string alias = Environment.GetEnvironmentVariable("ANDROID_KEY_ALIAS");
        string storePass = Environment.GetEnvironmentVariable("ANDROID_STORE_PASSWORD");
        string keyPass = Environment.GetEnvironmentVariable("ANDROID_KEY_PASSWORD");
        if (!String.IsNullOrEmpty(keyPath) && File.Exists(keyPath) && !String.IsNullOrEmpty(alias))
        {
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keyPath;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
        }

        Directory.CreateDirectory("Build/Android");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Scenes/MADANKAR2_MVP.unity" },
            locationPathName = "Build/Android/MADANKAR2.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Android build failed: " + report.summary.result);
        Debug.Log("MADANKAR 2 APK created: " + report.summary.totalSize + " bytes");
    }
}