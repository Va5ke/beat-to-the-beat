using UnityEngine;
using System.Collections;

public enum BodyPartType
{
    Hand,
    Foot,
    Head,
    Elbow
}

public class CubeSpawner : MonoBehaviour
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
    public float cubeZPosition = 5.0f; // Modifiable Z position for all cubes

    private float nextSpawnTime = 0.0f;
    private int currentCubeIndex = 0;
    private int totalCubes = 10;

    // Predetermined sequence of cube positions and body part types
    // true = right side (red), false = left side (lime)
    private Vector3[] cubePositions;
    private bool[] requiresRightSide;
    private BodyPartType[] bodyPartTypes;

    void Start()
    {
        InitializeCubeSequence();
    }

    void InitializeCubeSequence()
    {
        cubePositions = new Vector3[totalCubes];
        requiresRightSide = new bool[totalCubes];
        bodyPartTypes = new BodyPartType[totalCubes];

        // Define your sequence here - mix of different body parts
        // You can modify these positions and body parts to create your dance pattern

        cubePositions[0] = new Vector3(-3f, 2f, cubeZPosition);
        requiresRightSide[0] = false; // Left side (lime)
        bodyPartTypes[0] = BodyPartType.Hand;

        cubePositions[1] = new Vector3(3f, 2f, cubeZPosition);
        requiresRightSide[1] = true; // Right side (red)
        bodyPartTypes[1] = BodyPartType.Hand;

        cubePositions[2] = new Vector3(-2f, 0f, cubeZPosition);
        requiresRightSide[2] = false; // Left foot
        bodyPartTypes[2] = BodyPartType.Foot;

        cubePositions[3] = new Vector3(2f, 0f, cubeZPosition);
        requiresRightSide[3] = true; // Right foot
        bodyPartTypes[3] = BodyPartType.Foot;

        cubePositions[4] = new Vector3(0f, 4f, cubeZPosition);
        requiresRightSide[4] = false; // Head (side doesn't matter but we'll keep pattern)
        bodyPartTypes[4] = BodyPartType.Head;

        cubePositions[5] = new Vector3(-3f, 2.5f, cubeZPosition);
        requiresRightSide[5] = false; // Left elbow
        bodyPartTypes[5] = BodyPartType.Elbow;

        cubePositions[6] = new Vector3(3f, 2.5f, cubeZPosition);
        requiresRightSide[6] = true; // Right elbow
        bodyPartTypes[6] = BodyPartType.Elbow;

        cubePositions[7] = new Vector3(-2.5f, 1.5f, cubeZPosition);
        requiresRightSide[7] = false; // Left hand
        bodyPartTypes[7] = BodyPartType.Hand;

        cubePositions[8] = new Vector3(2.5f, 1.5f, cubeZPosition);
        requiresRightSide[8] = true; // Right hand
        bodyPartTypes[8] = BodyPartType.Hand;

        cubePositions[9] = new Vector3(0f, -0.5f, cubeZPosition);
        requiresRightSide[9] = true; // Right foot
        bodyPartTypes[9] = BodyPartType.Foot;
    }

    void Update()
    {
        KinectManager manager = KinectManager.Instance;

        // Only spawn if Kinect is ready and we haven't spawned all cubes
        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            if (currentCubeIndex < totalCubes && nextSpawnTime < Time.time)
            {
                SpawnCube();
                nextSpawnTime = Time.time + spawnInterval;
            }
        }
    }

    void SpawnCube()
    {
        Vector3 spawnPos = cubePositions[currentCubeIndex];
        bool needsRightSide = requiresRightSide[currentCubeIndex];
        BodyPartType bodyPart = bodyPartTypes[currentCubeIndex];

        // Choose the right prefab (sphere for elbow, cube for others)
        Transform prefabToUse = (bodyPart == BodyPartType.Elbow) ? spherePrefab : cubePrefab;

        if (prefabToUse)
        {
            Transform targetTransform = Instantiate(prefabToUse, spawnPos, Quaternion.identity) as Transform;
            targetTransform.parent = transform;

            // Set up the cube target component
            CubeTarget cubeTarget = targetTransform.GetComponent<CubeTarget>();
            if (cubeTarget != null)
            {
                cubeTarget.Initialize(needsRightSide, bodyPart);
            }

            // Set the texture and color
            Renderer renderer = targetTransform.GetComponent<Renderer>();
            if (renderer != null)
            {
                // Create a new material instance so each target has its own
                renderer.material = new Material(renderer.material);

                // For elbows (spheres), just apply color - no texture
                if (bodyPart == BodyPartType.Elbow)
                {
                    renderer.material.color = needsRightSide ? Color.red : new Color(100f / 255f, 255f / 255f, 0f / 255f);
                }
                else
                {
                    // For all others, select the appropriate texture
                    Texture2D textureToApply = null;

                    switch (bodyPart)
                    {
                        case BodyPartType.Hand:
                            textureToApply = needsRightSide ? handTextureRight : handTextureLeft;
                            break;
                        case BodyPartType.Foot:
                            textureToApply = needsRightSide ? footTextureRight : footTextureLeft;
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
                        if (bodyPart == BodyPartType.Head)
                            renderer.material.color = Color.white;
                        else
                            renderer.material.color = needsRightSide ? Color.red : Color.green;
                    }
                }
            }

            currentCubeIndex++;
        }
    }

    // Call this to reset the sequence
    public void ResetSequence()
    {
        currentCubeIndex = 0;
        nextSpawnTime = 0.0f;

        // Destroy any existing cubes
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}