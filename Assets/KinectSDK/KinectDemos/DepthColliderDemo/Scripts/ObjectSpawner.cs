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

public enum GameMode
{
    Demo,
    Practice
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
    public TextMeshProUGUI scoreText;

    // Practice mode settings
    public GameMode currentMode = GameMode.Demo;
    public float practiceSpawnInterval = 1.5f; // Time between spawns in practice mode
    public int maxPracticeTargets = 50; // Max targets to spawn in practice mode
    private int practiceTargetsSpawned = 0;

    // Define spawn area bounds for practice mode
    public Vector2 xRange = new Vector2(-6f, 6f);
    public Vector2 yRange = new Vector2(-3f, 6f);

    private float nextSpawnTime = 0.0f;
    private int currentBeatIndex = 0;
    private int currentSubdivisionIndex = 0;
    private int initialDelay = 6;
    private float subdivisionInterval;

    private List<List<TargetObjectData>[]> beatSequence;

    // Add these tracking variables
    private int totalTargetsToSpawn = 0;
    private int targetsHitCount = 0;

    public MenuManager menuManager;
    private bool sequenceComplete = false;
    public GameObject gameCanvas;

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

        if (currentMode == GameMode.Demo)
        {
            InitializeObjectSequence();
            CalculateTotalTargets();
        }
        else
        {
            // Practice mode doesn't need pre-calculated sequence
            totalTargetsToSpawn = maxPracticeTargets;
        }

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

        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            if (sequenceComplete) return; // Don't spawn if sequence is complete

            if (currentMode == GameMode.Demo)
            {
                UpdateDemoMode();
            }
            else if (currentMode == GameMode.Practice)
            {
                UpdatePracticeMode();
            }
        }
    }

    void UpdateDemoMode()
    {
        // Only spawn if we're actually in demo mode
        if (currentMode != GameMode.Demo || sequenceComplete)
            return;

        if (currentBeatIndex < beatSequence.Count && nextSpawnTime < Time.time)
        {
            SpawnCurrentSubdivision();
            nextSpawnTime = Time.time + subdivisionInterval;
        }
        else if (currentBeatIndex >= beatSequence.Count && !sequenceComplete)
        {
            // Demo mode sequence complete
            sequenceComplete = true;
            StartCoroutine(ReturnToMenuAfterDelay(5f));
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

    void UpdatePracticeMode()
    {
        // Only spawn if we're actually in practice mode
        if (currentMode != GameMode.Practice || sequenceComplete)
            return;

        // Spawn random targets at intervals
        if (practiceTargetsSpawned < maxPracticeTargets && nextSpawnTime < Time.time)
        {
            SpawnRandomTarget();
            nextSpawnTime = Time.time + practiceSpawnInterval;
        }
        else if (practiceTargetsSpawned >= maxPracticeTargets && !sequenceComplete)
        {
            // Practice mode targets complete
            sequenceComplete = true;
            StartCoroutine(ReturnToMenuAfterDelay(5f));
        }
    }

    IEnumerator ReturnToMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Return to main menu (third panel state)
        if (menuManager != null)
        {
            // Hide score display
            if (gameCanvas != null)
            {
                gameCanvas.SetActive(false);
            }

            // Reset the spawner first
            ResetSequence();
            sequenceComplete = false;

            // Disable spawner
            this.enabled = false;

            // Reactivate menu manager and show third page
            menuManager.enabled = true;
            menuManager.ReturnToMenu();
        }
    }

    // Modified ResetSequence to reset completion flag
    public void ResetSequence()
    {
        // Stop all coroutines that might be running
        StopAllCoroutines();

        currentBeatIndex = 0;
        currentSubdivisionIndex = 0;
        nextSpawnTime = 0.0f;
        practiceTargetsSpawned = 0;
        targetsHitCount = 0; // Reset score counter for both modes
        sequenceComplete = false; // Reset completion flag

        // Destroy any existing objects
        foreach (Transform child in transform)
        {
            if (child != null)
                Destroy(child.gameObject);
        }

        // Update score display
        UpdateScoreDisplay();
    }

    void SpawnRandomTarget()
    {
        // Random position within bounds
        float randomX = Random.Range(xRange.x, xRange.y);
        float randomY = Random.Range(yRange.x, yRange.y);

        // Random body part type
        System.Array bodyPartTypes = System.Enum.GetValues(typeof(BodyPartType));
        BodyPartType randomBodyPart = (BodyPartType)bodyPartTypes.GetValue(Random.Range(0, bodyPartTypes.Length));

        // Random side (50/50 chance)
        bool randomSide = Random.value > 0.5f;

        // Create target data
        TargetObjectData randomData = new TargetObjectData(randomX, randomY, randomSide, randomBodyPart);

        // Spawn it
        SpawnSingleObject(randomData);

        practiceTargetsSpawned++;
    }

    void SpawnSingleObject(TargetObjectData data)
    {
        // Don't spawn if sequence is complete
        if (sequenceComplete)
            return;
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
                // Pass whether this is practice mode
                bool isPractice = (currentMode == GameMode.Practice);
                objectTarget.Initialize(data.requiresRightSide, data.bodyPartType, isPractice);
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
            if (currentMode == GameMode.Demo)
            {
                scoreText.text = $"{targetsHitCount}/{totalTargetsToSpawn}";
                Debug.Log($"Demo Score: {targetsHitCount}/{totalTargetsToSpawn}");
            }
            else
            {
                scoreText.text = $"{targetsHitCount}/{maxPracticeTargets}";
                Debug.Log($"Practice Score: {targetsHitCount}/{maxPracticeTargets}");
            }
        }
        else
        {
            Debug.LogWarning("scoreText is null!");
        }
    }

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

    // Public method to switch modes
    public void SetGameMode(GameMode mode)
    {
        // Stop all current spawning first
        ResetSequence();

        // Clear any remaining targets
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        currentMode = mode;

        // Reset practice-specific counter
        practiceTargetsSpawned = 0;
        sequenceComplete = false;

        // Show score display
        if (gameCanvas != null)
        {
            gameCanvas.SetActive(true);
        }

        if (mode == GameMode.Demo)
        {
            // Re-initialize the sequence for demo mode
            if (beatSequence == null)
                InitializeObjectSequence();
            CalculateTotalTargets();

            // Reset demo mode variables
            currentBeatIndex = 0;
            currentSubdivisionIndex = 0;
            nextSpawnTime = Time.time;

            // Force update score display
            UpdateScoreDisplay();
        }
        else if (mode == GameMode.Practice)
        {
            // Reset practice mode variables
            nextSpawnTime = Time.time;

            // Force update score display
            UpdateScoreDisplay();
        }
    }
}