using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Dựng toàn bộ game từ code: sprite placeholder, GameConfig, prefab pool, prefab UI, prefab MANAGER,
/// scene Loading + GamePlay, Build Settings. Menu: &lt;GameInfo.MenuRoot&gt;/Build Game.
///
/// Chạy lại được bất cứ lúc nào: prefab/scene bị ghi đè; GameConfig đã có thì GIỮ NGUYÊN (không mất số đã chỉnh).
/// Không kéo thả tay vào prefab/scene do builder sinh — sửa trong builder rồi build lại.
///
/// Chia file: phần này (luồng chính + MANAGER + scene + helper), GameBuilder.UI.cs (prefab UI chung),
/// GameBuilder.Game.cs (phần RIÊNG của game: art, pool prefab, world, UI thêm).
/// </summary>
public static partial class GameBuilder
{
    const string GameRoot = "Assets/_Game";
    const string ArtDir = GameRoot + "/Art";
    const string PlaceholderDir = ArtDir + "/Placeholder";
    const string ConfigDir = GameRoot + "/ScriptableObjects";
    const string LevelDir = GameRoot + "/Levels";
    const string PrefabDir = GameRoot + "/Prefabs";
    const string PoolPrefabDir = PrefabDir + "/Pool";
    const string SceneDir = GameRoot + "/Scenes";
    const string UICanvasDir = "Assets/Resources/UICanvases";
    const string SoundDir = "Assets/Resources/Sounds";

    public const string LoadingScenePath = SceneDir + "/Loading.unity";
    public const string GamePlayScenePath = SceneDir + "/GamePlay.unity";
    const string ManagerPrefabPath = PrefabDir + "/--------MANAGER----------.prefab";
    const string GameConfigPath = ConfigDir + "/GameConfig.asset";

    static Vector2 RefResolution => new Vector2(GameInfo.RefWidth, GameInfo.RefHeight);

    // Bảng màu UI mặc định — đổi theo art direction trong GDD.
    static readonly Color ColBg = new Color(0.12f, 0.14f, 0.20f);
    static readonly Color ColPanel = new Color(0.97f, 0.94f, 0.88f);
    static readonly Color ColText = new Color(0.18f, 0.17f, 0.24f);
    static readonly Color ColLight = new Color(0.97f, 0.94f, 0.88f);
    static readonly Color ColGreen = new Color(0.36f, 0.78f, 0.55f);
    static readonly Color ColRed = new Color(0.93f, 0.42f, 0.42f);
    static readonly Color ColYellow = new Color(1f, 0.82f, 0.30f);
    static readonly Color ColGrey = new Color(0.80f, 0.78f, 0.75f);
    static readonly Color ColOverlay = new Color(0f, 0f, 0f, 0.7f);

    partial class Ctx
    {
        public Sprite square;     // 4x4 trắng, PPU 4 => 1 unit
        public Sprite circle;     // 128x128 trắng viền mềm, PPU 128 => 1 unit
        public Sprite uiSliced;   // sprite 9-slice có sẵn của Unity
        public Sprite uiKnob;
        public ButtonClickConfig buttonConfig;
        public GameConfigSO gameConfig;
        public readonly Dictionary<PoolType, GameObject> poolPrefabs = new Dictionary<PoolType, GameObject>();
    }

