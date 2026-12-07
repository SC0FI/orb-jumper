using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;

public static class Level5VerticalAscentSetup
{
    private const string RootName = "Level5_VerticalAscent";
    private const string MiniUfoPrefabPath = "Assets/Prefabs/miniufo.prefab";
    private const string PickupPrefabPath = "Assets/Prefabs/pickup.prefab";
    private static readonly Vector3 ArenaOrigin = new Vector3(100f, 0f, 0f);

    [MenuItem("Tools/Build Level 5 Vertical Ascent")]
    public static void BuildLevel5VerticalAscent()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.name != "Level5")
        {
            bool proceed = EditorUtility.DisplayDialog(
                "Not on Level5",
                $"Active scene is '{activeScene.name}'. Open Level5.unity first, or continue anyway?",
                "Continue Anyway",
                "Cancel");
            if (!proceed)
            {
                return;
            }
        }

        GameObject existingRoot = GameObject.Find(RootName);
        if (existingRoot != null)
        {
            Object.DestroyImmediate(existingRoot);
        }

        // Disable old pickups from the duplicated Level4 layout
        foreach (GameObject oldPickup in GameObject.FindGameObjectsWithTag("Pickup"))
        {
            oldPickup.SetActive(false);
        }

        GameObject root = new GameObject(RootName);
        root.transform.position = ArenaOrigin;

        GameObject ufoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MiniUfoPrefabPath);

        // Spiral Vertical Ascent platforms using miniufo.prefab
        // Spread outward so nothing blocks the camera at start, and keep firebreather off start/tier1/summit.
        CreateUfoPlatform("Base_Start", root.transform, ufoPrefab, new Vector3(0f, 0f, 0f), new Vector3(16f, 0.25f, 16f), disableFirebreather: true);
        CreateUfoPlatform("Tier1_North_Jump", root.transform, ufoPrefab, new Vector3(0f, 1.5f, 13.5f), new Vector3(7.5f, 0.225f, 7.5f), disableFirebreather: true);
        GameObject tier2 = CreateUfoPlatform("Tier2_East_DoubleJump", root.transform, ufoPrefab, new Vector3(8.5f, 2.7f, 10.0f), new Vector3(7.5f, 0.225f, 7.5f), disableFirebreather: false);
        GameObject tier3 = CreateUfoPlatform("Tier3_SouthEast_Dash", root.transform, ufoPrefab, new Vector3(7.5f, 4.0f, -2.5f), new Vector3(7.5f, 0.225f, 7.5f), disableFirebreather: false);
        CreateUfoPlatform("Tier4_West_Combo", root.transform, ufoPrefab, new Vector3(-5.5f, 5.5f, -3.5f), new Vector3(7.5f, 0.225f, 7.5f), disableFirebreather: false);
        CreateUfoPlatform("Summit_Mothership", root.transform, ufoPrefab, new Vector3(-6.0f, 7.2f, 6.5f), new Vector3(10f, 0.25f, 10f), disableFirebreather: true);

        // Add MovingPlatform + Checkpoint components to Tier2 and Tier3 (oscillating outward away from spawn)
        ConfigureMovingPlatform(tier2, new Vector3(2.5f, 0f, 0f), 1.2f, 0f);
        tier2.AddComponent<Checkpoint>();

        ConfigureMovingPlatform(tier3, new Vector3(2.5f, 0.8f, 0f), 1.4f, 1.5f);
        tier3.AddComponent<Checkpoint>();

        // Add a BouncePad on Tier4 to help launch toward the Summit
        CreateBouncePad("Tier4_BouncePad", root.transform, new Vector3(-5.5f, 5.75f, -1.0f), new Vector3(2.2f, 0.2f, 2.2f), 14f);

        // Configure GameLogic for Location Goal and move the Finish Flag to the Summit
        GameLogic gameLogic = Object.FindFirstObjectByType<GameLogic>();
        if (gameLogic != null)
        {
            SerializedObject so = new SerializedObject(gameLogic);
            SerializedProperty goalProp = so.FindProperty("goal");
            SerializedProperty goalLocProp = so.FindProperty("goalLocation");
            if (goalProp != null)
            {
                goalProp.enumValueIndex = (int)GameLogic.GoalType.Location;
            }
            if (goalLocProp != null && goalLocProp.objectReferenceValue is GameObject goalObj)
            {
                goalObj.SetActive(true);
                goalObj.transform.position = ArenaOrigin + new Vector3(-6.0f, 8.0f, 6.5f);
            }
            so.ApplyModifiedProperties();
        }

        // Place 5 bonus coins along the climb (1 per tier + summit)
        GameObject pickupPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PickupPrefabPath);
        if (pickupPrefab != null)
        {
            Vector3[] coinOffsets =
            {
                new Vector3(0f, 2.8f, 13.5f),
                new Vector3(8.5f, 4.0f, 10.0f),
                new Vector3(7.5f, 5.3f, -2.5f),
                new Vector3(-5.5f, 6.8f, -3.5f),
                new Vector3(-6.0f, 8.5f, 4.5f)
            };

            for (int i = 0; i < coinOffsets.Length; i++)
            {
                GameObject coin = (GameObject)PrefabUtility.InstantiatePrefab(pickupPrefab, root.transform);
                coin.name = $"Coin_{i + 1}";
                coin.transform.position = ArenaOrigin + coinOffsets[i];
            }
        }

        // Move Player onto the center of Base_Start and attach FallRespawn
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            Vector3 startPos = ArenaOrigin + new Vector3(0f, 1.5f, 0f);
            player.transform.position = startPos;

            FallRespawn respawn = player.GetComponent<FallRespawn>();
            if (respawn == null)
            {
                respawn = player.gameObject.AddComponent<FallRespawn>();
            }
            respawn.SetCheckpoint(startPos);
        }

        // Move all CameraControllers behind the Player with a clear sightline
        foreach (CameraController cam in Object.FindObjectsByType<CameraController>(FindObjectsSortMode.None))
        {
            cam.transform.position = ArenaOrigin + new Vector3(0f, 6.5f, -8.5f);
            if (player != null)
            {
                cam.transform.LookAt(player.transform.position);
            }
        }

        // Rebuild NavMesh and snap Enemy onto the far north edge of Base_Start
        NavMeshSurface surface = Object.FindFirstObjectByType<NavMeshSurface>();
        if (surface != null)
        {
            surface.collectObjects = CollectObjects.All;
            surface.BuildNavMesh();
        }

        EnemyMovement enemy = Object.FindFirstObjectByType<EnemyMovement>();
        if (enemy != null)
        {
            Vector3 enemyPos = ArenaOrigin + new Vector3(0f, 1.0f, 6.5f);
            enemy.transform.position = enemyPos;
            if (enemy.TryGetComponent(out NavMeshAgent agent))
            {
                agent.Warp(enemyPos);
            }
        }

        // Locally unlock Double Jump & Dash for testing Level 5
        if (PlayerPrefs.GetInt("level") < 4)
        {
            PlayerPrefs.SetInt("level", 4);
            PlayerPrefs.Save();
        }

        EditorSceneManager.MarkSceneDirty(activeScene);
        Debug.Log("Level 5 Vertical Ascent built! Press Ctrl+S to save, then hit Play to test.");
    }

    [MenuItem("Tools/Unlock All Abilities (Test)")]
    public static void UnlockAllAbilities()
    {
        PlayerPrefs.SetInt("level", 4);
        PlayerPrefs.Save();
        Debug.Log("Set PlayerPrefs 'level' = 4 (Double Jump + Dash unlocked).");
    }

    private static void ConfigureMovingPlatform(GameObject target, Vector3 offset, float speed, float phase)
    {
        MovingPlatform mover = target.AddComponent<MovingPlatform>();
        SerializedObject so = new SerializedObject(mover);
        so.FindProperty("moveOffset").vector3Value = offset;
        so.FindProperty("speed").floatValue = speed;
        so.FindProperty("startPhaseOffset").floatValue = phase;
        so.ApplyModifiedProperties();
    }

    private static void CreateBouncePad(string name, Transform parent, Vector3 localPos, Vector3 scale, float bounceVelocity)
    {
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.name = name;
        pad.transform.SetParent(parent, false);
        pad.transform.localPosition = localPos;
        pad.transform.localScale = scale;

        BouncePad bounce = pad.AddComponent<BouncePad>();
        SerializedObject so = new SerializedObject(bounce);
        so.FindProperty("bounceVelocity").floatValue = bounceVelocity;
        so.ApplyModifiedProperties();

        if (pad.TryGetComponent(out Renderer rend))
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(0.2f, 0.85f, 1f);
            rend.sharedMaterial = mat;
        }
    }

    private static GameObject CreateUfoPlatform(string name, Transform parent, GameObject ufoPrefab, Vector3 localPos, Vector3 scale, bool disableFirebreather)
    {
        GameObject platform = ufoPrefab != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(ufoPrefab, parent)
            : GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        platform.name = name;
        if (platform.transform.parent != parent)
        {
            platform.transform.SetParent(parent, false);
        }
        platform.transform.localPosition = localPos;
        platform.transform.localRotation = Quaternion.identity;
        platform.transform.localScale = scale;

        if (disableFirebreather)
        {
            Transform firebreather = platform.transform.Find("firebreather");
            if (firebreather != null)
            {
                firebreather.gameObject.SetActive(false);
            }
        }

        return platform;
    }
}
