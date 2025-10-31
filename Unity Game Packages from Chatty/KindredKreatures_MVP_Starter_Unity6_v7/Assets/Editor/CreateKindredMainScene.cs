using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class KindredSceneBuilder
{
    [MenuItem("Kindred/Create Main Scene (Auto)")]
    public static void CreateMainScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Main";

        // Camera
        var camGO = new GameObject("Main Camera");
        var cam = camGO.AddComponent<Camera>();
        camGO.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 8, -10);
        cam.transform.rotation = Quaternion.Euler(30, 0, 0);
        camGO.AddComponent<CameraBumpOnMoment>();

        // Light
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.color = new Color(1f, 0.96f, 0.9f);

        // Materials
        var matDir = "Assets/Materials";
        if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder("Assets", "Materials");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) lit = Shader.Find("Standard");
        Material mint = CreateMat(matDir + "/Mint.mat", lit, new Color(0.655f, 0.918f, 0.812f));
        Material coral = CreateMat(matDir + "/Coral.mat", lit, new Color(1.0f, 0.663f, 0.607f));
        Material sky   = CreateMat(matDir + "/SkyBlue.mat", lit, new Color(0.482f, 0.812f, 1.0f));
        Material sand  = CreateMat(matDir + "/WarmSand.mat", lit, new Color(0.973f, 0.957f, 0.933f));
        Material lilac = CreateMat(matDir + "/Lilac.mat", lit, new Color(0.894f, 0.8f, 0.96f));
        Material pulseMat = CreateMat(matDir + "/PulseRing.mat", lit, new Color(0.6f,0.85f,1f,0.7f));

        // Ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2, 1, 2);
        ground.GetComponent<MeshRenderer>().sharedMaterial = sand;

        // Managers
        var gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();
        var sm = new GameObject("SessionManager");
        sm.AddComponent<SessionManager>();

        // Canvas
        var canvasGO = new GameObject("Canvas", typeof(Canvas));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // Meter
        var meterGO = new GameObject("KindredMeter", typeof(Image));
        meterGO.transform.SetParent(canvasGO.transform, false);
        var img = meterGO.GetComponent<Image>();
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillOrigin = (int)Image.Origin360.Top;
        img.fillAmount = 0f;
        img.color = new Color(0.482f, 0.812f, 1.0f, 0.85f);
        var rect = meterGO.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(100, 100);
        rect.sizeDelta = new Vector2(120, 120);
        meterGO.AddComponent<KindredMeterUI>();

        // Summary Panel
        var panelGO = new GameObject("SessionSummaryPanel", typeof(Image), typeof(CanvasGroup));
        panelGO.transform.SetParent(canvasGO.transform, false);
        var pimg = panelGO.GetComponent<Image>();
        pimg.color = new Color(0f, 0f, 0f, 0.3f);
        var prect = panelGO.GetComponent<RectTransform>();
        prect.anchorMin = new Vector2(0.5f, 0.5f);
        prect.anchorMax = new Vector2(0.5f, 0.5f);
        prect.anchoredPosition = Vector2.zero;
        prect.sizeDelta = new Vector2(520, 280);
        prect.localScale = Vector3.one;

        // Inner card
        var cardGO = new GameObject("Card", typeof(Image));
        cardGO.transform.SetParent(panelGO.transform, false);
        var cimg = cardGO.GetComponent<Image>();
        cimg.color = new Color(0.97f, 0.95f, 0.93f, 0.95f);
        var crect = cardGO.GetComponent<RectTransform>();
        crect.sizeDelta = new Vector2(500, 260);
        crect.anchoredPosition = Vector2.zero;

        // Texts
        var syncGO = CreateText(cardGO.transform, "SyncsText", "Kindred Syncs: 0", new Vector2(0, 60));
        var kpGO   = CreateText(cardGO.transform, "KPText", "Kindred Points: 0", new Vector2(0, 20));
        var timeGO = CreateText(cardGO.transform, "TimeText", "Time: 0.0s", new Vector2(0, -20));

        // Button
        var btnGO = new GameObject("ContinueButton", typeof(Image), typeof(Button));
        btnGO.transform.SetParent(cardGO.transform, false);
        var brect = btnGO.GetComponent<RectTransform>();
        brect.sizeDelta = new Vector2(180, 36);
        brect.anchoredPosition = new Vector2(0, -80);
        var bimg = btnGO.GetComponent<Image>(); bimg.color = new Color(0.482f, 0.812f, 1.0f, 0.9f);
        var btxt = CreateText(btnGO.transform, "Label", "Continue (Tab)", Vector2.zero);
        var btn = btnGO.GetComponent<Button>();

        var summary = canvasGO.AddComponent<SessionSummaryUI>();
        summary.panel = panelGO;
        summary.syncText = syncGO.GetComponent<Text>();
        summary.kpText = kpGO.GetComponent<Text>();
        summary.timeText = timeGO.GetComponent<Text>();
        btn.onClick.AddListener(summary.OnContinue);

        // Hide at start
        panelGO.SetActive(false);

        // Control Overlay
        var overlayGO = new GameObject("ControlOverlay", typeof(Image), typeof(CanvasGroup));
        overlayGO.transform.SetParent(canvasGO.transform, false);
        var oimg = overlayGO.GetComponent<Image>();
        oimg.color = new Color(0f, 0f, 0f, 0.18f);
        var orect = overlayGO.GetComponent<RectTransform>();
        orect.anchorMin = new Vector2(0.5f, 0.5f);
        orect.anchorMax = new Vector2(0.5f, 0.5f);
        orect.anchoredPosition = new Vector2(0, -260);
        orect.sizeDelta = new Vector2(760, 150);
        var lines = new []{
            "Move: W A S D     |     Pulse: Space     |     Record Echo: R     |     Replay Echo: F",
            "Cycle Cosmetic: C     |     Show Summary: Tab",
            "This overlay will fade after your first input."
        };
        CreateText(overlayGO.transform, "Line1", lines[0], new Vector2(0, 30));
        CreateText(overlayGO.transform, "Line2", lines[1], new Vector2(0, 0));
        CreateText(overlayGO.transform, "Line3", lines[2], new Vector2(0, -30));
        overlayGO.AddComponent<ControlOverlayUI>();

        // Pulse prefab (quad with PulseRing)
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "PulseRingPrefab";
        var qmr = quad.GetComponent<MeshRenderer>();
        qmr.sharedMaterial = pulseMat;
        quad.transform.localScale = new Vector3(1,1,1);
        quad.AddComponent<PulseRing>();
        GameObject.DestroyImmediate(quad.GetComponent<Collider>());
        var prefabDir = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(prefabDir)) AssetDatabase.CreateFolder("Assets", "Prefabs");
        string pulsePath = prefabDir + "/PulseRing.prefab";
        var pulsePrefab = PrefabUtility.SaveAsPrefabAsset(quad, pulsePath);
        GameObject.DestroyImmediate(quad);

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        var cc = player.AddComponent<CharacterController>();
        cc.center = new Vector3(0, 1, 0);
        cc.height = 2;
        player.transform.position = new Vector3(-3, 1, -2);
        var playerMR = player.GetComponent<MeshRenderer>();
        var pc = player.AddComponent<KreatureController>();
        playerMR.sharedMaterial = mint;

        var pEmit = player.AddComponent<PulseEmitter>();
        pEmit.pulsePrefab = pulsePrefab;
        pEmit.radius = 3.5f;
        var pSFX = player.AddComponent<AudioSFXSynth>();
        var pHook = player.AddComponent<HookPulseSFX>(); pHook.emitter = pEmit;

        // Cosmetics
        var cos = player.AddComponent<CosmeticsManager>();
        cos.playerRenderer = playerMR;
        cos.palette = new Material[]{ mint, coral, lilac, sky };
        cos.unlockAtKP = new int[]{ 0, 10, 20, 30 };

        // Echo
        var echoRecorder = player.AddComponent<EchoRecorder>();
        var ghostParent = new GameObject("EchoSpawn").transform;
        echoRecorder.ghostParent = ghostParent;
        var ghost = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ghost.name = "EchoGhostPrefab";
        ghost.transform.localScale = Vector3.one * 0.6f;
        ghost.GetComponent<MeshRenderer>().sharedMaterial = sky;
        var eg = ghost.AddComponent<EchoGhost>();
        GameObject.DestroyImmediate(ghost.GetComponent<Collider>());
        string ghostPath = prefabDir + "/EchoGhost.prefab";
        var ghostPrefab = PrefabUtility.SaveAsPrefabAsset(ghost, ghostPath);
        GameObject.DestroyImmediate(ghost);
        echoRecorder.ghostPrefab = ghostPrefab;

        // AI Kindred
        var ai = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ai.name = "AIKindred";
        ai.transform.position = new Vector3(-1.5f, 0.5f, -2);
        ai.transform.localScale = Vector3.one * 0.75f;
        ai.GetComponent<MeshRenderer>().sharedMaterial = coral;
        var aic = ai.AddComponent<AIKindred>();
        aic.target = player.transform;
        var aiEmit = ai.AddComponent<PulseEmitter>();
        aiEmit.pulsePrefab = pulsePrefab;
        aiEmit.radius = 3.5f;
        var aiSFX = ai.AddComponent<AudioSFXSynth>();
        var aiHook = ai.AddComponent<HookPulseSFX>(); aiHook.emitter = aiEmit;
        GameObject.DestroyImmediate(ai.GetComponent<Collider>());

        // Bridge of Kindred (animated planks)
        var bridgeRoot = new GameObject("BridgeOfKindred");
        var bc = bridgeRoot.AddComponent<BridgeController>();
        bc.player = pc;
        bc.ai = aic;
        bc.syncWindow = 0.25f;
        bc.kpPerSync = 3;

        int plankCount = 5;
        var planks = new BridgePlank[plankCount];
        for (int i = 0; i < plankCount; i++)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "Plank_" + i;
            p.transform.SetParent(bridgeRoot.transform);
            p.transform.localScale = new Vector3(1.5f, 0.2f, 1.5f);
            p.transform.localPosition = new Vector3(i * 1.6f, 0.0f, 0);
            p.GetComponent<MeshRenderer>().sharedMaterial = (i % 2 == 0) ? mint : sky;
            var bp = p.AddComponent<BridgePlank>();
            bp.SetStartOffset(new Vector3(0, -0.35f, 0));
            bp.SetTargetLocalPos(new Vector3(i * 1.6f, 0.0f, 0));
            var thunk = p.AddComponent<AudioSFXSynth>(); // attach thunk generator
            p.AddComponent<AudioSource>(); // used by BridgePlank to Play()
            planks[i] = bp;
        }
        bc.planks = planks;

        // Hook emitters to pulses
        pc.OnPulse += pEmit.Emit;
        aic.OnAIPulse += aiEmit.Emit;

        // Little interactable garden
        for(int i=0;i<4;i++){
            var flower = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            flower.name = "Flower_"+i;
            flower.transform.position = new Vector3(-4 + i*2.2f, 0.5f, 2.5f);
            flower.transform.localScale = new Vector3(0.3f, 0.5f, 0.3f);
            var fr = flower.GetComponent<MeshRenderer>(); fr.sharedMaterial = lilac;
            flower.AddComponent<BloomFlower>();
        }
        var toggle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        toggle.name = "ToggleSwitch";
        toggle.transform.position = new Vector3(3.5f, 0.5f, -1.5f);
        toggle.transform.localScale = new Vector3(0.6f, 0.3f, 0.6f);
        var tr = toggle.GetComponent<MeshRenderer>(); tr.sharedMaterial = mint;
        toggle.AddComponent<ToggleSwitch>();

        // Save scene
        var scenePath = "Assets/Scenes/Main.unity";
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Kindred", "Main scene created with VFX, SFX, camera bump, and pulse-reactive objects.\nOpen Assets/Scenes/Main and press Play!", "Nice!");
    }

    static Material CreateMat(string path, Shader shader, Color c)
    {
        var mat = new Material(shader);
        if (shader != null && shader.name.Contains("Universal Render Pipeline/Lit"))
        {
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
            else mat.color = c;
            if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1); // transparent for pulse if needed
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0);
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", 2);
        }
        else
        {
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
        }
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static GameObject CreateText(Transform parent, string name, string content, Vector2 anchored)
    {
        var go = new GameObject(name, typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.text = content;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.alignment = TextAnchor.MiddleCenter;
        t.color = new Color(0.15f,0.2f,0.25f,1f);
        var r = go.GetComponent<RectTransform>();
        r.sizeDelta = new Vector2(700, 28);
        r.anchoredPosition = anchored;
        return go;
    }
}
