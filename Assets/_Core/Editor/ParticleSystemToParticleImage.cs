using System.Collections.Generic;
using System.IO;
using System.Text;
using AssetKits.ParticleImage;
using AssetKits.ParticleImage.Enumerations;
using UnityEditor;
using UnityEngine;
using MinMaxCurve = UnityEngine.ParticleSystem.MinMaxCurve;
using MinMaxGradient = UnityEngine.ParticleSystem.MinMaxGradient;
using PlayMode = AssetKits.ParticleImage.Enumerations.PlayMode;

public class ParticleSystemToParticleImage : EditorWindow
{
    const string MenuPath = "Tools/ParticleImage/Convert ParticleSystem → ParticleImage";
    const string UIAdditiveMaterialPath = "Assets/_Common/UI/Shaders/UI_Additive.mat";

    GameObject source;
    float pixelsPerUnit = 100f;
    bool keepMaterial;
    bool additiveToUI = true;
    RectTransform targetParent;
    Vector2 scroll;
    string lastReport = string.Empty;

    readonly List<string> _warnings = new();

    [MenuItem(MenuPath)]
    static void OpenWindow()
    {
        var window = GetWindow<ParticleSystemToParticleImage>(false, "PS → ParticleImage", true);
        window.minSize = new Vector2(420, 320);
        if (Selection.activeGameObject != null && Selection.activeGameObject.GetComponentInChildren<ParticleSystem>(true) != null)
        {
            window.source = Selection.activeGameObject;
        }

        window.Show();
    }

    [MenuItem("GameObject/Effects/Convert To ParticleImage", false, 20)]
    static void OpenFromHierarchy()
    {
        OpenWindow();
    }

    [MenuItem("Assets/Convert To ParticleImage", false, 2000)]
    static void OpenFromProject()
    {
        OpenWindow();
    }

    [MenuItem("Assets/Convert To ParticleImage", true)]
    static bool ValidateOpenFromProject()
    {
        return Selection.activeGameObject != null && Selection.activeGameObject.GetComponentInChildren<ParticleSystem>(true) != null;
    }

