using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum BodyPartType
{
    Hand,
    Foot,
    Head,
    Elbow
}

public class ObjectSpawner : MonoBehaviour
{
    public Transform cubePrefab;
    public Transform spherePrefab; // For elbows

    // Textures for each body part and side
    public Texture2D handTextureRight;
    public Texture2D handTextureLeft;
    public Texture2D footTextureRight;
    public Texture2D footTextureLeft;
    public Texture2D headTexture; // Only one for head (no sides)
                                  // Elbows use sphere with just color, no texture needed

    public float spawnInterval = 0.5f;
    public float objectZPosition = 5.0f; // Modifiable Z position for all cubes

    private float nextSpawnTime = 0.0f;
    private int currentSpawnIndex = 0;

    // Each spawn moment can have multiple objects
    // List of lists: each inner list contains all objects to spawn at that moment
    private List<List<TargetObjectData>> spawnSequence;

    // Data for a single target object
    private class TargetObjectData
    {
        public Vector3 position;
        public bool requiresRightSide;
        public BodyPartType bodyPartType;

        public TargetObjectData(Vector3 pos, bool rightSide, BodyPartType bodyPart)
        {
            position = pos;
            requiresRightSide = rightSide;
            bodyPartType = bodyPart;
        }
    }

    void Start()
    {
        InitializeObjectSequence();
    }

    void InitializeObjectSequence()
    {
        spawnSequence = new List<List<TargetObjectData>>();

        // Define your sequence here - each AddSpawnMoment can have multiple objects
        // You can add 1 or more objects to spawn at the same time

        // Example: Spawn 1 - Single left hand target
        AddSpawnMoment(
            new TargetObjectData(new Vector3(-3f, 2f, objectZPosition), false, BodyPartType.Hand)
        );

        // Example: Spawn 2 - Single right hand target
        AddSpawnMoment(
            new TargetObjectData(new Vector3(3f, 2f, objectZPosition), true, BodyPartType.Hand)
        );

        // Example: Spawn 3 - BOTH feet at the same time!
        AddSpawnMoment(
            new TargetObjectData(new Vector3(-2f, 0f, objectZPosition), false, BodyPartType.Foot),
            new TargetObjectData(new Vector3(2f, 0f, objectZPosition), true, BodyPartType.Foot)
        );

        // Example: Spawn 4 - Single head target
        AddSpawnMoment(
            new TargetObjectData(new Vector3(0f, 4f, objectZPosition), false, BodyPartType.Head)
        );

        // Example: Spawn 5 - Both elbows at once!
        AddSpawnMoment(
            new TargetObjectData(new Vector3(-3f, 2.5f, objectZPosition), false, BodyPartType.Elbow),
            new TargetObjectData(new Vector3(3f, 2.5f, objectZPosition), true, BodyPartType.Elbow)
        );

        // Example: Spawn 6 - Three targets at once: both hands + head!
        AddSpawnMoment(
            new TargetObjectData(new Vector3(-2.5f, 1.5f, objectZPosition), false, BodyPartType.Hand),
            new TargetObjectData(new Vector3(2.5f, 1.5f, objectZPosition), true, BodyPartType.Hand),
            new TargetObjectData(new Vector3(0f, 3.5f, objectZPosition), false, BodyPartType.Head)
        );

        // Example: Spawn 7 - Single right hand
        AddSpawnMoment(
            new TargetObjectData(new Vector3(2.5f, 2f, objectZPosition), true, BodyPartType.Hand)
        );

        // Example: Spawn 8 - Both hands + both feet = 4 targets at once!
        AddSpawnMoment(
            new TargetObjectData(new Vector3(-2.5f, 2f, objectZPosition), false, BodyPartType.Hand),
            new TargetObjectData(new Vector3(2.5f, 2f, objectZPosition), true, BodyPartType.Hand),
            new TargetObjectData(new Vector3(-2f, 0.5f, objectZPosition), false, BodyPartType.Foot),
            new TargetObjectData(new Vector3(2f, 0.5f, objectZPosition), true, BodyPartType.Foot)
        );
    }

    // Helper method to add a spawn moment with 1 or more objects
    private void AddSpawnMoment(params TargetObjectData[] objects)
    {
        List<TargetObjectData> spawnGroup = new List<TargetObjectData>(objects);
        spawnSequence.Add(spawnGroup);
    }

    void Update()
    {
        KinectManager manager = KinectManager.Instance;

        // Only spawn if Kinect is ready and we haven't spawned all moments
        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            if (currentSpawnIndex < spawnSequence.Count && nextSpawnTime < Time.time)
            {
                SpawnObjects();
                nextSpawnTime = Time.time + spawnInterval;
            }
        }
    }

    void SpawnObjects()
    {
        // Get all objects to spawn at this moment
        List<TargetObjectData> objectsToSpawn = spawnSequence[currentSpawnIndex];

        // Spawn each object in the group
        foreach (TargetObjectData data in objectsToSpawn)
        {
            SpawnSingleObject(data);
        }

        currentSpawnIndex++;
    }

    void SpawnSingleObject(TargetObjectData data)
    {
        // Choose the right prefab (sphere for elbow, cube for others)
        Transform prefabToUse = (data.bodyPartType == BodyPartType.Elbow) ? spherePrefab : cubePrefab;

        if (prefabToUse)
        {
            Transform targetTransform = Instantiate(prefabToUse, data.position, Quaternion.identity) as Transform;
            targetTransform.parent = transform;

            // Set up the cube target component
            ObjectTarget cubeTarget = targetTransform.GetComponent<ObjectTarget>();
            if (cubeTarget != null)
            {
                cubeTarget.Initialize(data.requiresRightSide, data.bodyPartType);
            }

            // Set the texture and color
            Renderer renderer = targetTransform.GetComponent<Renderer>();
            if (renderer != null)
            {
                // Create a new material instance so each target has its own
                renderer.material = new Material(renderer.material);

                // For elbows (spheres), just apply color - no texture
                if (data.bodyPartType == BodyPartType.Elbow)
                {
                    Color limeColor = new Color(100f / 255f, 255f / 255f, 0f / 255f); // RGB(100, 255, 0)
                    renderer.material.color = data.requiresRightSide ? Color.red : limeColor;
                }
                else
                {
                    // For all others, select the appropriate texture
                    Texture2D textureToApply = null;

                    switch (data.bodyPartType)
                    {
                        case BodyPartType.Hand:
                            textureToApply = data.requiresRightSide ? handTextureRight : handTextureLeft;
                            break;
                        case BodyPartType.Foot:
                            textureToApply = data.requiresRightSide ? footTextureRight : footTextureLeft;
                            break;
                        case BodyPartType.Head:
                            textureToApply = headTexture; // No side for head
                            break;
                    }

                    if (textureToApply != null)
                    {
                        renderer.material.mainTexture = textureToApply;
                        // Set color to white so texture shows true colors
                        renderer.material.color = Color.white;
                    }
                    else
                    {
                        // Fallback to color if texture is missing
                        Color limeColor = new Color(100f / 255f, 255f / 255f, 0f / 255f); // RGB(100, 255, 0)
                        if (data.bodyPartType == BodyPartType.Head)
                            renderer.material.color = Color.white;
                        else
                            renderer.material.color = data.requiresRightSide ? Color.red : limeColor;
                    }
                }
            }
        }
    }

    // Call this to reset the sequence
    public void ResetSequence()
    {
        currentSpawnIndex = 0;
        nextSpawnTime = 0.0f;

        // Destroy any existing objects
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}