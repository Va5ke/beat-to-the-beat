using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro; // Add this namespace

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
    public Transform spherePrefab;

    public Texture2D handTextureRight;
    public Texture2D handTextureLeft;
    public Texture2D footTextureRight;
    public Texture2D footTextureLeft;
    public Texture2D headTexture;

    public float bpm = 87f;
    public static float objectZPosition = 2.0f;

    // Add this for score display
    public TextMeshProUGUI scoreText; // Assign this in Inspector

    private float nextSpawnTime = 0.0f;
    private int currentBeatIndex = 0;
    private int currentSubdivisionIndex = 0;
    private int initialDelay = 6;
    private float subdivisionInterval;

    private List<List<TargetObjectData>[]> beatSequence;

    // Add these tracking variables
    private int totalTargetsToSpawn = 0;
    private int targetsHitCount = 0;

    private class TargetObjectData
    {
        public Vector3 position;
        public bool requiresRightSide;
        public BodyPartType bodyPartType;
        public TargetObjectData(float x, float y, bool rightSide, BodyPartType bodyPart)
        {
            position = new Vector3(x, y, ObjectSpawner.objectZPosition);
            requiresRightSide = rightSide;
            bodyPartType = bodyPart;
        }
    }

    void Start()
    {
        subdivisionInterval = (60f / bpm) / 2f;

        InitializeObjectSequence();
        CalculateTotalTargets();
        UpdateScoreDisplay();
    }

    void InitializeObjectSequence()
    {
        beatSequence = new List<List<TargetObjectData>[]>();

        for (int i = 0; i < initialDelay; i++)
        {
            AddBeat(
                null,
                null
            );
        }
        AddBeat( // *kick*
            new List<TargetObjectData> {
                new TargetObjectData(-3.5f, -2f, false, BodyPartType.Foot)
            },
            null
            );
        AddBeat( // I
                null,
                null
            );
        AddBeat( // wanna
                null,
                null
            );
        AddBeat( // see you
                null,
                null
            );
        AddBeat( // out that
                new List<TargetObjectData> {
                    new TargetObjectData(-5.5f, 4.5f, false, BodyPartType.Hand),
                    new TargetObjectData(5.5f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-1f, 4.5f, false, BodyPartType.Hand),
                    new TargetObjectData(1f, 4.5f, true, BodyPartType.Hand),
                }
            );
        AddBeat( // door baby
                new List<TargetObjectData> {
                    new TargetObjectData(-5.5f, 4.5f, false, BodyPartType.Hand),
                    new TargetObjectData(5.5f, 4.5f, true, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // bye bye
                new List<TargetObjectData> {
                    new TargetObjectData(-4f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 4.5f, true, BodyPartType.Hand),
                }
            );
        AddBeat( // bye (bye
                new List<TargetObjectData> {
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // bye) don't
                new List<TargetObjectData> {
                    new TargetObjectData(-3.5f, -3f, false, BodyPartType.Foot),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-2.5f, -3f, true, BodyPartType.Foot),
                }
            );
        AddBeat( // wanna be a 
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, -3f, true, BodyPartType.Foot),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(2.5f, -3f, false, BodyPartType.Foot),
                }
            );
        AddBeat( // fool for you
                new List<TargetObjectData> {
                    new TargetObjectData(-3.5f, -3f, false, BodyPartType.Foot),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-2.5f, -3f, true, BodyPartType.Foot),
                }
            );
        AddBeat( // ...
                new List<TargetObjectData> {
                    new TargetObjectData(2.5f, -3f, true, BodyPartType.Foot),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-2.5f, -3f, true, BodyPartType.Foot),
                }
            );
        AddBeat( // just another
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, -3f, true, BodyPartType.Foot),
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(2.5f, -3f, false, BodyPartType.Foot),
                }
            );
        AddBeat( // player in your
                new List<TargetObjectData> {
                    new TargetObjectData(-3.5f, -3f, false, BodyPartType.Foot),
                    new TargetObjectData(4.5f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-2.5f, -3f, true, BodyPartType.Foot),
                }
            );
        AddBeat( // game of two
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, -3f, true, BodyPartType.Foot),
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(2.5f, -3f, false, BodyPartType.Foot),
                }
            );
        AddBeat( // ...
                new List<TargetObjectData> {
                    new TargetObjectData(-2.5f, -3f, false, BodyPartType.Foot),
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(2.5f, -3f, false, BodyPartType.Foot),
                }
            );
        AddBeat( // ..
                new List<TargetObjectData> {
                    new TargetObjectData(2f, 4f, true, BodyPartType.Elbow)
                },
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, 4f, true, BodyPartType.Elbow)
                }
            );
        AddBeat( // you may
                new List<TargetObjectData> {
                    new TargetObjectData(2f, 1f, true, BodyPartType.Hand)
                },
                null
            );
        AddBeat( // hate me
                new List<TargetObjectData> {
                    new TargetObjectData(-2f, 4f, false, BodyPartType.Elbow)
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-3.5f, 4f, false, BodyPartType.Elbow)
                }
            );
        AddBeat( // but it
                new List<TargetObjectData> {
                    new TargetObjectData(-2f, 1f, false, BodyPartType.Hand)
                },
                null
            );
        AddBeat( // ain't no
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, 5.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, 5.5f, true, BodyPartType.Hand),
                }
            );
        AddBeat( // lie baby
                new List<TargetObjectData> {
                    new TargetObjectData(3.5f, 5.5f, true, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // bye bye
                new List<TargetObjectData> {
                    new TargetObjectData(-4f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 4.5f, true, BodyPartType.Hand),
                }
            );
        AddBeat( // bye (bye
                new List<TargetObjectData> {
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // bye) don't
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                }
            );
        AddBeat( // really wanna
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // make it
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                },
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                }
            );
        AddBeat( // tough
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                },
                null
            );
        AddBeat( // I just wanna
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                }
            );
        AddBeat( // tell ya that I've
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // had enough
                new List<TargetObjectData> {
                    new TargetObjectData(-1f, 5f, false, BodyPartType.Head)
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-1f, 5f, false, BodyPartType.Head)
                }
            );
        AddBeat( // ...
                new List<TargetObjectData> {
                    new TargetObjectData(-1f, 5f, false, BodyPartType.Head)
                },
                null
            );
        AddBeat( // ...
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                }
            );
        AddBeat( // might sound
                new List<TargetObjectData> {
                    new TargetObjectData(-3f, 6f, false, BodyPartType.Hand),
                },
                null
            );
        AddBeat( // crazy
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                },
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                }
           );
        AddBeat( // but it
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 5f, false, BodyPartType.Head)
                },
                null
           );
        AddBeat( // ain't no
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                }
           );
        AddBeat( // lie
                new List<TargetObjectData> {
                    new TargetObjectData(3f, 6f, true, BodyPartType.Hand),
                },
                null
           );
        AddBeat( // bye bye
                new List<TargetObjectData> {
                    new TargetObjectData(-4f, 4.5f, true, BodyPartType.Hand),
                },
                new List<TargetObjectData> {
                    new TargetObjectData(1f, 4.5f, true, BodyPartType.Hand),
                }
           );
        AddBeat( // bye
                new List<TargetObjectData> {
                    new TargetObjectData(5f, 4.5f, true, BodyPartType.Hand),
                },
                null
           );



    }

    // Helper method to add a beat with 4 subdivisions
    // Pass null for empty subdivisions (pauses)
    private void AddBeat(List<TargetObjectData> sub0, List<TargetObjectData> sub1)
    {
        List<TargetObjectData>[] beat = new List<TargetObjectData>[4];
        beat[0] = sub0;
        beat[1] = sub1;
        beatSequence.Add(beat);
    }

    void Update()
    {
        KinectManager manager = KinectManager.Instance;

        // Only spawn if Kinect is ready and we haven't finished the sequence
        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            if (currentBeatIndex < beatSequence.Count && nextSpawnTime < Time.time)
            {
                SpawnCurrentSubdivision();
                nextSpawnTime = Time.time + subdivisionInterval;
            }
        }
    }

    void SpawnCurrentSubdivision()
    {
        // Get the current beat
        List<TargetObjectData>[] currentBeat = beatSequence[currentBeatIndex];

        // Get the current subdivision within that beat
        List<TargetObjectData> objectsToSpawn = currentBeat[currentSubdivisionIndex];

        // Spawn objects if this subdivision isn't empty
        if (objectsToSpawn != null)
        {
            foreach (TargetObjectData data in objectsToSpawn)
            {
                SpawnSingleObject(data);
            }
        }

        // Move to next subdivision
        currentSubdivisionIndex++;

        if (currentSubdivisionIndex >= 2)
        {
            currentSubdivisionIndex = 0;
            currentBeatIndex++;
        }
    }

    void SpawnSingleObject(TargetObjectData data)
    {
        // Choose the right prefab (sphere for elbow, cube for others)
        Transform prefabToUse = (data.bodyPartType == BodyPartType.Elbow) ? spherePrefab : cubePrefab;

        if (prefabToUse)
        {
            Transform targetTransform = Instantiate(prefabToUse, data.position, Quaternion.identity) as Transform;
            targetTransform.parent = transform;

            Collider collider = targetTransform.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }

            // Set up the target component
            ObjectTarget objectTarget = targetTransform.GetComponent<ObjectTarget>();
            if (objectTarget != null)
            {
                objectTarget.Initialize(data.requiresRightSide, data.bodyPartType);
                objectTarget.SetSpawner(this); // Pass spawner reference for tracking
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
                StartCoroutine(EnableColliderAfterDelay(collider, targetTransform.gameObject));
            }

        }
    }

    IEnumerator EnableColliderAfterDelay(Collider collider, GameObject targetObject)
    {
        // Wait for a very short time (1-2 frames)
        yield return new WaitForSeconds(0.15f); // 50 milliseconds
                                                // or for even shorter: yield return null; // Wait 1 frame

        if (collider != null && targetObject != null)
        {
            collider.enabled = true;
        }
    }

    // Calculate total targets that will spawn
    void CalculateTotalTargets()
    {
        totalTargetsToSpawn = 0;
        foreach (List<TargetObjectData>[] beat in beatSequence)
        {
            for (int i = 0; i < beat.Length; i++)
            {
                if (beat[i] != null)
                {
                    totalTargetsToSpawn += beat[i].Count;
                }
            }
        }
    }

    // Update score display
    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"{targetsHitCount}/{totalTargetsToSpawn}";
        }
    }

    // Called when a target is hit
    public void OnTargetHit()
    {
        targetsHitCount++;
        UpdateScoreDisplay();
    }

    // Called when a target is missed
    public void OnTargetMissed()
    {
        UpdateScoreDisplay();
    }

    // Call this to reset the sequence
    public void ResetSequence()
    {
        currentBeatIndex = 0;
        currentSubdivisionIndex = 0;
        nextSpawnTime = 0.0f;
        targetsHitCount = 0; // Reset score counter
        UpdateScoreDisplay(); // Update display

        // Destroy any existing objects
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}