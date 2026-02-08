using UnityEngine;
using System.Collections;

public class CubeSpawner : MonoBehaviour 
{
    public Transform cubePrefab;
    public float spawnInterval = 0.5f;
    public float cubeZPosition = 5.0f; // Modifiable Z position for all cubes
    
    private float nextSpawnTime = 0.0f;
    private int currentCubeIndex = 0;
    private int totalCubes = 10;
    
    // Predetermined sequence of cube positions and hand types
    // true = right hand (red), false = left hand (lime)
    private Vector3[] cubePositions;
    private bool[] requiresRightHand;
    
    void Start()
    {
        InitializeCubeSequence();
    }
    
    void InitializeCubeSequence()
    {
        cubePositions = new Vector3[totalCubes];
        requiresRightHand = new bool[totalCubes];
        
        // Define your sequence here - alternating pattern for now
        // You can modify these positions to create your dance pattern
        cubePositions[0] = new Vector3(-3f, 2f, cubeZPosition);
        requiresRightHand[0] = false; // Left hand (lime)
        
        cubePositions[1] = new Vector3(3f, 2f, cubeZPosition);
        requiresRightHand[1] = true; // Right hand (red)
        
        cubePositions[2] = new Vector3(-2f, 3f, cubeZPosition);
        requiresRightHand[2] = false; // Left hand
        
        cubePositions[3] = new Vector3(2f, 3f, cubeZPosition);
        requiresRightHand[3] = true; // Right hand
        
        cubePositions[4] = new Vector3(-3f, 1f, cubeZPosition);
        requiresRightHand[4] = false; // Left hand
        
        cubePositions[5] = new Vector3(3f, 1f, cubeZPosition);
        requiresRightHand[5] = true; // Right hand
        
        cubePositions[6] = new Vector3(0f, 2.5f, cubeZPosition);
        requiresRightHand[6] = false; // Left hand
        
        cubePositions[7] = new Vector3(0f, 2.5f, cubeZPosition);
        requiresRightHand[7] = true; // Right hand (same position)
        
        cubePositions[8] = new Vector3(-2.5f, 2f, cubeZPosition);
        requiresRightHand[8] = false; // Left hand
        
        cubePositions[9] = new Vector3(2.5f, 2f, cubeZPosition);
        requiresRightHand[9] = true; // Right hand
    }
    
    void Update () 
    {
        KinectManager manager = KinectManager.Instance;
        
        // Only spawn if Kinect is ready and we haven't spawned all cubes
        if(manager && manager.IsInitialized() && manager.IsUserDetected())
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
        if(cubePrefab)
        {
            Vector3 spawnPos = cubePositions[currentCubeIndex];
            bool needsRightHand = requiresRightHand[currentCubeIndex];
            
            Transform cubeTransform = Instantiate(cubePrefab, spawnPos, Quaternion.identity) as Transform;
            cubeTransform.parent = transform;
            
            // Set up the cube target component
            CubeTarget cubeTarget = cubeTransform.GetComponent<CubeTarget>();
            if(cubeTarget != null)
            {
                cubeTarget.Initialize(needsRightHand);
            }
            
            // Set the color based on hand requirement
            Renderer renderer = cubeTransform.GetComponent<Renderer>();
            if(renderer != null)
            {
                if(needsRightHand)
                    renderer.material.color = Color.red; // Right hand
                else
                    renderer.material.color = Color.green; // Left hand (lime)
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
        foreach(Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
