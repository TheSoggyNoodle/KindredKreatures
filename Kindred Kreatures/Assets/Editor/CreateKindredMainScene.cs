using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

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
        cam.transform.position = new Vector3(0, 10, -12);
        cam.transform.rotation = Quaternion.Euler(35, 0, 0);
        camGO.AddComponent<CameraKick>();

        // Light
        var lightGO = new GameObject("Directional Light");
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(60, -30, 0);
        light.color = new Color(1f, 0.96f, 0.9f);
        light.intensity = 1.1f;

        // Materials
        var matDir = "Assets/Materials";
        if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder("Assets", "Materials");
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) lit = Shader.Find("Standard");
        Material mint = CreateMat(matDir + "/Mint.mat", lit, new Color(0.655f, 0.918f, 0.812f));
        Material coral = CreateMat(matDir + "/Coral.mat", lit, new Color(1.0f, 0.663f, 0.607f));
        Material sky   = CreateMat(matDir + "/SkyBlue.mat", lit, new Color(0.482f, 0.812f, 1.0f));
        Material sand  = CreateMat(matDir + "/WarmSand.mat", lit, new Color(0.95f, 0.96f, 0.93f));
        Material lilac = CreateMat(matDir + "/Lilac.mat", lit, new Color(0.894f, 0.8f, 0.96f));
        Material leaf  = CreateMat(matDir + "/Leaf.mat", lit, new Color(0.68f, 0.88f, 0.72f));
        Material trunk = CreateMat(matDir + "/Trunk.mat", lit, new Color(0.73f, 0.62f, 0.49f));
        Material portalMat = CreateMat(matDir + "/PortalBlue.mat", lit, new Color(0.48f, 0.81f, 1.0f));

        // Pulse mat
        var pulseMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        if (pulseMat.HasProperty("_BaseColor")) pulseMat.SetColor("_BaseColor", new Color(0.48f, 0.81f, 1.0f, 0.85f));
        var surfProp = Shader.PropertyToID("_Surface");
        if (pulseMat.HasProperty(surfProp)) pulseMat.SetFloat(surfProp, 1f);
        pulseMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        pulseMat.renderQueue = 3000;
        AssetDatabase.CreateAsset(pulseMat, "Assets/Materials/PulseMat.mat");

        // Ground
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(3, 1, 3);
        ground.GetComponent<MeshRenderer>().sharedMaterial = sand;

        // Managers
        var gm = new GameObject("GameManager"); gm.AddComponent<GameManager>();
        var sm = new GameObject("SessionManager"); sm.AddComponent<SessionManager>();
        var sfx = new GameObject("SfxBank"); sfx.AddComponent<SfxBank>();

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
        img.type = Image.Type.Filled; img.fillMethod = Image.FillMethod.Radial360; img.fillOrigin = (int)Image.Origin360.Top; img.fillAmount = 0f;
        img.color = new Color(0.482f, 0.812f, 1.0f, 0.85f);
        var rect = meterGO.GetComponent<RectTransform>(); rect.anchoredPosition = new Vector2(100, 100); rect.sizeDelta = new Vector2(120, 120);
        meterGO.AddComponent<KindredMeterUI>();

        // Round HUD (TMP)
        var hudGO = new GameObject("RoundHUD", typeof(TextMeshProUGUI));
        hudGO.transform.SetParent(canvasGO.transform, false);
        var hrect = hudGO.GetComponent<RectTransform>(); hrect.anchorMin = new Vector2(0.5f, 1f); hrect.anchorMax = new Vector2(0.5f, 1f); hrect.anchoredPosition = new Vector2(0, -40); hrect.sizeDelta = new Vector2(900, 38);
        var htext = hudGO.GetComponent<TextMeshProUGUI>(); htext.alignment = TextAlignmentOptions.Center; htext.fontSize = 30; htext.text = "Round 1: 0/N | Time: 60";
        var hud = canvasGO.AddComponent<RoundHUD>(); hud.label = htext;

        // Summary Panel (TMP)
        var panelGO = new GameObject("SessionSummaryPanel", typeof(Image), typeof(CanvasGroup));
        panelGO.transform.SetParent(canvasGO.transform, false);
        var pimg = panelGO.GetComponent<Image>(); pimg.color = new Color(0f,0f,0f,0.3f);
        var prect = panelGO.GetComponent<RectTransform>(); prect.anchorMin=prect.anchorMax=new Vector2(0.5f,0.5f); prect.anchoredPosition=Vector2.zero; prect.sizeDelta=new Vector2(560,320);
        var cardGO = new GameObject("Card", typeof(Image)); cardGO.transform.SetParent(panelGO.transform,false);
        var cimg = cardGO.GetComponent<Image>(); cimg.color = new Color(0.97f,0.95f,0.93f,0.95f);
        var crect = cardGO.GetComponent<RectTransform>(); crect.sizeDelta=new Vector2(540,300); crect.anchoredPosition=Vector2.zero;
        var syncGO = CreateTMP(cardGO.transform, "SyncsText", "Kindred Syncs: 0", new Vector2(0, 80));
        var kpGO   = CreateTMP(cardGO.transform, "KPText",    "Kindred Points: 0", new Vector2(0, 40));
        var timeGO = CreateTMP(cardGO.transform, "TimeText",  "Time: 0.0s",        new Vector2(0, 0));
        var extraGO= CreateTMP(cardGO.transform, "ExtraText", "Captures: 0   |   Max Combo: 0", new Vector2(0, -40));
        var btnGO = new GameObject("ContinueButton", typeof(Image), typeof(Button)); btnGO.transform.SetParent(cardGO.transform, false);
        var brect = btnGO.GetComponent<RectTransform>(); brect.sizeDelta=new Vector2(200,38); brect.anchoredPosition=new Vector2(0,-90);
        var bimg = btnGO.GetComponent<Image>(); bimg.color = new Color(0.482f, 0.812f, 1.0f, 0.9f);
        var btxt = CreateTMP(btnGO.transform, "Label", "Continue (Tab)", Vector2.zero);
        var btn = btnGO.GetComponent<Button>();
        var summary = canvasGO.AddComponent<SessionSummaryUI>();
        summary.panel = panelGO;
        summary.syncText = syncGO.GetComponent<TextMeshProUGUI>();
        summary.kpText   = kpGO.GetComponent<TextMeshProUGUI>();
        summary.timeText = timeGO.GetComponent<TextMeshProUGUI>();
        summary.extraText= extraGO.GetComponent<TextMeshProUGUI>();
        btn.onClick.AddListener(summary.OnContinue);
        panelGO.SetActive(false);

        // Control Overlay (TMP)
        var overlayGO = new GameObject("ControlOverlay", typeof(Image), typeof(CanvasGroup));
        overlayGO.transform.SetParent(canvasGO.transform, false);
        var oimg = overlayGO.GetComponent<Image>(); oimg.color = new Color(0f, 0f, 0f, 0.18f);
        var orect = overlayGO.GetComponent<RectTransform>(); orect.anchorMin=orect.anchorMax=new Vector2(0.5f,0.5f); orect.anchoredPosition=new Vector2(0,-260); orect.sizeDelta=new Vector2(980,160);
        var lines = new []{
            "Goal: Pulse together to nudge logs into the blue portal! Combo = bigger nudges.",
            "Beware wind streams. Pulse near flowers to bloom + magnetize nearby logs.",
            "Move: WASD | Pulse: Space | Echo: R/F | Cosmetic: C | Summary: Tab"
        };
        CreateTMP(overlayGO.transform, "L1", lines[0], new Vector2(0, 40));
        CreateTMP(overlayGO.transform, "L2", lines[1], new Vector2(0, 10));
        CreateTMP(overlayGO.transform, "L3", lines[2], new Vector2(0, -20));
        var overlay = overlayGO.AddComponent<ControlOverlayUI>(); overlay.group = overlayGO.GetComponent<CanvasGroup>(); overlay.fadeDuration = 0.35f;

        // Prefabs dir
        var prefabDir = "Assets/Prefabs"; if (!AssetDatabase.IsValidFolder(prefabDir)) AssetDatabase.CreateFolder("Assets", "Prefabs");

        // Pulse prefab
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad); quad.name = "PulseRingPrefab";
        var qmr = quad.GetComponent<MeshRenderer>(); qmr.sharedMaterial = pulseMat;
        quad.transform.localScale = new Vector3(1,1,1);
        quad.transform.rotation = Quaternion.Euler(90, 0, 0);
        quad.AddComponent<PulseRing>(); GameObject.DestroyImmediate(quad.GetComponent<Collider>());
        string pulsePath = prefabDir + "/PulseRing.prefab"; var pulsePrefab = PrefabUtility.SaveAsPrefabAsset(quad, pulsePath); GameObject.DestroyImmediate(quad);

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name = "Player";
        var cc = player.AddComponent<CharacterController>(); cc.center=new Vector3(0,1,0); cc.height=2;
        player.transform.position = new Vector3(-3, 1, -2);
        var playerMR = player.GetComponent<MeshRenderer>(); playerMR.sharedMaterial = mint;
        var pc = player.AddComponent<KreatureController>();
        var pEmit = player.AddComponent<PulseEmitter>(); pEmit.pulsePrefab=pulsePrefab; pEmit.radius=2.8f;
        var cos = player.AddComponent<CosmeticsManager>(); cos.playerRenderer = playerMR; cos.palette = new Material[]{ mint, coral, lilac, sky, sand, leaf }; cos.unlockAtKP = new int[]{ 0,10,20,30,50,70 };

        // Echo
        var echoRecorder = player.AddComponent<EchoRecorder>();
        var ghostParent = new GameObject("EchoSpawn").transform; echoRecorder.ghostParent = ghostParent;
        var ghost = GameObject.CreatePrimitive(PrimitiveType.Sphere); ghost.name="EchoGhostPrefab"; ghost.transform.localScale = Vector3.one*0.6f; ghost.GetComponent<MeshRenderer>().sharedMaterial = sky;
        ghost.AddComponent<EchoGhost>(); GameObject.DestroyImmediate(ghost.GetComponent<Collider>());
        string ghostPath = prefabDir + "/EchoGhost.prefab"; var ghostPrefab = PrefabUtility.SaveAsPrefabAsset(ghost, ghostPath); GameObject.DestroyImmediate(ghost);
        echoRecorder.ghostPrefab = ghostPrefab;

        // AI Kindred
        var ai = GameObject.CreatePrimitive(PrimitiveType.Sphere); ai.name = "AIKindred"; ai.transform.position = new Vector3(-1.5f, 0.5f, -2); ai.transform.localScale = Vector3.one*0.75f; ai.GetComponent<MeshRenderer>().sharedMaterial = coral;
        var aic = ai.AddComponent<AIKindred>(); aic.target = player.transform;
        var aiEmit = ai.AddComponent<PulseEmitter>(); aiEmit.pulsePrefab = pulsePrefab; aiEmit.radius=2.8f;
        GameObject.DestroyImmediate(ai.GetComponent<Collider>());

        // Portal + swirl
        var portal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        portal.name = "Portal";
        portal.transform.position = new Vector3(0, 0.1f, 7.5f);
        portal.transform.localScale = new Vector3(1.6f, 0.05f, 1.6f);
        portal.GetComponent<MeshRenderer>().sharedMaterial = portalMat;
        var goal = portal.AddComponent<PortalGoal>();
        goal.visualPulse = portal.transform;

        // Swirl rings (two quads)
        var swirlA = GameObject.CreatePrimitive(PrimitiveType.Quad); swirlA.name="SwirlA";
        swirlA.transform.SetParent(portal.transform, false);
        swirlA.transform.localPosition = new Vector3(0, 0.11f, 0);
        swirlA.transform.localRotation = Quaternion.Euler(90, 0, 0);
        swirlA.transform.localScale = new Vector3(2.2f, 2.2f, 1f);
        var matA = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        if (matA.HasProperty("_BaseColor")) matA.SetColor("_BaseColor", new Color(0.6f,0.9f,1f,0.35f));
        var spA = Shader.PropertyToID("_Surface"); if (matA.HasProperty(spA)) matA.SetFloat(spA, 1f);
        matA.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); matA.renderQueue = 3000;
        swirlA.GetComponent<MeshRenderer>().sharedMaterial = matA; GameObject.DestroyImmediate(swirlA.GetComponent<Collider>());

        var swirlB = GameObject.CreatePrimitive(PrimitiveType.Quad); swirlB.name="SwirlB";
        swirlB.transform.SetParent(portal.transform, false);
        swirlB.transform.localPosition = new Vector3(0, 0.12f, 0);
        swirlB.transform.localRotation = Quaternion.Euler(90, 0, 0);
        swirlB.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
        var matB = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        if (matB.HasProperty("_BaseColor")) matB.SetColor("_BaseColor", new Color(0.48f,0.81f,1f,0.28f));
        var spB = Shader.PropertyToID("_Surface"); if (matB.HasProperty(spB)) matB.SetFloat(spB, 1f);
        matB.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); matB.renderQueue = 3000;
        swirlB.GetComponent<MeshRenderer>().sharedMaterial = matB; GameObject.DestroyImmediate(swirlB.GetComponent<Collider>());

        var swirl = portal.AddComponent<PortalSwirl>();
        swirl.swirlA = swirlA.transform; swirl.swirlB = swirlB.transform;

        // Ambient particles
        var fxGO = new GameObject("AmbientParticles");
        var ps = fxGO.AddComponent<ParticleSystem>();
        var main = ps.main; main.startSize = 0.06f; main.startLifetime = 6f; main.startSpeed = 0.2f; main.maxParticles = 800; main.loop = true; main.playOnAwake = true;
        var emission = ps.emission; emission.rateOverTime = 60f;
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(25f, 4f, 25f);
        var vel = ps.velocityOverLifetime; vel.enabled = true; vel.y = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
        fxGO.transform.position = new Vector3(0, 1.2f, 0);

        // Plants (with sway)
        var plantParent = new GameObject("Plants").transform;
        for(int i=0;i<16;i++){
            float x = Random.Range(-10f, 10f);
            float z = Random.Range(-8f, 8f);
            float h = Random.Range(0.5f, 1.4f);
            var trunkGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunkGO.transform.SetParent(plantParent, false);
            trunkGO.transform.position = new Vector3(x, h*0.5f, z);
            trunkGO.transform.localScale = new Vector3(0.1f, h*0.5f, 0.1f);
            trunkGO.GetComponent<MeshRenderer>().sharedMaterial = trunk;

            var leafGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leafGO.transform.SetParent(trunkGO.transform, false);
            leafGO.transform.localPosition = new Vector3(0, h*0.95f, 0);
            leafGO.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            leafGO.GetComponent<MeshRenderer>().sharedMaterial = leaf;
            leafGO.AddComponent<PlantSway>();
        }

        // Flowers (BloomMagnet)
        var flowers = new GameObject("Flowers").transform;
        for(int i=0;i<6;i++){
            var f = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            f.name = "Flower_"+i;
            f.transform.SetParent(flowers, false);
            float x = Random.Range(-9f, 9f);
            float z = Random.Range(-6f, 6f);
            f.transform.position = new Vector3(x, 0.25f, z);
            f.transform.localScale = new Vector3(0.15f, 0.25f, 0.15f);
            f.GetComponent<MeshRenderer>().sharedMaterial = lilac;
            var petal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            petal.transform.SetParent(f.transform, false);
            petal.transform.localPosition = new Vector3(0, 0.5f, 0);
            petal.transform.localScale = new Vector3(0.35f,0.18f,0.35f);
            petal.GetComponent<MeshRenderer>().sharedMaterial = mint;
            var bm = f.AddComponent<BloomMagnet>();
            bm.flower = petal.transform;
        }

        // Wind streams
        for(int i=0;i<3;i++){
            var w = new GameObject("WindStream_"+i).AddComponent<WindStream>();
            w.transform.position = new Vector3(Random.Range(-8f,8f), 0.6f, Random.Range(-5f,5f));
            if(i%2==0) w.worldDirection = new Vector3(1,0,0); else w.worldDirection = new Vector3(-1,0,0);
            w.boxSize = new Vector3(Random.Range(4f,7f), 2f, Random.Range(3f,6f));
            w.strength = Random.Range(0.5f, 1.0f);
        }

        // Logs
        int logCount = 12;
        var logs = new MoveableLog[logCount];
        for(int i=0;i<logCount;i++){
            var log = GameObject.CreatePrimitive(PrimitiveType.Cube);
            log.name = "Log_"+i;
            float lx = Random.Range(-9f, 9f);
            float lz = Random.Range(-6f, 6f);
            log.transform.position = new Vector3(lx, 0.25f, lz);
            log.transform.localScale = new Vector3(Random.Range(1.1f,1.8f), 0.5f, Random.Range(0.8f,1.4f));
            log.GetComponent<MeshRenderer>().sharedMaterial = (i%2==0) ? trunk : lilac;
            log.AddComponent<EmissionFlash>();
            var mv = log.AddComponent<MoveableLog>();
            logs[i] = mv;
        }

        // Sync controller
        var sync = new GameObject("SyncNudgeController").AddComponent<SyncNudgeController>();
        sync.player = pc; sync.ai = aic; sync.logs = logs; sync.portal = goal; sync.syncWindow = 0.3f; sync.comboDecayTime = 2.0f; sync.comboBonusPerStack = 0.25f;

        // Round Manager
        var rm = new GameObject("RoundManager").AddComponent<RoundManager>();
        rm.portal = goal; rm.hud = hud; rm.logsPerRound = 5; rm.timeLimitSec = 60f; rm.sync = sync;

        // Save scene
        var scenePath = "Assets/Scenes/Main.unity";
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Kindred", "v9.2 scene created: portal swirl, plant sway, end-round results (captures + max combo).", "Nice!");
    }

    static Material CreateMat(string path, Shader shader, Color c)
    {
        var mat = new Material(shader);
        if (shader != null && shader.name.Contains("Universal Render Pipeline/Lit"))
        {
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
            else mat.color = c;
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", Color.black);
            mat.EnableKeyword("_EMISSION");
        }
        else
        {
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", c);
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", Color.black);
            mat.EnableKeyword("_EMISSION");
        }
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static GameObject CreateTMP(Transform parent, string name, string content, Vector2 anchored)
    {
        var go = new GameObject(name, typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = content; t.alignment = TextAlignmentOptions.Center; t.enableWordWrapping = false;
        t.color = new Color(0.15f,0.2f,0.25f,1f);
        var r = go.GetComponent<RectTransform>();
        r.sizeDelta = new Vector2(980, 34);
        r.anchoredPosition = anchored;
        return go;
    }
}
