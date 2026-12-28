using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class BuildPracticeScene
{
    [MenuItem("EdBytes/Create Practice Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject Make(string name, Vector2 p, Vector2 size, Color colour, bool trigger = false, int order = 10)
        {
            var o = new GameObject(name);
            o.transform.position = p;
            o.transform.localScale = size;

            var renderer = o.AddComponent<SpriteRenderer>();
            var tex = new Texture2D(4, 4);
            var pixels = new Color[16];
            for (int i = 0; i < 16; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();

            renderer.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            renderer.color = colour;
            renderer.sortingOrder = order;

            var unlit = Shader.Find("Sprites/Default");
            if (unlit != null) renderer.material = new Material(unlit);

            o.AddComponent<BoxCollider2D>().isTrigger = trigger;
            return o;
        }

        // Ground (Brown dirt + Green grass top)
        Make("Ground", new Vector2(3, -1.2f), new Vector2(22, 1.2f), new Color(0.55f, 0.27f, 0.07f), false, 5);
        Make("GrassTop", new Vector2(3, -0.55f), new Vector2(22, 0.2f), new Color(0.18f, 0.75f, 0.18f), false, 6);

        // Floating Mario-style platforms
        Make("BrickBlock1", new Vector2(0, 1.0f), new Vector2(2.2f, 0.45f), new Color(0.76f, 0.35f, 0.12f), false, 8);
        Make("BrickBlock2", new Vector2(3.5f, 1.6f), new Vector2(2.2f, 0.45f), new Color(0.76f, 0.35f, 0.12f), false, 8);

        // Decorative clouds (background, no collider needed)
        var c1 = Make("Cloud1", new Vector2(-1, 3.6f), new Vector2(2.0f, 0.7f), Color.white, true, 1);
        Object.DestroyImmediate(c1.GetComponent<BoxCollider2D>());
        var c2 = Make("Cloud2", new Vector2(5, 4.0f), new Vector2(2.4f, 0.8f), Color.white, true, 1);
        Object.DestroyImmediate(c2.GetComponent<BoxCollider2D>());

        // Player (Mario Red)
        var player = Make("Player", new Vector2(-3.5f, 0.8f), new Vector2(0.7f, 1.0f), new Color(0.9f, 0.15f, 0.15f), false, 12);
        player.AddComponent<Rigidbody2D>().freezeRotation = true;
        player.AddComponent<PracticePlayer>();

        // 3 Trigger Coins (Floating gold coins above blocks)
        Make("Coin0", new Vector2(0, 1.8f), new Vector2(0.4f, 0.4f), new Color(1.0f, 0.84f, 0.0f), true, 11).AddComponent<PracticeCoin>();
        Make("Coin1", new Vector2(3.5f, 2.4f), new Vector2(0.4f, 0.4f), new Color(1.0f, 0.84f, 0.0f), true, 11).AddComponent<PracticeCoin>();
        Make("Coin2", new Vector2(6.0f, 0.8f), new Vector2(0.4f, 0.4f), new Color(1.0f, 0.84f, 0.0f), true, 11).AddComponent<PracticeCoin>();

        // Hazard (Dark Red / Spike-like block on ground)
        Make("Hazard", new Vector2(4.0f, -0.25f), new Vector2(0.8f, 0.4f), new Color(0.6f, 0.0f, 0.0f), true, 11).AddComponent<PracticeHazard>();

        // Goal (Green Flagpole + Flag)
        Make("Goal", new Vector2(8.0f, 0.6f), new Vector2(0.25f, 2.2f), new Color(0.1f, 0.8f, 0.2f), true, 11).AddComponent<PracticeGoal>();
        var flag = Make("GoalFlag", new Vector2(8.45f, 1.3f), new Vector2(0.8f, 0.5f), Color.white, true, 10);
        Object.DestroyImmediate(flag.GetComponent<BoxCollider2D>());

        // Camera (Mario Sky Blue Background)
        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.gameObject.AddComponent<PracticeScore>();
        camera.orthographic = true;
        camera.orthographicSize = 5;
        camera.backgroundColor = new Color(0.36f, 0.58f, 0.99f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.transform.position = new Vector3(2.5f, 1.2f, -10);

        EditorSceneManager.SaveScene(scene, "Assets/Practice.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Practice.unity", true) };
    }
}