    void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Chọn prefab / GameObject chứa ParticleSystem.\n" +
            "• Có Parent (trong Canvas): tạo bản UI trong scene dưới Parent.\n" +
            "• Không có Parent: lưu thành prefab mới \"<tên> UI.prefab\" cạnh prefab gốc.",
            MessageType.Info);

        source = (GameObject)EditorGUILayout.ObjectField("Source", source, typeof(GameObject), true);
        pixelsPerUnit = EditorGUILayout.FloatField(new GUIContent("Pixels Per Unit", "1 world unit của ParticleSystem = bao nhiêu pixel UI. Size/Speed/Radius nhân theo số này."), pixelsPerUnit);
        keepMaterial = EditorGUILayout.Toggle(new GUIContent("Giữ material gốc", "Chỉ giữ khi material dùng shader UI. Shader hạt 3D luôn bị bỏ (trên UI sẽ vẽ thành ô vuông đặc), chỉ lấy texture."), keepMaterial);
        additiveToUI = EditorGUILayout.Toggle(new GUIContent("Additive → UI/Additive", "Material gốc là additive thì gán material UI/Additive (Assets/_Common/UI/Shaders/UI_Additive.mat, tự tạo nếu chưa có) để sáng như bản gốc."), additiveToUI);
        targetParent = (RectTransform)EditorGUILayout.ObjectField("Parent (tùy chọn)", targetParent, typeof(RectTransform), true);

        using (new EditorGUI.DisabledScope(source == null || pixelsPerUnit <= 0f))
        {
            if (GUILayout.Button(targetParent != null ? "Convert vào Scene" : "Convert thành Prefab", GUILayout.Height(32)))
            {
                Convert();
            }
        }

        if (!string.IsNullOrEmpty(lastReport))
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Kết quả", EditorStyles.boldLabel);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.HelpBox(lastReport, MessageType.None);
            EditorGUILayout.EndScrollView();
        }
    }

    void Convert()
    {
        _warnings.Clear();
        GameObject root = BuildNode(source.transform, null, true);

        ParticleImage[] all = root.GetComponentsInChildren<ParticleImage>(true);
        foreach (ParticleImage pi in all)
        {
            pi.Initialize();
        }

        ParticleSystem rootPs = source.GetComponent<ParticleSystem>();
        ParticleImage rootPi = root.GetComponent<ParticleImage>();
        rootPi.PlayMode = rootPs == null || rootPs.main.playOnAwake ? PlayMode.OnAwake : PlayMode.None;

        string result;
        if (targetParent != null)
        {
            root.transform.SetParent(targetParent, false);
            Undo.RegisterCreatedObjectUndo(root, "Convert To ParticleImage");
            Selection.activeGameObject = root;
            result = "Đã tạo \"" + root.name + "\" dưới " + targetParent.name + ".";
        }
        else
        {
            string path = GetOutputPath(root.name);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            DestroyImmediate(root);
            EditorGUIUtility.PingObject(prefab);
            Selection.activeObject = prefab;
            result = "Đã lưu prefab: " + path;
        }

        var sb = new StringBuilder(result).Append('\n').Append("ParticleImage: ").Append(all.Length).Append('\n');
        if (_warnings.Count > 0)
        {
            sb.Append("\nCần chỉnh tay (").Append(_warnings.Count).Append("):\n");
            foreach (string w in _warnings)
            {
                sb.Append("• ").Append(w).Append('\n');
            }
        }

        sb.Append("\nLưu ý: kích thước/tốc độ đã nhân theo Pixels Per Unit, hãy Play để chỉnh lại bằng mắt.");
        lastReport = sb.ToString();
        Debug.Log("[PS→ParticleImage] " + lastReport);
    }

    string GetOutputPath(string fileName)
    {
        string assetPath = AssetDatabase.GetAssetPath(source);
        if (string.IsNullOrEmpty(assetPath))
        {
            GameObject prefabSource = PrefabUtility.GetCorrespondingObjectFromSource(source);
            assetPath = prefabSource != null ? AssetDatabase.GetAssetPath(prefabSource) : string.Empty;
        }

        string folder = string.IsNullOrEmpty(assetPath) ? "Assets" : Path.GetDirectoryName(assetPath).Replace('\\', '/');
        return AssetDatabase.GenerateUniqueAssetPath(folder + "/" + fileName + ".prefab");
    }

    GameObject BuildNode(Transform src, Transform parent, bool isRoot)
    {
        ParticleSystem ps = src.GetComponent<ParticleSystem>();
        var go = new GameObject(isRoot ? src.name + " UI" : src.name, typeof(RectTransform));
        var rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(100f, 100f);

        if (!isRoot)
        {
            rect.localPosition = new Vector3(src.localPosition.x, src.localPosition.y, 0f) * pixelsPerUnit;
            rect.localEulerAngles = new Vector3(0f, 0f, src.localEulerAngles.z);
            rect.localScale = new Vector3(src.localScale.x, src.localScale.y, 1f);
        }

        ParticleImage pi = go.AddComponent<ParticleImage>();
        pi.raycastTarget = false;
        if (ps != null)
        {
            ConvertParticleSystem(ps, pi);
        }
        else
        {
            pi.rateOverTime = 0f;
            pi.loop = false;
            pi.duration = 0.1f;
        }

        foreach (Transform child in src)
        {
            if (child.GetComponentInChildren<ParticleSystem>(true) != null)
            {
                BuildNode(child, rect, false);
            }
        }

        return go;
    }

    void ConvertParticleSystem(ParticleSystem ps, ParticleImage pi)
    {
        string n = ps.name;
        float s = pixelsPerUnit;
        float speedScale = s / 100f;

        ParticleSystem.MainModule main = ps.main;
        pi.duration = main.duration;
        pi.loop = main.loop;
        pi.startDelay = Average(main.startDelay);
        pi.space = main.simulationSpace == ParticleSystemSimulationSpace.World ? Simulation.World : Simulation.Local;
        pi.timeScale = main.useUnscaledTime ? TimeScale.Unscaled : TimeScale.Normal;
        pi.lifetime = Scale(main.startLifetime, 1f);
        pi.startSpeed = Scale(main.startSpeed, speedScale);
        pi.startColor = CopyGradient(main.startColor);
        pi.startSize = Separated(main.startSize3D, main.startSize, main.startSizeX, main.startSizeY, main.startSizeZ, s);
        pi.startRotation = Separated(main.startRotation3D, main.startRotation, main.startRotationX, main.startRotationY, main.startRotationZ, -Mathf.Rad2Deg);

        float avgLifetime = Mathf.Max(0.01f, Average(main.startLifetime));
        float avgSizePx = Average(main.startSize) * s;

        float gravity = Average(main.gravityModifier);
        pi.gravityEnabled = Mathf.Abs(gravity) > 0.0001f;
        if (pi.gravityEnabled)
        {
            pi.gravity = Scale(main.gravityModifier, -9.81f * speedScale);
        }

        ConvertEmission(ps, pi);
        ConvertShape(ps, pi, s);

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        if (col.enabled)
        {
            pi.colorOverLifetime = CopyGradient(col.color);
        }

        ParticleSystem.SizeOverLifetimeModule sol = ps.sizeOverLifetime;
        if (sol.enabled)
        {
            pi.sizeOverLifetime = Separated(sol.separateAxes, sol.size, sol.x, sol.y, sol.z, 1f);
        }

        ParticleSystem.RotationOverLifetimeModule rol = ps.rotationOverLifetime;
        if (rol.enabled)
        {
            float k = -Mathf.Rad2Deg;
            var rotation = new SeparatedMinMaxCurve(0f, rol.separateAxes, true);
            rotation.mainCurve = IntegrateRotation(rol.z, avgLifetime, k);
            rotation.xCurve = IntegrateRotation(rol.x, avgLifetime, k);
            rotation.yCurve = IntegrateRotation(rol.y, avgLifetime, k);
            rotation.zCurve = IntegrateRotation(rol.z, avgLifetime, k);
            pi.rotationOverLifetime = rotation;
            if (Varies(main.startLifetime))
            {
                Warn(n, "Rotation over Lifetime quy đổi theo lifetime trung bình " + avgLifetime.ToString("0.##") + "s, hạt sống lâu/ngắn sẽ xoay khác chút.");
            }
        }

        ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
        if (vel.enabled)
        {
            pi.velocityEnabled = true;
            pi.velocitySpace = vel.space == ParticleSystemSimulationSpace.World ? Simulation.World : Simulation.Local;
            var velocity = new SeparatedMinMaxCurve(0f, true, false);
            velocity.xCurve = Scale(vel.x, speedScale);
            velocity.yCurve = Scale(vel.y, speedScale);
            velocity.zCurve = Scale(vel.z, speedScale);
            velocity.mainCurve = Scale(vel.x, speedScale);
            pi.velocityOverLifetime = velocity;
            if (Average(vel.speedModifier) != 1f || vel.speedModifier.mode != ParticleSystemCurveMode.Constant)
            {
                pi.speedOverLifetime = Scale(vel.speedModifier, 1f);
            }

            if (Average(vel.orbitalX) != 0f || Average(vel.orbitalY) != 0f || Average(vel.orbitalZ) != 0f || Average(vel.radial) != 0f)
            {
                Warn(n, "Velocity over Lifetime: Orbital/Radial không có, dùng Vortex của ParticleImage nếu cần.");
            }
        }

        ParticleSystem.NoiseModule noise = ps.noise;
        if (noise.enabled)
        {
            pi.noiseEnabled = true;
            pi.noiseStrength = Average(noise.strength) * speedScale;
            pi.noiseFrequency = noise.frequency * 100f / s;
            pi.noiseOctaves = Mathf.Max(1, noise.octaveCount);
            Warn(n, "Noise: ParticleImage là noise vận tốc, khác cách PS dịch vị trí → chỉnh lại Strength.");
        }

        ConvertTextureSheet(ps, pi);
        ConvertTrails(ps, pi, avgLifetime, avgSizePx, s);
        ConvertRenderer(ps, pi);
        WarnUnsupported(ps);
    }

    void ConvertEmission(ParticleSystem ps, ParticleImage pi)
    {
        ParticleSystem.EmissionModule emission = ps.emission;
        if (!emission.enabled)
        {
            pi.rateOverTime = 0f;
            pi.rateOverDistance = 0f;
            return;
        }

        pi.rateOverTime = Average(emission.rateOverTime);
        pi.rateOverDistance = Average(emission.rateOverDistance) / pixelsPerUnit;
        if (Varies(emission.rateOverTime))
        {
            Warn(ps.name, "Rate over Time là curve/random → dùng giá trị trung bình " + pi.rateOverTime.ToString("0.##") + ".");
        }

        var bursts = new ParticleSystem.Burst[emission.burstCount];
        emission.GetBursts(bursts);
        float duration = Mathf.Max(0.01f, ps.main.duration);
        foreach (ParticleSystem.Burst burst in bursts)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(Average(burst.count)));
            int cycles = burst.cycleCount <= 0 ? int.MaxValue : burst.cycleCount;
            float interval = Mathf.Max(0.01f, burst.repeatInterval);
            for (int i = 0; i < cycles && i < 50; i++)
            {
                float time = burst.time + i * interval;
                if (i > 0 && time >= duration)
                {
                    break;
                }

                pi.AddBurst(time, count);
            }

            if (burst.probability < 1f)
            {
                Warn(ps.name, "Burst có Probability < 1, ParticleImage luôn bắn.");
            }
        }
    }

    void ConvertShape(ParticleSystem ps, ParticleImage pi, float s)
    {
        ParticleSystem.ShapeModule shape = ps.shape;
        pi.spreadType = SpreadType.Random;
        if (!shape.enabled)
        {
            pi.shape = EmitterShape.Point;
            return;
        }

        float radius = shape.radius * s * Mathf.Max(Mathf.Abs(shape.scale.x), Mathf.Abs(shape.scale.y));
        switch (shape.shapeType)
        {
            case ParticleSystemShapeType.Sphere:
            case ParticleSystemShapeType.Hemisphere:
            case ParticleSystemShapeType.Circle:
            case ParticleSystemShapeType.Donut:
                pi.shape = EmitterShape.Circle;
                pi.circleRadius = radius;
                pi.emitOnSurface = shape.radiusThickness >= 0.99f;
                pi.emitterThickness = pi.emitOnSurface ? 0f : radius * shape.radiusThickness;
                if (shape.arc < 359.9f)
                {
                    Warn(ps.name, "Shape Arc " + shape.arc.ToString("0") + "° không hỗ trợ, đang phát cả vòng tròn.");
                }

                break;
            case ParticleSystemShapeType.Cone:
            case ParticleSystemShapeType.ConeVolume:
                pi.shape = EmitterShape.Directional;
                pi.directionAngle = Mathf.Clamp(shape.angle * 2f, 0f, 360f);
                Warn(ps.name, "Shape Cone → Directional (góc " + pi.directionAngle.ToString("0") + "°, hướng lên). Kiểm tra lại hướng bắn.");
                break;
            case ParticleSystemShapeType.Box:
            case ParticleSystemShapeType.BoxShell:
            case ParticleSystemShapeType.BoxEdge:
            case ParticleSystemShapeType.Rectangle:
                pi.shape = EmitterShape.Rectangle;
                pi.rectWidth = Mathf.Abs(shape.scale.x) * s;
                pi.rectHeight = Mathf.Abs(shape.scale.y) * s;
                pi.emitOnSurface = shape.shapeType == ParticleSystemShapeType.Box || shape.shapeType == ParticleSystemShapeType.Rectangle;
                pi.emitterThickness = 0f;
                break;
            case ParticleSystemShapeType.SingleSidedEdge:
                pi.shape = EmitterShape.Line;
                pi.lineLength = radius * 2f;
                break;
            default:
                pi.shape = EmitterShape.Point;
                Warn(ps.name, "Shape " + shape.shapeType + " không có trên UI → dùng Point.");
                break;
        }

        if (shape.position != Vector3.zero || shape.rotation != Vector3.zero)
        {
            Warn(ps.name, "Shape có Position/Rotation offset → không chuyển được, dời GameObject nếu cần.");
        }
    }

    void ConvertTextureSheet(ParticleSystem ps, ParticleImage pi)
    {
        ParticleSystem.TextureSheetAnimationModule sheet = ps.textureSheetAnimation;
        if (!sheet.enabled)
        {
            return;
        }

        if (sheet.mode != ParticleSystemAnimationMode.Grid)
        {
            Warn(ps.name, "Texture Sheet kiểu Sprites không hỗ trợ, cần đổi sang Grid.");
            return;
        }

        pi.textureSheetEnabled = true;
        pi.textureTile = new Vector2Int(Mathf.Max(1, sheet.numTilesX), Mathf.Max(1, sheet.numTilesY));
        int frames = sheet.animation == ParticleSystemAnimationType.SingleRow ? pi.textureTile.x : pi.textureTile.x * pi.textureTile.y;
        if (sheet.animation == ParticleSystemAnimationType.SingleRow)
        {
            Warn(ps.name, "Texture Sheet Single Row → ParticleImage chạy cả sheet, kiểm tra lại frame.");
        }

        switch (sheet.timeMode)
        {
            case ParticleSystemAnimationTimeMode.FPS:
                pi.textureSheetType = SheetType.FPS;
                pi.textureSheetFPS = Mathf.Max(1, Mathf.RoundToInt(sheet.fps));
                break;
            case ParticleSystemAnimationTimeMode.Speed:
                pi.textureSheetType = SheetType.Speed;
                pi.textureSheetFrameSpeedRange = new SpeedRange(sheet.speedRange.x, sheet.speedRange.y);
                break;
            default:
                pi.textureSheetType = SheetType.Lifetime;
                break;
        }

        pi.textureSheetFrameOverTime = Scale(sheet.frameOverTime, frames);
        pi.textureSheetStartFrame = Scale(sheet.startFrame, frames);
        pi.textureSheetCycles = Mathf.Max(1, sheet.cycleCount);
    }

    void ConvertTrails(ParticleSystem ps, ParticleImage pi, float avgLifetime, float avgSizePx, float s)
    {
        ParticleSystem.TrailModule trails = ps.trails;
        if (!trails.enabled)
        {
            return;
        }

        pi.trailsEnabled = true;
        pi.trailRatio = trails.ratio;
        pi.trailLifetime = Average(trails.lifetime) * avgLifetime;
        pi.minimumVertexDistance = trails.minVertexDistance * s;
        pi.trailWidth = Scale(trails.widthOverTrail, trails.sizeAffectsWidth ? avgSizePx : s);
        pi.trailColorOverLifetime = CopyGradient(trails.colorOverLifetime);
        pi.trailColorOverTrail = CopyGradient(trails.colorOverTrail);
        pi.inheritParticleColor = trails.inheritParticleColor;
        pi.dieWithParticle = trails.dieWithParticles;
        _ = pi.particleTrailRenderer;
        Warn(ps.name, "Trails: texture/material của trail cần gán tay trên object \"Trails\".");
    }

    void ConvertRenderer(ParticleSystem ps, ParticleImage pi)
    {
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer == null)
        {
            return;
        }

        if (!renderer.enabled)
        {
            pi.enabled = false;
            Warn(ps.name, "Renderer đang tắt → ParticleImage cũng tắt.");
        }

        Material material = renderer.sharedMaterial;
        if (material != null)
        {
            pi.texture = GetMainTexture(material);
            if (pi.texture == null)
            {
                Warn(ps.name, "Không tìm thấy texture trong material \"" + material.name + "\", gán tay.");
            }

            bool uiShader = IsUIShader(material);
            if (keepMaterial && uiShader)
            {
                pi.material = material;
            }
            else
            {
                if (keepMaterial)
                {
                    Warn(ps.name, "Material \"" + material.name + "\" dùng shader 3D (" + ShaderName(material) + ") → bỏ, chỉ lấy texture.");
                }

                if (IsAdditive(material))
                {
                    Material additive = additiveToUI ? GetUIAdditiveMaterial() : null;
                    if (additive != null)
                    {
                        pi.material = additive;
                    }
                    else
                    {
                        Warn(ps.name, "Material \"" + material.name + "\" là additive, UI mặc định là alpha blend → hạt sẽ tối hơn bản gốc.");
                    }
                }
            }
        }

        switch (renderer.renderMode)
        {
            case ParticleSystemRenderMode.Billboard:
                break;
            case ParticleSystemRenderMode.Stretch:
                pi.alignToDirection = true;
                Warn(ps.name, "Render Stretched → Align To Direction (không kéo dài hạt), tăng Start Size X nếu cần.");
                break;
            default:
                Warn(ps.name, "Render Mode " + renderer.renderMode + " không hỗ trợ, hiển thị như Billboard.");
                break;
        }
    }

    void WarnUnsupported(ParticleSystem ps)
    {
        string n = ps.name;
        if (ps.limitVelocityOverLifetime.enabled) Warn(n, "Limit Velocity over Lifetime không có → dùng Speed over Lifetime để giảm tốc.");
        if (ps.forceOverLifetime.enabled) Warn(n, "Force over Lifetime không có → dùng Gravity/Velocity.");
        if (ps.inheritVelocity.enabled) Warn(n, "Inherit Velocity không có.");
        if (ps.externalForces.enabled) Warn(n, "External Forces không có.");
        if (ps.collision.enabled) Warn(n, "Collision không có.");
        if (ps.trigger.enabled) Warn(n, "Triggers không có.");
        if (ps.lights.enabled) Warn(n, "Lights không có.");
        if (ps.customData.enabled) Warn(n, "Custom Data không có.");
        if (ps.colorBySpeed.enabled) Warn(n, "Color by Speed chưa chuyển (đơn vị tốc độ khác), chỉnh tay.");
        if (ps.sizeBySpeed.enabled) Warn(n, "Size by Speed chưa chuyển (đơn vị tốc độ khác), chỉnh tay.");
        if (ps.rotationBySpeed.enabled) Warn(n, "Rotation by Speed chưa chuyển, chỉnh tay.");
        if (ps.subEmitters.enabled && ps.subEmitters.subEmittersCount > 0) Warn(n, "Sub Emitters cần gán tay trong mục Sub Emitter của ParticleImage.");
        if (ps.main.maxParticles < 1000) Warn(n, "Max Particles " + ps.main.maxParticles + " không có, ParticleImage không giới hạn số hạt.");
    }

    void Warn(string psName, string message)
    {
        _warnings.Add("[" + psName + "] " + message);
    }

    static Texture GetMainTexture(Material material)
    {
        string[] names = { "_MainTex", "_BaseMap", "_BaseTex", "_MainTexture", "_Texture" };
        foreach (string prop in names)
        {
            if (material.HasProperty(prop) && material.GetTexture(prop) != null)
            {
                return material.GetTexture(prop);
            }
        }

        return material.mainTexture;
    }

    static string ShaderName(Material material)
    {
        return material.shader != null ? material.shader.name : string.Empty;
    }

    static bool IsUIShader(Material material)
    {
        string shaderName = ShaderName(material);
        return shaderName.StartsWith("UI/") || shaderName.Contains("/UI/") || shaderName.StartsWith("TextMeshPro/");
    }

    static bool IsAdditive(Material material)
    {
        string shaderName = ShaderName(material).ToLowerInvariant();
        if (shaderName.Contains("add") || shaderName.Contains("glow"))
        {
            return true;
        }

        if (shaderName.Contains("particles/standard") && material.HasProperty("_Mode") && Mathf.RoundToInt(material.GetFloat("_Mode")) == 4)
        {
            return true;
        }

        return material.HasProperty("_DstBlend") && Mathf.RoundToInt(material.GetFloat("_DstBlend")) == (int)UnityEngine.Rendering.BlendMode.One;
    }

    Material _uiAdditive;

    Material GetUIAdditiveMaterial()
    {
        if (_uiAdditive != null)
        {
            return _uiAdditive;
        }

        _uiAdditive = AssetDatabase.LoadAssetAtPath<Material>(UIAdditiveMaterialPath);
        if (_uiAdditive != null)
        {
            return _uiAdditive;
        }

        Shader shader = Shader.Find("UI/Additive");
        if (shader == null)
        {
            return null;
        }

        _uiAdditive = new Material(shader) { name = "UI_Additive" };
        AssetDatabase.CreateAsset(_uiAdditive, UIAdditiveMaterialPath);
        AssetDatabase.SaveAssets();
        return _uiAdditive;
    }

    static SeparatedMinMaxCurve Separated(bool separated, MinMaxCurve main, MinMaxCurve x, MinMaxCurve y, MinMaxCurve z, float k)
    {
        var curve = new SeparatedMinMaxCurve(0f, separated, true);
        curve.mainCurve = Scale(main, k);
        curve.xCurve = Scale(x, k);
        curve.yCurve = Scale(y, k);
        curve.zCurve = Scale(z, k);
        return curve;
    }

    static MinMaxCurve Scale(MinMaxCurve c, float k)
    {
        switch (c.mode)
        {
            case ParticleSystemCurveMode.TwoConstants:
                return new MinMaxCurve(c.constantMin * k, c.constantMax * k);
            case ParticleSystemCurveMode.Curve:
                return new MinMaxCurve(c.curveMultiplier * k, Clone(c.curve));
            case ParticleSystemCurveMode.TwoCurves:
                return new MinMaxCurve(c.curveMultiplier * k, Clone(c.curveMin), Clone(c.curveMax));
            default:
                return new MinMaxCurve(c.constant * k);
        }
    }

    static MinMaxCurve IntegrateRotation(MinMaxCurve velocity, float lifetime, float k)
    {
        float scale = k * lifetime;
        switch (velocity.mode)
        {
            case ParticleSystemCurveMode.TwoConstants:
                return new MinMaxCurve(velocity.constantMin * scale, velocity.constantMax * scale);
            case ParticleSystemCurveMode.Curve:
                return new MinMaxCurve(1f, IntegrateCurve(velocity.curve, velocity.curveMultiplier * scale));
            case ParticleSystemCurveMode.TwoCurves:
                return new MinMaxCurve(1f,
                    IntegrateCurve(velocity.curveMin, velocity.curveMultiplier * scale),
                    IntegrateCurve(velocity.curveMax, velocity.curveMultiplier * scale));
            default:
                return new MinMaxCurve(velocity.constant * scale);
        }
    }

    static AnimationCurve IntegrateCurve(AnimationCurve curve, float scale)
    {
        const int Steps = 20;
        var result = new AnimationCurve();
        float sum = 0f;
        float prev = curve != null ? curve.Evaluate(0f) : 0f;
        result.AddKey(0f, 0f);
        for (int i = 1; i <= Steps; i++)
        {
            float t = i / (float)Steps;
            float value = curve != null ? curve.Evaluate(t) : 0f;
            sum += (prev + value) * 0.5f / Steps;
            prev = value;
            result.AddKey(t, sum * scale);
        }

        for (int i = 0; i < result.length; i++)
        {
            result.SmoothTangents(i, 0f);
        }

        return result;
    }

    static float Average(MinMaxCurve c)
    {
        switch (c.mode)
        {
            case ParticleSystemCurveMode.TwoConstants:
                return (c.constantMin + c.constantMax) * 0.5f;
            case ParticleSystemCurveMode.Curve:
                return c.curveMultiplier * AverageCurve(c.curve);
            case ParticleSystemCurveMode.TwoCurves:
                return c.curveMultiplier * (AverageCurve(c.curveMin) + AverageCurve(c.curveMax)) * 0.5f;
            default:
                return c.constant;
        }
    }

    static bool Varies(MinMaxCurve c)
    {
        return c.mode != ParticleSystemCurveMode.Constant;
    }

    static float AverageCurve(AnimationCurve curve)
    {
        if (curve == null || curve.length == 0)
        {
            return 0f;
        }

        const int Samples = 20;
        float sum = 0f;
        for (int i = 0; i <= Samples; i++)
        {
            sum += curve.Evaluate(i / (float)Samples);
        }

        return sum / (Samples + 1);
    }

    static AnimationCurve Clone(AnimationCurve curve)
    {
        return curve != null ? new AnimationCurve(curve.keys) { preWrapMode = curve.preWrapMode, postWrapMode = curve.postWrapMode } : new AnimationCurve();
    }

    static Gradient Clone(Gradient gradient)
    {
        if (gradient == null)
        {
            return new Gradient();
        }

        var copy = new Gradient { mode = gradient.mode };
        copy.SetKeys(gradient.colorKeys, gradient.alphaKeys);
        return copy;
    }

    static MinMaxGradient CopyGradient(MinMaxGradient g)
    {
        MinMaxGradient copy;
        switch (g.mode)
        {
            case ParticleSystemGradientMode.TwoColors:
                copy = new MinMaxGradient(g.colorMin, g.colorMax);
                break;
            case ParticleSystemGradientMode.Gradient:
                copy = new MinMaxGradient(Clone(g.gradient));
                break;
            case ParticleSystemGradientMode.TwoGradients:
                copy = new MinMaxGradient(Clone(g.gradientMin), Clone(g.gradientMax));
                break;
            case ParticleSystemGradientMode.RandomColor:
                copy = new MinMaxGradient(Clone(g.gradient)) { mode = ParticleSystemGradientMode.RandomColor };
                break;
            default:
                copy = new MinMaxGradient(g.color);
                break;
        }

        return copy;
    }
}
