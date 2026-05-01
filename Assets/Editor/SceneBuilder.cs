using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SceneBuilder
{
    const string SCENES_FOLDER = "Assets/Scenes";
    const string MENU_PATH = SCENES_FOLDER + "/MainMenu.unity";
    const string GAME_PATH = SCENES_FOLDER + "/Game.unity";

    [MenuItem("Tools/Actividad 4.1/Build Scenes")]
    public static void BuildAll()
    {
        EnsureFolder(SCENES_FOLDER);
        EnsureHazardTag();

        BuildMenuScene();
        BuildGameScene();
        AddScenesToBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Actividad 4.1",
            "Escenas creadas:\n- Assets/Scenes/MainMenu.unity\n- Assets/Scenes/Game.unity\n\nAbre MainMenu y presiona Play.",
            "OK");
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", "Scenes");
    }

    static void EnsureHazardTag()
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");
        bool exists = false;
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == "Hazard") { exists = true; break; }
        if (!exists)
        {
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = "Hazard";
            tagManager.ApplyModifiedProperties();
        }
    }

    static void BuildMenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0, 1, -10);
        camGO.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
        camGO.GetComponent<Camera>().backgroundColor = new Color(0.10f, 0.12f, 0.18f);

        var es = new GameObject("EventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        var canvasGO = new GameObject("Canvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var menuGO = new GameObject("MenuController", typeof(MenuController));
        var menu = menuGO.GetComponent<MenuController>();
        menu.gameSceneName = "Game";

        CreateText(canvasGO.transform, "Title", "Actividad 4.1\nUna propuesta en 3D",
            new Vector2(0, 350), new Vector2(900, 300), 60, TextAnchor.MiddleCenter);

        var play = CreateButton(canvasGO.transform, "PlayButton", "JUGAR",
            new Vector2(0, 0), new Vector2(420, 120));
        UnityEditor.Events.UnityEventTools.AddPersistentListener(play.onClick, menu.OnPlay);

        var quit = CreateButton(canvasGO.transform, "QuitButton", "SALIR",
            new Vector2(0, -180), new Vector2(420, 120));
        UnityEditor.Events.UnityEventTools.AddPersistentListener(quit.onClick, menu.OnQuit);

        EditorSceneManager.SaveScene(scene, MENU_PATH);
    }

    static void BuildGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Luz direccional
        var lightGO = new GameObject("Directional Light", typeof(Light));
        var light = lightGO.GetComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Suelo
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(40, 1, 20);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.35f, 0.6f, 0.35f));

        // Plataformas
        CreatePlatform(new Vector3(5, 1, 0), new Vector3(3, 0.5f, 3), new Color(0.6f, 0.5f, 0.3f));
        CreatePlatform(new Vector3(10, 2, 0), new Vector3(3, 0.5f, 3), new Color(0.6f, 0.5f, 0.3f));
        CreatePlatform(new Vector3(15, 3, 2), new Vector3(3, 0.5f, 3), new Color(0.6f, 0.5f, 0.3f));

        // Paredes
        CreateWall(new Vector3(-15, 1.5f, 0), new Vector3(1, 4, 18));
        CreateWall(new Vector3(15, 1.5f, 9), new Vector3(30, 4, 1));
        CreateWall(new Vector3(15, 1.5f, -9), new Vector3(30, 4, 1));

        // Hazard (rojo)
        var hazard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hazard.name = "Hazard";
        hazard.tag = "Hazard";
        hazard.transform.position = new Vector3(8, 0.25f, -3);
        hazard.transform.localScale = new Vector3(2, 0.5f, 2);
        hazard.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.8f, 0.15f, 0.15f));

        // Player
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1.5f, 0);
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.2f, 0.5f, 0.95f));
        var rb = player.AddComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        var move = player.AddComponent<PlayerMovement>();
        move.moveSpeed = 6f;
        move.jumpForce = 7f;
        var respawn = player.AddComponent<PlayerRespawn>();
        respawn.spawnPoint = new Vector3(0, 1.5f, 0);

        // Cámara
        var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0, 4, -10);
        camGO.transform.rotation = Quaternion.Euler(15, 0, 0);
        var follow = camGO.GetComponent<CameraFollow>();
        follow.target = player.transform;
        follow.offsetXY = new Vector2(0, 3);
        follow.smoothTime = 0.15f;

        // UI in-game con botón "Volver al menú"
        var es = new GameObject("EventSystem",
            typeof(UnityEngine.EventSystems.EventSystem),
            typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        var canvasGO = new GameObject("Canvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var menuGO = new GameObject("MenuController", typeof(MenuController));
        var menu = menuGO.GetComponent<MenuController>();

        var back = CreateButton(canvasGO.transform, "BackButton", "MENÚ",
            new Vector2(0, 0), new Vector2(260, 110));
        var rect = back.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(back.onClick, menu.OnBackToMenu);

        EditorSceneManager.SaveScene(scene, GAME_PATH);
    }

    static GameObject CreatePlatform(Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Platform";
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);
        return go;
    }

    static GameObject CreateWall(Vector3 pos, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Wall";
        go.transform.position = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.5f, 0.5f, 0.55f));
        return go;
    }

    static Material MakeMaterial(Color c)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
        else mat.color = c;
        return mat;
    }

    static Text CreateText(Transform parent, string name, string text,
        Vector2 anchoredPos, Vector2 size, int fontSize, TextAnchor align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;
        var t = go.GetComponent<Text>();
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = Color.white;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return t;
    }

    static Button CreateButton(Transform parent, string name, string label,
        Vector2 anchoredPos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;
        go.GetComponent<Image>().color = new Color(0.2f, 0.5f, 0.95f);

        var labelGO = new GameObject("Text", typeof(RectTransform), typeof(Text));
        labelGO.transform.SetParent(go.transform, false);
        var lrt = labelGO.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;
        var lt = labelGO.GetComponent<Text>();
        lt.text = label;
        lt.alignment = TextAnchor.MiddleCenter;
        lt.fontSize = 44;
        lt.color = Color.white;
        lt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return go.GetComponent<Button>();
    }

    static void AddScenesToBuildSettings()
    {
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MENU_PATH, true),
            new EditorBuildSettingsScene(GAME_PATH, true),
        };
        EditorBuildSettings.scenes = list.ToArray();
    }
}
