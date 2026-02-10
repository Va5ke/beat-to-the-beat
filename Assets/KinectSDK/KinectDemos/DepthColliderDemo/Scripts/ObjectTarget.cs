using UnityEngine;
using System.Collections;

public class ObjectTarget : MonoBehaviour
{
    private bool requiresRightSide = true;
    private BodyPartType bodyPartType;
    private float hitWindowDuration = 1f;
    private float spawnTime;
    private bool hasBeenHit = false;
    private bool isAnimating = false;

    private ObjectSpawner spawner; // Add this reference

    // Animation settings for miss
    private float shakeIntensity = 0.2f;
    private float shakeAnimDuration = 0.3f;

    void Start()
    {
        spawnTime = Time.time;
    }

    public void Initialize(bool needsRightSide, BodyPartType bodyPart, bool isPracticeMode = false)
    {
        requiresRightSide = needsRightSide;
        bodyPartType = bodyPart;

        // Set different duration for practice mode
        if (isPracticeMode)
        {
            hitWindowDuration = 10f; // 10 seconds for practice mode
        }
        else
        {
            hitWindowDuration = 1f; // 1 second for demo mode
        }
    }

    // Add this method to receive spawner reference
    public void SetSpawner(ObjectSpawner spawnerRef)
    {
        spawner = spawnerRef;
    }

    void Update()
    {
        if (!hasBeenHit && !isAnimating && Time.time > spawnTime + hitWindowDuration)
        {
            Miss();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasBeenHit || isAnimating)
            return;

        if (Time.time > spawnTime + hitWindowDuration)
            return;

        bool isCorrectBodyPart = false;

        switch (bodyPartType)
        {
            case BodyPartType.Hand:
                if (requiresRightSide)
                    isCorrectBodyPart = other.gameObject.name.Contains("HandRight");
                else
                    isCorrectBodyPart = other.gameObject.name.Contains("HandLeft");
                break;

            case BodyPartType.Foot:
                if (requiresRightSide)
                    isCorrectBodyPart = other.gameObject.name.Contains("FootRight");
                else
                    isCorrectBodyPart = other.gameObject.name.Contains("FootLeft");
                break;

            case BodyPartType.Head:
                isCorrectBodyPart = other.gameObject.name.Contains("Head");
                break;

            case BodyPartType.Elbow:
                if (requiresRightSide)
                    isCorrectBodyPart = other.gameObject.name.Contains("ElbowRight");
                else
                    isCorrectBodyPart = other.gameObject.name.Contains("ElbowLeft");
                break;
        }

        if (isCorrectBodyPart)
        {
            Hit(other);
        }
    }

    void Hit(Collider handCollider)
    {
        hasBeenHit = true;

        string sideText = requiresRightSide ? "right (red)" : "left (lime)";
        if (bodyPartType == BodyPartType.Head)
            sideText = "";
        else
            sideText = " " + sideText;

        Debug.Log("SUCCESS! Hit the" + sideText + " " + bodyPartType.ToString().ToLower() + " target!");

        // Notify spawner of successful hit
        if (spawner != null)
        {
            spawner.OnTargetHit();
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            Vector3 hitDirection = (transform.position - handCollider.transform.position).normalized;

            hitDirection.y += 0.5f;
            hitDirection.Normalize();

            float hitForce = 10f;
            rb.AddForce(hitDirection * hitForce, ForceMode.Impulse);

            Vector3 randomTorque = new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f)
            );
            rb.AddTorque(randomTorque, ForceMode.Impulse);
        }

        StartCoroutine(DestroyAfterDelay(3f));
    }

    void Miss()
    {
        hasBeenHit = true;

        string sideText = requiresRightSide ? "right (red)" : "left (lime)";
        if (bodyPartType == BodyPartType.Head)
            sideText = "";
        else
            sideText = " " + sideText;

        Debug.Log("FAIL! Missed the" + sideText + " " + bodyPartType.ToString().ToLower() + " target!");

        // Notify spawner of miss
        if (spawner != null)
        {
            spawner.OnTargetMissed();
        }

        StartCoroutine(FailAnimation());
    }

    IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    IEnumerator FailAnimation()
    {
        isAnimating = true;
        float elapsed = 0f;
        Vector3 originalPosition = transform.position;

        while (elapsed < shakeAnimDuration)
        {
            elapsed += Time.deltaTime;

            float xOffset = Random.Range(-shakeIntensity, shakeIntensity);
            float yOffset = Random.Range(-shakeIntensity, shakeIntensity);

            transform.position = originalPosition + new Vector3(xOffset, yOffset, 0);

            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                Color color = renderer.material.color;
                color.a = 1f - (elapsed / shakeAnimDuration);
                renderer.material.color = color;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}