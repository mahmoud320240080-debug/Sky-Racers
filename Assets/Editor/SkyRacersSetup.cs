using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SkyRacersSetup
{
    [MenuItem("SkyRacers/Setup Mahmoud Scene")]
    public static void Setup()
    {
        // 1) Tags agreed with the team
        AddTag("Checkpoint");
        AddTag("AI");
        AddTag("Obstacle");

        // 2) Folders
        EnsureFolder("Assets/Stats");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Materials");

        // 3) Three plane stats assets
        PlaneStats fast = MakeStats("Assets/Stats/FastPlane.asset", "Fast", 40f, 8f, 50f);
        PlaneStats balanced = MakeStats("Assets/BasicPlane.asset", "Balanced", 30f, 10f, 60f);
        PlaneStats agile = MakeStats("Assets/Stats/AgilePlane.asset", "Agile", 25f, 14f, 80f);

        // 4) Player plane
        GameObject plane = GameObject.Find("PlayerPlane");
        if (plane == null)
        {
            plane = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plane.name = "PlayerPlane";
            plane.transform.position = Vector3.zero;
        }
        plane.tag = "Player";

        PlaneController pc = plane.GetComponent<PlaneController>();
        if (pc == null) pc = plane.AddComponent<PlaneController>();
        pc.stats = balanced;

        // Kinematic Rigidbody so trigger events (obstacles, checkpoints) work
        Rigidbody rb = plane.GetComponent<Rigidbody>();
        if (rb == null) rb = plane.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        // 5) Nitro flame
        ParticleSystem ps = plane.GetComponentInChildren<ParticleSystem>();
        if (ps == null)
        {
            GameObject flame = new GameObject("NitroFlame");
            flame.transform.SetParent(plane.transform, false);
            ps = flame.AddComponent<ParticleSystem>();
        }
        ps.transform.localPosition = new Vector3(0f, 0f, -0.7f);
        ps.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.startLifetime = 0.4f;
        main.startSpeed = 8f;
        main.startSize = 0.3f;
        main.startColor = new Color(1f, 0.5f, 0.1f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = 60f;
        em.enabled = false;

        var rend = ps.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = GetMaterial("Assets/Materials/NitroFlame.mat",
            "Universal Render Pipeline/Particles/Unlit", new Color(1f, 0.5f, 0.1f, 1f));

        pc.nitroEffect = ps;

        // 6) Camera follow + intro
        Camera cam = Camera.main;
        if (cam != null)
        {
            CameraFollow cf = cam.GetComponent<CameraFollow>();
            if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
            cf.target = plane.transform;
            EditorUtility.SetDirty(cf);
        }
        else
        {
            Debug.LogWarning("No camera tagged MainCamera found.");
        }

        // 7) Sample obstacles ahead of the plane
        GameObject parent = GameObject.Find("Obstacles");
        if (parent == null) parent = new GameObject("Obstacles");
        if (parent.transform.childCount == 0)
        {
            Material red = GetMaterial("Assets/Materials/Obstacle.mat",
                "Universal Render Pipeline/Lit", new Color(0.8f, 0.1f, 0.1f, 1f));
            Vector3[] positions =
            {
                new Vector3(0f, 0f, 80f),
                new Vector3(-6f, 2f, 140f),
                new Vector3(5f, -2f, 200f),
                new Vector3(0f, 4f, 260f),
                new Vector3(-4f, 0f, 320f),
                new Vector3(6f, 3f, 380f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
                o.name = "Obstacle_" + (i + 1);
                o.transform.SetParent(parent.transform);
                o.transform.position = positions[i];
                o.transform.localScale = new Vector3(4f, 4f, 1f);
                o.tag = "Obstacle";
                o.GetComponent<Collider>().isTrigger = true;
                o.GetComponent<Renderer>().sharedMaterial = red;
            }
        }

        // 8) Prefabs: one per plane type (different stats)
        pc.stats = fast;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Prefabs/Plane_Fast.prefab");
        pc.stats = agile;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Prefabs/Plane_Agile.prefab");
        pc.stats = balanced;
        PrefabUtility.SaveAsPrefabAsset(plane, "Assets/Prefabs/Plane_Balanced.prefab");

        EditorUtility.SetDirty(plane);
        EditorSceneManager.MarkSceneDirty(plane.scene);
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = plane;

        EditorUtility.DisplayDialog("Sky Racers", "Mahmoud's scene is ready. Press Play.", "OK");
    }

    static PlaneStats MakeStats(string path, string planeName, float speed, float accel, float handling)
    {
        PlaneStats s = AssetDatabase.LoadAssetAtPath<PlaneStats>(path);
        if (s == null)
        {
            s = ScriptableObject.CreateInstance<PlaneStats>();
            s.planeName = planeName;
            s.speed = speed;
            s.acceleration = accel;
            s.handling = handling;
            AssetDatabase.CreateAsset(s, path);
        }
        return s;
    }

    static Material GetMaterial(string path, string shaderName, Color color)
    {
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            Shader sh = Shader.Find(shaderName);
            if (sh == null) sh = Shader.Find("Sprites/Default");
            m = new Material(sh);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            m.color = color;
            AssetDatabase.CreateAsset(m, path);
        }
        return m;
    }

    static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(path));
    }

    static void AddTag(string tag)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;
        var tagManager = new SerializedObject(assets[0]);
        var tags = tagManager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }
}
