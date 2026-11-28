using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class HealthBarBuilder
{
    private const string Path = "Assets/Shared/HealthBar/";
    [MenuItem("Tools/Knight of Time/Rebuild Health Bar Prefab")]
    public static void Build()
    {
        Sprite frame = LoadSprite("HealthFrame");
        Sprite fill = LoadSprite("HealthFill");
        Sprite itemFrame = LoadSprite("ActiveItemsFrame");
        if (!frame || !fill || !itemFrame) { Debug.LogError("Health Bar sprites missing."); return; }
        GameObject root = new GameObject("HealthBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(UniversalHealthBar));
        root.layer = 5;
        try
        {
            float scale = 480f / 2172f;
            Place(root.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(25, -20), new Vector2(480, 160));
            Image background = root.GetComponent<Image>();
            background.sprite = frame; background.raycastTarget = false;
            GameObject bar = new GameObject("HealthFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bar.layer = 5; bar.transform.SetParent(root.transform, false);
            Vector2 size = new Vector2(1433, 116) * scale;
            Vector2 pos = new Vector2(576, -301) * scale;
            Place(bar.GetComponent<RectTransform>(), new Vector2(0, 1), pos, size);
            Image image = bar.GetComponent<Image>(); image.sprite = fill; image.raycastTarget = false;
            image.type = Image.Type.Filled; image.fillMethod = Image.FillMethod.Horizontal; image.fillOrigin = 0;
            GameObject label = new GameObject("HealthText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
            label.layer = 5; label.transform.SetParent(root.transform, false);
            Place(label.GetComponent<RectTransform>(), new Vector2(.5f, .5f), pos + new Vector2(size.x/2, -size.y/2), size);
            Text text = label.GetComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 19; text.fontStyle = FontStyle.Bold; text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
            label.GetComponent<Outline>().effectColor = new Color(0,0,0,.9f);
            root.GetComponent<UniversalHealthBar>().Bind(image, text);
            GameObject panel = new GameObject("ActiveItemsPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.layer = 5; panel.transform.SetParent(root.transform, false);
            Place(panel.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(482, -18), new Vector2(190, 124));
            Image panelImage = panel.GetComponent<Image>(); panelImage.sprite = itemFrame; panelImage.raycastTarget = false;
            GameObject title = new GameObject("ItemsLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            title.layer = 5; title.transform.SetParent(panel.transform, false);
            Place(title.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(16, -11), new Vector2(158, 20));
            Text itemLabel = title.GetComponent<Text>(); itemLabel.font = text.font;
            itemLabel.fontSize = 14; itemLabel.fontStyle = FontStyle.Bold; itemLabel.alignment = TextAnchor.MiddleCenter;
            itemLabel.color = new Color(1f, .88f, .65f); itemLabel.text = "ACTIVE ITEMS"; itemLabel.raycastTarget = false;
            Image[] icons = new Image[2];
            for (int i = 0; i < icons.Length; i++)
            {
                GameObject slot = new GameObject("ItemSlot_" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                slot.layer = 5; slot.transform.SetParent(panel.transform, false);
                Place(slot.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(30 + i * 80, -46), new Vector2(50, 50));
                icons[i] = slot.GetComponent<Image>(); icons[i].preserveAspect = true; icons[i].raycastTarget = false; icons[i].enabled = false;
            }
            root.GetComponent<UniversalHealthBar>().BindItems(icons, itemLabel);
            PrefabUtility.SaveAsPrefabAsset(root, Path + "HealthBar.prefab");
            AssetDatabase.SaveAssets();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(Path + "HealthBar.prefab");
        }
        finally { Object.DestroyImmediate(root); }
    }
    private static Sprite LoadSprite(string name)
    {
        string p = Path + name + ".png";
        TextureImporter importer = AssetImporter.GetAtPath(p) as TextureImporter;
        if (importer == null) return null;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = 4096;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
    private static void Place(RectTransform r, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        r.anchorMin = r.anchorMax = new Vector2(0, 1);
        r.pivot = pivot; r.sizeDelta = size; r.anchoredPosition = pos;
    }
}
