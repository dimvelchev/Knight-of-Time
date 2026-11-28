#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Tools -> Knight of Time -> Build Pharaoh
// Настройва кадрите, прави анимациите Idle и Talk, контролера и prefab Pharaoh.prefab.
public static class PharaohBuilder
{
    // намира се автоматично (папката, в която е Frames/Idle с кадрите на фараона)
    private static string Root = "Assets/Characters/Pharaoh";
    private static string FramesRoot => Root + "/Frames";
    private static string AnimFolder => Root + "/Animations";

    static bool FindRoot()
    {
        foreach (var guid in AssetDatabase.FindAssets("Idle_01 t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);           // .../Pharaoh/Frames/Idle/Idle_01.png
            if (path.IndexOf("pharaoh", StringComparison.OrdinalIgnoreCase) < 0) continue;
            string idleDir = Path.GetDirectoryName(path).Replace("\\", "/");
            string framesDir = Path.GetDirectoryName(idleDir).Replace("\\", "/");
            Root = Path.GetDirectoryName(framesDir).Replace("\\", "/");
            Debug.Log("Pharaoh: намерих кадрите в " + framesDir);
            return true;
        }
        return false;
    }
    private const float PixelsPerUnit = 32f;    // същото като рицаря -> еднакъв размер на пикселите

    [MenuItem("Tools/Knight of Time/Build Pharaoh")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        if (!FindRoot())
        {
            EditorUtility.DisplayDialog("Pharaoh",
                "Не намирам кадрите на фараона (Idle_01.png в папка с Pharaoh в пътя).", "OK");
            return;
        }
        if (!AssetDatabase.IsValidFolder(AnimFolder))
            AssetDatabase.CreateFolder(Root, "Animations");

        AnimationClip idle = CreateClip("Pharaoh_Idle", "Idle", 6f);
        AnimationClip talk = CreateClip("Pharaoh_Talk", "Talk", 7f);

        string ctrlPath = AnimFolder + "/Pharaoh.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = controller.layers[0].stateMachine;
        var idleState = sm.AddState("Pharaoh_Idle", new Vector3(260, 0, 0));
        idleState.motion = idle;
        var talkState = sm.AddState("Pharaoh_Talk", new Vector3(260, 100, 0));
        talkState.motion = talk;
        sm.defaultState = idleState;

        var go = new GameObject("Pharaoh");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(FramesRoot + "/Idle/Idle_01.png");
        sr.sortingOrder = 1;
        go.AddComponent<Animator>().runtimeAnimatorController = controller;

        // тялото при краката: рицарят не минава през него, а E го намира
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 0.35f);
        col.offset = new Vector2(0f, 0.18f);

        go.AddComponent<PharaohNPC>();

        PrefabUtility.SaveAsPrefabAsset(go, Root + "/Pharaoh.prefab");
        UnityEngine.Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Pharaoh",
            "Готово!\n\nАнимации: " + AnimFolder + "\nPrefab: " + Root + "/Pharaoh.prefab", "OK");
    }

    private static AnimationClip CreateClip(string clipName, string folderName, float fps)
    {
        string folder = FramesRoot + "/" + folderName;
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException("Missing frame folder: " + folder);

        string[] paths = Directory.GetFiles(folder, "*.png")
            .Select(p => p.Replace("\\", "/"))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (paths.Length == 0)
            throw new Exception("No PNG frames found in " + folder);

        Sprite[] sprites = paths.Select(LoadSprite).ToArray();

        var keys = new ObjectReferenceKeyframe[sprites.Length + 1];
        for (int i = 0; i < sprites.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };
        keys[sprites.Length] = new ObjectReferenceKeyframe { time = sprites.Length / fps, value = sprites[0] };

        var clip = new AnimationClip { name = clipName, frameRate = fps };
        AnimationUtility.SetObjectReferenceCurve(clip,
            EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        string path = AnimFolder + "/" + clipName + ".anim";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static Sprite LoadSprite(string assetPath)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            var ts = new TextureImporterSettings();
            importer.ReadTextureSettings(ts);
            ts.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            importer.SetTextureSettings(ts);
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }
}
#endif
