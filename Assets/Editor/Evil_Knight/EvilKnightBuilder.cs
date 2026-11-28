#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Tools -> Knight of Time -> Build Evil Knight
// Настройва кадрите, прави 4-те анимации, контролера и prefab EvilKnight.prefab (с AI).
public static class EvilKnightBuilder
{
    private static string Root = "Assets/Characters/EvilKnight";
    private static string FramesRoot => Root + "/Frames";
    private static string AnimFolder => Root + "/Animations";
    private const float PixelsPerUnit = 32f;    // като главния рицар

    static bool FindRoot()
    {
        foreach (var guid in AssetDatabase.FindAssets("Idle_01 t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.IndexOf("evilknight", StringComparison.OrdinalIgnoreCase) < 0) continue;
            string idleDir = Path.GetDirectoryName(path).Replace("\\", "/");
            string framesDir = Path.GetDirectoryName(idleDir).Replace("\\", "/");
            Root = Path.GetDirectoryName(framesDir).Replace("\\", "/");
            return true;
        }
        return false;
    }

    [MenuItem("Tools/Knight of Time/Build Evil Knight")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        if (!FindRoot())
        {
            EditorUtility.DisplayDialog("Evil Knight", "Не намирам кадрите (Idle_01.png в папка EvilKnight).", "OK");
            return;
        }
        if (!AssetDatabase.IsValidFolder(AnimFolder))
            AssetDatabase.CreateFolder(Root, "Animations");

        var clips = new (string state, string folder, float fps, bool loop)[]
        {
            ("EvilKnight_Idle", "Idle", 5f, true),
            ("EvilKnight_Walk", "Walk", 10f, true),
            ("EvilKnight_Attack", "Attack", 10f, false),
            ("EvilKnight_Death", "Death", 8f, false),
        };

        string ctrlPath = AnimFolder + "/EvilKnight.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = controller.layers[0].stateMachine;
        AnimatorState first = null;
        int row = 0;
        foreach (var c in clips)
        {
            var clip = CreateClip(c.state, c.folder, c.fps, c.loop);
            var s = sm.AddState(c.state, new Vector3(260, row++ * 80, 0));
            s.motion = clip;
            if (first == null) first = s;
        }
        sm.defaultState = first;

        var go = new GameObject("EvilKnight");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(FramesRoot + "/Idle/Idle_01.png");
        sr.sortingOrder = 1;
        go.AddComponent<Animator>().runtimeAnimatorController = controller;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var feet = go.AddComponent<BoxCollider2D>();          // за стените
        feet.size = new Vector2(0.5f, 0.3f);
        feet.offset = new Vector2(0f, 0.15f);

        var body = go.AddComponent<BoxCollider2D>();          // по него го удря мечът
        body.isTrigger = true;
        body.size = new Vector2(0.6f, 1.1f);
        body.offset = new Vector2(0f, 0.55f);

        go.AddComponent<EvilKnightEnemy>();

        int enemyLayer = LayerMask.NameToLayer("Enemy");
        if (enemyLayer >= 0) go.layer = enemyLayer;

        PrefabUtility.SaveAsPrefabAsset(go, Root + "/EvilKnight.prefab");
        UnityEngine.Object.DestroyImmediate(go);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Evil Knight",
            "Готово!\n\nPrefab: " + Root + "/EvilKnight.prefab" +
            (enemyLayer >= 0 ? "" : "\n\nВНИМАНИЕ: няма Layer \"Enemy\" - създай го и го сложи на prefab-а."), "OK");
    }

    private static AnimationClip CreateClip(string clipName, string folderName, float fps, bool loop)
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
        keys[sprites.Length] = new ObjectReferenceKeyframe
        {
            time = sprites.Length / fps,
            value = loop ? sprites[0] : sprites[sprites.Length - 1]
        };

        var clip = new AnimationClip { name = clipName, frameRate = fps };
        AnimationUtility.SetObjectReferenceCurve(clip,
            EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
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
