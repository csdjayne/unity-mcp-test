using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class SkywaySprintBuilder
{
    private const string ScenePath = "Assets/Scenes/SkywaySprint.unity";

    [MenuItem("Tools/Skyway Sprint/Build Course")]
    public static void BuildCourse()
    {
        EnsureFolder("Assets/Materials");
        AssetDatabase.Refresh();

        Material teal = CreateMaterial("PlayerTeal", new Color(0.08f, 0.78f, 0.82f), 0.1f, 0.25f);
        Material platformBlue = CreateMaterial("PlatformBlue", new Color(0.08f, 0.24f, 0.46f), 0.15f, 0.2f);
        Material platformPurple = CreateMaterial("PlatformPurple", new Color(0.3f, 0.12f, 0.52f), 0.1f, 0.3f);
        Material gemCyan = CreateMaterial("GemCyan", new Color(0.1f, 0.9f, 1f), 0.15f, 0.5f);
        Material gold = CreateMaterial("FinishGold", new Color(1f, 0.58f, 0.05f), 0.5f, 0.35f);
        Material dark = CreateMaterial("DarkTrim", new Color(0.025f, 0.04f, 0.09f), 0.25f, 0.15f);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "SkywaySprint";
        RenderSettings.ambientLight = new Color(0.25f, 0.31f, 0.45f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.055f, 0.09f, 0.18f);
        RenderSettings.fogDensity = 0.012f;

        CreateLighting();
        CreateCourse(platformBlue, platformPurple, gold, dark);
        GameObject player = CreatePlayer(teal);
        CreateCamera(player.transform);
        CreateHud();

        PlayerSettings.productName = "Skyway Sprint";
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        string sceneGuidString = AssetDatabase.AssetPathToGUID(ScenePath);
        GUID sceneGuid = new GUID(sceneGuidString);
        EditorBuildSettingsScene buildScene = new EditorBuildSettingsScene(ScenePath, true);
        buildScene.guid = sceneGuid;
        EditorBuildSettings.scenes = new[] { buildScene };
        AssetDatabase.SaveAssets();
        Debug.Log("Skyway Sprint course built at " + ScenePath);
    }

    private static void CreateLighting()
    {
        GameObject sunObject = new GameObject("Sun");
        Light sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        sun.color = new Color(1f, 0.88f, 0.72f);
        sun.shadows = LightShadows.Soft;
        sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        GameObject fillObject = new GameObject("Blue Fill");
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.35f;
        fill.color = new Color(0.35f, 0.5f, 1f);
        fillObject.transform.rotation = Quaternion.Euler(25f, 145f, 0f);
    }

    private static void CreateCourse(Material blue, Material purple, Material gold, Material dark)
    {
        CreatePlatform("Start Deck", new Vector3(0f, 0f, 0f), new Vector3(10f, 1f, 8f), blue);
        CreatePlatform("Azure Step", new Vector3(0f, 0.8f, 7f), new Vector3(6f, 0.8f, 5f), purple);
        CreatePlatform("Violet Step", new Vector3(4f, 1.8f, 12f), new Vector3(5f, 0.8f, 5f), blue);
        CreatePlatform("Cloud Step", new Vector3(-2f, 2.8f, 18f), new Vector3(5f, 0.8f, 5f), purple);
        CreatePlatform("Finish Deck", new Vector3(3f, 3.8f, 24f), new Vector3(7f, 0.8f, 7f), blue);

        CreateGem("Gem One", new Vector3(0f, 2.0f, 7f), dark);
        CreateGem("Gem Two", new Vector3(4f, 3.0f, 12f), dark);
        CreateGem("Gem Three", new Vector3(-2f, 4.0f, 18f), dark);

        GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        goal.name = "Gold Finish Pad";
        goal.transform.SetPositionAndRotation(new Vector3(3f, 4.32f, 25.8f), Quaternion.identity);
        goal.transform.localScale = new Vector3(4.8f, 0.12f, 2.8f);
        goal.GetComponent<Renderer>().sharedMaterial = gold;
        goal.GetComponent<BoxCollider>().isTrigger = true;
        goal.AddComponent<GoalTrigger>();

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Finish Flag Pole";
        pole.transform.SetPositionAndRotation(new Vector3(5.6f, 5.8f, 25.6f), Quaternion.identity);
        pole.transform.localScale = new Vector3(0.12f, 1.7f, 0.12f);
        pole.GetComponent<Renderer>().sharedMaterial = dark;
        Object.DestroyImmediate(pole.GetComponent<Collider>());

        GameObject banner = GameObject.CreatePrimitive(PrimitiveType.Cube);
        banner.name = "Finish Flag";
        banner.transform.SetPositionAndRotation(new Vector3(5.15f, 6.85f, 25.6f), Quaternion.identity);
        banner.transform.localScale = new Vector3(0.9f, 0.45f, 0.08f);
        banner.GetComponent<Renderer>().sharedMaterial = gold;
        Object.DestroyImmediate(banner.GetComponent<Collider>());

        CreateStripe(new Vector3(-4.65f, 0.56f, 0f), new Vector3(0.12f, 0.12f, 7.5f), gold);
        CreateStripe(new Vector3(4.65f, 0.56f, 0f), new Vector3(0.12f, 0.12f, 7.5f), gold);
    }

    private static GameObject CreatePlatform(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = name;
        platform.transform.SetPositionAndRotation(position, Quaternion.identity);
        platform.transform.localScale = scale;
        platform.GetComponent<Renderer>().sharedMaterial = material;
        return platform;
    }

    private static void CreateStripe(Vector3 position, Vector3 scale, Material material)
    {
        GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stripe.name = "Deck Trim";
        stripe.transform.SetPositionAndRotation(position, Quaternion.identity);
        stripe.transform.localScale = scale;
        stripe.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(stripe.GetComponent<Collider>());
    }

    private static void CreateGem(string name, Vector3 position, Material trim)
    {
        GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        gem.name = name;
        gem.transform.SetPositionAndRotation(position, Quaternion.identity);
        gem.transform.localScale = Vector3.one * 0.7f;
        Material material = CreateMaterial(name + " Material", new Color(0.1f, 0.9f, 1f), 0.2f, 0.7f);
        gem.GetComponent<Renderer>().sharedMaterial = material;
        gem.GetComponent<Collider>().isTrigger = true;
        gem.AddComponent<RotatingGem>();
    }

    private static GameObject CreatePlayer(Material material)
    {
        GameObject player = new GameObject("Player");
        player.transform.SetPositionAndRotation(new Vector3(0f, 1.6f, -1.5f), Quaternion.identity);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.45f;
        controller.center = Vector3.zero;
        player.AddComponent<PlatformerPlayer>();

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Player Body";
        body.transform.SetParent(player.transform, false);
        body.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(body.GetComponent<Collider>());

        GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visor.name = "Player Visor";
        visor.transform.SetParent(player.transform, false);
        visor.transform.localPosition = new Vector3(0f, 0.25f, 0.4f);
        visor.transform.localScale = new Vector3(0.45f, 0.18f, 0.08f);
        visor.GetComponent<Renderer>().sharedMaterial = CreateMaterial("PlayerVisor", new Color(0.02f, 0.06f, 0.12f), 0.65f, 0.75f);
        Object.DestroyImmediate(visor.GetComponent<Collider>());

        return player;
    }

    private static void CreateCamera(Transform target)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 58f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 150f;
        FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
        SerializedObject serialized = new SerializedObject(follow);
        serialized.FindProperty("target").objectReferenceValue = target;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        cameraObject.transform.position = target.position + new Vector3(8f, 7f, -10f);
        cameraObject.transform.LookAt(target.position + Vector3.up * 1.2f);
    }

    private static void CreateHud()
    {
        GameObject managerObject = new GameObject("Game Manager");
        PlatformerGameManager manager = managerObject.AddComponent<PlatformerGameManager>();

        GameObject canvasObject = new GameObject("HUD Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        Text gemText = CreateText(canvasObject.transform, "Gem Counter", "GEMS  0/3", 32, TextAnchor.UpperLeft);
        RectTransform gemRect = gemText.rectTransform;
        gemRect.anchorMin = new Vector2(0f, 1f);
        gemRect.anchorMax = new Vector2(0f, 1f);
        gemRect.pivot = new Vector2(0f, 1f);
        gemRect.anchoredPosition = new Vector2(32f, -28f);
        gemRect.sizeDelta = new Vector2(320f, 70f);

        Text messageText = CreateText(canvasObject.transform, "Message", "Reach the gold pad", 28, TextAnchor.UpperCenter);
        RectTransform messageRect = messageText.rectTransform;
        messageRect.anchorMin = new Vector2(0.5f, 1f);
        messageRect.anchorMax = new Vector2(0.5f, 1f);
        messageRect.pivot = new Vector2(0.5f, 1f);
        messageRect.anchoredPosition = new Vector2(0f, -28f);
        messageRect.sizeDelta = new Vector2(900f, 70f);

        Text controlsText = CreateText(canvasObject.transform, "Controls", "WASD / arrows  MOVE     SPACE  JUMP     R  RESPAWN", 18, TextAnchor.LowerLeft);
        RectTransform controlsRect = controlsText.rectTransform;
        controlsRect.anchorMin = new Vector2(0f, 0f);
        controlsRect.anchorMax = new Vector2(0f, 0f);
        controlsRect.pivot = new Vector2(0f, 0f);
        controlsRect.anchoredPosition = new Vector2(32f, 24f);
        controlsRect.sizeDelta = new Vector2(800f, 44f);
        controlsText.color = new Color(0.75f, 0.85f, 1f);

        SerializedObject serialized = new SerializedObject(manager);
        serialized.FindProperty("gemText").objectReferenceValue = gemText;
        serialized.FindProperty("messageText").objectReferenceValue = messageText;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        Text text = textObject.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static Material CreateMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            existing.color = color;
            return existing;
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material material = new Material(shader) { name = name };
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folder = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
