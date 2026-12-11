using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Unity: Tools > Build Horror Prototype
public static class BuildHorrorPrototype
{
    [MenuItem("Tools/Build Horror Prototype")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        RenderSettings.ambientLight = new Color(0.12f, 0.10f, 0.08f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.035f, 0.028f, 0.022f);
        RenderSettings.fogDensity = 0.025f;

        Make("Wood Floor", PrimitiveType.Cube, new Vector3(0,-0.15f,0), new Vector3(12,0.3f,12), new Color(0.24f,0.12f,0.055f));
        Make("Back Wall", PrimitiveType.Cube, new Vector3(0,2,6), new Vector3(12,4,0.25f), new Color(0.19f,0.17f,0.15f));
        Make("Left Wall", PrimitiveType.Cube, new Vector3(-6,2,0), new Vector3(0.25f,4,12), new Color(0.16f,0.14f,0.12f));
        Make("Right Wall", PrimitiveType.Cube, new Vector3(6,2,0), new Vector3(0.25f,4,12), new Color(0.16f,0.14f,0.12f));
        Make("Front Wall Left", PrimitiveType.Cube, new Vector3(-4,2,-6), new Vector3(4,4,0.25f), new Color(0.16f,0.14f,0.12f));
        Make("Front Wall Right", PrimitiveType.Cube, new Vector3(4,2,-6), new Vector3(4,4,0.25f), new Color(0.16f,0.14f,0.12f));

        var lamp = new GameObject("Dim Yellow Light");
        lamp.transform.position = new Vector3(0,3.4f,0);
        var light = lamp.AddComponent<Light>();
        light.type = LightType.Point; light.color = new Color(1f,0.72f,0.38f);
        light.intensity = 2.1f; light.range = 10f;

        var player = new GameObject("Player");
        player.transform.position = new Vector3(0,0.1f,-3.8f);
        player.AddComponent<CharacterController>();
        var cam = new GameObject("Player Camera");
        cam.transform.SetParent(player.transform); cam.transform.localPosition = new Vector3(0,0.65f,0);
        cam.AddComponent<Camera>(); cam.AddComponent<AudioListener>();
        player.AddComponent<MobilePlayerController>();

        var granny = new GameObject("Granny");
        granny.transform.position = new Vector3(0,0,3.2f);
        var body = Make("Granny Body", PrimitiveType.Capsule, granny.transform.position + Vector3.up*1.05f, new Vector3(0.85f,1.05f,0.55f), new Color(0.34f,0.33f,0.31f));
        body.transform.SetParent(granny.transform);
        var head = Make("Granny Head", PrimitiveType.Sphere, granny.transform.position + Vector3.up*2.25f, new Vector3(0.58f,0.62f,0.55f), new Color(0.68f,0.57f,0.49f));
        head.transform.SetParent(granny.transform);
        var stick = Make("Walking Stick", PrimitiveType.Cylinder, granny.transform.position + new Vector3(0.62f,0.85f,0.05f), new Vector3(0.07f,0.9f,0.07f), new Color(0.18f,0.09f,0.04f));
        stick.transform.SetParent(granny.transform);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/HorrorHouse.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("Horror house scene created. Configure NavMesh for chase AI.");
    }

    static GameObject Make(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        var mat = new Material(Shader.Find("Standard"));
        mat.color = color; go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }
}