    [MenuItem(GameInfo.MenuRoot + "/Build Game", priority = 0)]
    public static void BuildAll()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Thoát Play Mode trước khi build.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Dựng trong scene trống để không đụng scene đang mở.
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        EnsureFolders();
        var ctx = new Ctx();
        CreateSprites(ctx);
        CreateButtonConfig(ctx);
        ctx.gameConfig = CreateGameConfig();
        LoadGameArt(ctx);                 // GameBuilder.Game.cs
        ConfigureGameConfig(ctx);         // GameBuilder.Game.cs
        CreatePoolPrefabs(ctx);           // GameBuilder.Game.cs
        CreateUIPrefabs(ctx);             // GameBuilder.UI.cs (+ CreateGameUIPrefabs ở Game.cs)
        GameObject managerPrefab = CreateManagerPrefab(ctx);
        CreateLoadingScene(ctx, managerPrefab);
        CreateGamePlayScene(ctx);
        SetupBuildAndPlayerSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(LoadingScenePath);
        Debug.Log($"[{GameInfo.Name}] Đã dựng xong. Bấm Play (luôn bắt đầu từ scene Loading).");
    }

    #region Thư mục + asset nền

    static void EnsureFolders()
    {
        foreach (var dir in new[] { ArtDir, PlaceholderDir, ConfigDir, LevelDir, PoolPrefabDir, SceneDir, UICanvasDir, SoundDir })
        {
            Directory.CreateDirectory(dir);
        }
        AssetDatabase.Refresh();
    }

    static void CreateSprites(Ctx ctx)
    {
        ctx.square = CreatePlaceholderSprite("square", 4, 4, (x, y) => 1f);
        ctx.circle = CreatePlaceholderSprite("circle", 128, 128, (x, y) =>
        {
            float dx = x - 63.5f, dy = y - 63.5f;
            return Mathf.Clamp01(63.5f - Mathf.Sqrt(dx * dx + dy * dy)); // viền mềm 1px
        });
        ctx.uiSliced = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        ctx.uiKnob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
    }

    /// <summary>Sprite trắng sinh bằng code (tô màu bằng SpriteRenderer.color / Image.color). PPU = w => 1 unit.</summary>
    static Sprite CreatePlaceholderSprite(string name, int w, int h, System.Func<int, int, float> alpha)
    {
        string path = $"{PlaceholderDir}/{name}.png";
        if (!File.Exists(path))
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha(x, y)));
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
        }

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = w;
        importer.filterMode = FilterMode.Bilinear;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>
    /// Sprite art thật theo đường dẫn tương đối trong Assets/_Game/Art (VD "Items/apple.png").
    /// Chưa có file -> trả fallback (placeholder) và log cảnh báo, để thả art thật vào rồi build lại là xong.
    /// </summary>
    static Sprite Art(string relativePath, Sprite fallback)
    {
        string path = $"{ArtDir}/{relativePath}";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Chưa có art '{path}' — dùng placeholder.");
            return fallback;
        }
        return sprite;
    }

    static void CreateButtonConfig(Ctx ctx)
    {
        string path = ConfigDir + "/ButtonClickConfig.asset";
        var cfg = AssetDatabase.LoadAssetAtPath<ButtonClickConfig>(path);
        if (cfg == null)
        {
            cfg = ScriptableObject.CreateInstance<ButtonClickConfig>();
            cfg.Duration = 0.25f;
            cfg.Scale = 0.9f;
            cfg.Curve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(0.5f, 1), new Keyframe(1, 0));
            AssetDatabase.CreateAsset(cfg, path);
        }
        ctx.buttonConfig = cfg;
    }

    static GameConfigSO CreateGameConfig()
    {
        var cfg = AssetDatabase.LoadAssetAtPath<GameConfigSO>(GameConfigPath);
        if (cfg == null)
        {
            cfg = ScriptableObject.CreateInstance<GameConfigSO>();
            AssetDatabase.CreateAsset(cfg, GameConfigPath);
        }
        return cfg;
    }

    /// <summary>Mọi file .json trong Assets/_Game/Levels, sắp theo tên (level_001.json, level_002.json...).</summary>
    static TextAsset[] LoadLevelJsons()
    {
        var list = new List<TextAsset>();
        foreach (var guid in AssetDatabase.FindAssets("t:TextAsset", new[] { LevelDir }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".json")) continue;
            list.Add(AssetDatabase.LoadAssetAtPath<TextAsset>(path));
        }
        list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        return list.ToArray();
    }

    #endregion

    #region Prefab MANAGER

    static GameObject CreateManagerPrefab(Ctx ctx)
    {
        var root = new GameObject("--------MANAGER----------");
        root.AddComponent<DontDestroyOnLoad>();

        AddManager<GameManager>(root.transform);
        AddManager<DataManager>(root.transform);
        AddManager<LevelManager>(root.transform).config = ctx.gameConfig;

        // Sound (+ rung)
        var soundGo = new GameObject("SoundManager");
        soundGo.transform.SetParent(root.transform);
        var sound = soundGo.AddComponent<SoundManager>();
        soundGo.AddComponent<VibrationManager>();
        // Âm thanh 2D: một AudioListener duy nhất nằm trong MANAGER (sống qua mọi scene), camera không mang listener.
        soundGo.AddComponent<AudioListener>();
        sound.bgAudioSource = NewAudioSource("bgm", soundGo.transform, true);
        sound.sfxSource = NewAudioSource("sfx", soundGo.transform, false);
        sound.sfxDatas = new SoundManager.SFXData[0];

        // Pool
        var pool = AddManager<PoolManager>(root.transform);
        pool.pools = new List<PoolManager.Pool>();
        foreach (var kv in ctx.poolPrefabs)
        {
            pool.pools.Add(new PoolManager.Pool { poolType = kv.Key, prefab = kv.Value });
        }

        // Scene loader + màn fade
        var loader = AddManager<GameSceneLoader>(root.transform);
        loader.gameObject.name = "SceneLoader";
        loader.delayBetween = 0.1f;
        var transitionGo = NewCanvas("SceneTransition", loader.transform, 500, false);
        var transition = transitionGo.AddComponent<SceneTransition2>();
        transition.canvasGroup = transitionGo.AddComponent<CanvasGroup>();
        transition.halfDuration = 0.25f;
        var fade = NewUI("bg", transitionGo.transform);
        Stretch((RectTransform)fade.transform);
        transition.bgImg = AddImage(fade, null, ColBg, false);
        loader.sceneTransition = transition;
        transitionGo.SetActive(false);

        // UI
        var uiManager = AddManager<UIManager>(root.transform);
        uiManager.uiResources = new UICanvas[0];
        uiManager.canvasMain = NewCanvas("CanvasMain", uiManager.transform, 10, true).transform;
        uiManager.canvasFly = NewCanvas("CanvasFly", uiManager.transform, 300, false).GetComponent<Canvas>();

        var canvasBlock = NewCanvas("CanvasBlockUI", uiManager.transform, 400, true);
        var blocker = canvasBlock.AddComponent<BlockUI>();
        var blockObj = NewUI("block", canvasBlock.transform);
        Stretch((RectTransform)blockObj.transform);
        AddImage(blockObj, null, new Color(0, 0, 0, 0), false);
        blocker.blockUIobj = blockObj;
        blockObj.SetActive(false);
        uiManager.canvasBlockUI = canvasBlock.GetComponent<Canvas>();

        // EventSystem dùng Input System (project để Active Input Handling = Input System).
        var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        es.transform.SetParent(uiManager.transform);

        return SavePrefab(root, ManagerPrefabPath);
    }

    static T AddManager<T>(Transform parent) where T : Component
    {
        var go = new GameObject(typeof(T).Name);
        go.transform.SetParent(parent);
        return go.AddComponent<T>();
    }

    static AudioSource NewAudioSource(string name, Transform parent, bool loop)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        var src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = loop;
        return src;
    }

    #endregion

    #region Scene

    static void CreateLoadingScene(Ctx ctx, GameObject managerPrefab)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        NewCamera(ColBg);
        PrefabUtility.InstantiatePrefab(managerPrefab, scene);

        var canvas = NewCanvas("LoadingCanvas", null, 100, true);
        var bg = NewUI("bg", canvas.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColBg, false);

        AddTextAt(canvas.transform, "title", GameInfo.Name, 120, ColLight, Center, new Vector2(0, 250), new Vector2(1000, 200),
            TextAlignmentOptions.Center, FontStyles.Bold);

        var barBg = NewUI("bar", canvas.transform);
        Place(barBg, Center, Center, new Vector2(0, -300), new Vector2(760, 46));
        AddImage(barBg, ctx.square, new Color(1, 1, 1, 0.15f), false);

        var fill = NewUI("fill", barBg.transform);
        Stretch((RectTransform)fill.transform);
        var fillImg = AddImage(fill, ctx.square, ColGreen, false);
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 0f;

        var percent = AddTextAt(canvas.transform, "percent", "0%", 40, ColLight, Center, new Vector2(0, -380), new Vector2(400, 60));

        var loading = canvas.AddComponent<Loading>();
        loading.fillImage = fillImg;
        loading.percentText = percent;

        EditorSceneManager.SaveScene(scene, LoadingScenePath);
    }

    static void CreateGamePlayScene(Ctx ctx)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = NewCamera(ctx.gameConfig.backgroundColor);
        var fit = cam.gameObject.AddComponent<CameraFit>();
        fit.minHalfWidth = GameInfo.RefWidth / 200f;   // PPU 100
        fit.minHalfHeight = GameInfo.RefHeight / 200f;

        var world = new GameObject("World").transform;
        var levelRoot = new GameObject("Level").transform;
        levelRoot.SetParent(world, false);

        var core = new GameObject("--------GameCore----------");
        var controller = core.AddComponent<GameController>();
        controller.levelRoot = levelRoot;

        BuildWorld(ctx, world, controller);   // GameBuilder.Game.cs

        EditorSceneManager.SaveScene(scene, GamePlayScenePath);
    }

    static Camera NewCamera(Color bg)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = new Vector3(0, 0, -10);
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = GameInfo.RefHeight / 200f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg;
        return cam;
    }

    static void SetupBuildAndPlayerSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(LoadingScenePath, true),
            new EditorBuildSettingsScene(GamePlayScenePath, true),
        };

        PlayerSettings.productName = GameInfo.Name;
        PlayerSettings.defaultInterfaceOrientation = GameInfo.IsPortrait ? UIOrientation.Portrait : UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = GameInfo.IsPortrait;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = !GameInfo.IsPortrait;
        PlayerSettings.allowedAutorotateToLandscapeRight = !GameInfo.IsPortrait;
        PlayAlwaysFromLoading.Apply();
    }

    #endregion

    #region Helper world

    /// <summary>SpriteRenderer con của parent. size = kích thước world mong muốn (scale theo kích thước sprite).</summary>
    static SpriteRenderer NewSprite(string name, Transform parent, Sprite sprite, Color color, int order, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        if (sprite != null)
        {
            Vector2 s = sprite.bounds.size;
            go.transform.localScale = new Vector3(s.x > 0 ? size.x / s.x : 1f, s.y > 0 ? size.y / s.y : 1f, 1f);
        }
        return sr;
    }

    #endregion

    #region Helper UI

    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 TopRight = new Vector2(1f, 1f);
    static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
    static readonly Vector2 BottomRight = new Vector2(1f, 0f);

    static GameObject NewUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    /// <summary>Canvas Overlay + CanvasScaler 1080x1920 Expand — MỌI canvas phải cùng thông số.</summary>
    static GameObject NewCanvas(string name, Transform parent, int sortingOrder, bool raycast)
    {
        var go = NewUI(name, parent);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = RefResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        if (raycast) go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    /// <summary>Đặt anchor + vị trí + kích thước. Anchor giãn theo trục nào thì size trục đó là phần cộng thêm.</summary>
    static void Place(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static Image AddImage(GameObject go, Sprite sprite, Color color, bool sliced)
    {
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        if (sliced && sprite != null) img.type = Image.Type.Sliced;
        return img;
    }

    /// <summary>Image trang trí (không chặn chạm).</summary>
    static Image AddDecor(GameObject go, Sprite sprite, Color color, bool sliced = false)
    {
        var img = AddImage(go, sprite, color, sliced);
        img.raycastTarget = false;
        return img;
    }

    static TMP_Text AddText(Transform parent, string name, string text, float size, Color color,
        TextAlignmentOptions align, FontStyles style = FontStyles.Normal)
    {
        var go = NewUI(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        return tmp;
    }

    static TMP_Text AddTextAt(Transform parent, string name, string text, float size, Color color, Vector2 anchor,
        Vector2 pos, Vector2 box, TextAlignmentOptions align = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
    {
        var t = AddText(parent, name, text, size, color, align, style);
        Place(t.gameObject, anchor, anchor, pos, box);
        return t;
    }

    /// <summary>Nút chuẩn: Image + Button + ButtonClick (nhún, âm thanh, rung) + label TMP.</summary>
    static Button AddButton(Transform parent, string name, string label, Color color, Vector2 size, Ctx ctx,
        out TMP_Text labelText, float fontSize, Sprite sprite = null)
    {
        var go = NewUI(name, parent);
        ((RectTransform)go.transform).sizeDelta = size;
        var img = AddImage(go, sprite != null ? sprite : ctx.uiSliced, sprite != null ? Color.white : color, sprite == null);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        labelText = AddText(go.transform, "label", label, fontSize, ColText, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(labelText.rectTransform);

        var click = go.AddComponent<ButtonClick>();
        var so = new SerializedObject(click);
        so.FindProperty("config").objectReferenceValue = ctx.buttonConfig;
        so.FindProperty("buttonTransform").objectReferenceValue = go.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
        UnityEventTools.AddPersistentListener(btn.onClick, click.OnClick);
        return btn;
    }

    static Button AddButtonAt(Transform parent, string name, string label, Color color, Vector2 anchor, Vector2 pos,
        Vector2 size, Ctx ctx, out TMP_Text labelText, float fontSize, Sprite sprite = null)
    {
        var btn = AddButton(parent, name, label, color, size, ctx, out labelText, fontSize, sprite);
        Place(btn.gameObject, anchor, anchor, pos, size);
        return btn;
    }

    static GameObject SavePrefab(GameObject go, string path)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    #endregion
}

/// <summary>Bấm Play ở scene nào cũng chạy từ Loading (MANAGER chỉ có ở Loading). Tắt/bật trong menu.</summary>
[InitializeOnLoad]
public static class PlayAlwaysFromLoading
{
    const string PrefKey = GameInfo.MenuRoot + ".PlayFromLoading";
    const string MenuPath = GameInfo.MenuRoot + "/Play Always From Loading";

    static PlayAlwaysFromLoading()
    {
        EditorApplication.delayCall += Apply;
    }

    static bool Enabled
    {
        get => EditorPrefs.GetBool(PrefKey, true);
        set => EditorPrefs.SetBool(PrefKey, value);
    }

    public static void Apply()
    {
        EditorSceneManager.playModeStartScene = Enabled
            ? AssetDatabase.LoadAssetAtPath<SceneAsset>(GameBuilder.LoadingScenePath)
            : null;
    }

    [MenuItem(MenuPath, priority = 20)]
    static void Toggle()
    {
        Enabled = !Enabled;
        Apply();
    }

    [MenuItem(MenuPath, true)]
    static bool ToggleValidate()
    {
        Menu.SetChecked(MenuPath, Enabled);
        return true;
    }

    [MenuItem(GameInfo.MenuRoot + "/Reset Player Data", priority = 40)]
    static void ResetPlayerData()
    {
        PlayerPrefs.DeleteKey(GameInfo.SaveKey);
        PlayerPrefs.Save();
        Debug.Log($"[{GameInfo.Name}] Đã xoá save ({GameInfo.SaveKey}).");
    }
}
