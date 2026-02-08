using UnityEngine;
using System.Collections;

public class CubeTarget : MonoBehaviour
{
    private bool requiresRightSide = true;
    private BodyPartType bodyPartType;
    private float hitWindowDuration = 19f;
    private float spawnTime;
    private bool hasBeenHit = false;
    private bool isAnimating = false;

    private Vector3 originalScale;
    private KinectManager manager;

    // Animation settings for miss
    private float shakeIntensity = 0.2f;
    private float shakeAnimDuration = 0.3f;

    void Start()
    {
        spawnTime = Time.time;
        originalScale = transform.localScale;
        manager = KinectManager.Instance;
    }

    public void Initialize(bool needsRightSide, BodyPartType bodyPart)
    {
        requiresRightSide = needsRightSide;
        bodyPartType = bodyPart;
    }

    void Update()
    {
        // Check if the hit window has expired
        if (!hasBeenHit && !isAnimating && Time.time > spawnTime + hitWindowDuration)
        {
            Miss();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Don't process if already hit or animating
        if (hasBeenHit || isAnimating)
            return;

        // Check if we're still within the hit window
        if (Time.time > spawnTime + hitWindowDuration)
            return;

        // Check if the correct body part collider hit this target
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
                // Head has no side preference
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
            sideText = ""; // No side for head
        else
            sideText = " " + sideText;

        Debug.Log("SUCCESS! Hit the" + sideText + " " + bodyPartType.ToString().ToLower() + " target!");

        // Enable physics
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;

            // Calculate hit direction and apply force
            Vector3 hitDirection = (transform.position - handCollider.transform.position).normalized;

            // Add some upward component to make it more dramatic
            hitDirection.y += 0.5f;
            hitDirection.Normalize();

            // Apply impulse force (adjust this value for more/less power)
            float hitForce = 10f;
            rb.AddForce(hitDirection * hitForce, ForceMode.Impulse);

            // Add some random spin for visual flair
            Vector3 randomTorque = new Vector3(
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f),
                Random.Range(-5f, 5f)
            );
            rb.AddTorque(randomTorque, ForceMode.Impulse);
        }

        // Destroy after falling for a while
        StartCoroutine(DestroyAfterDelay(3f));
    }

    void Miss()
    {
        hasBeenHit = true; // Prevent multiple miss calls

        string sideText = requiresRightSide ? "right (red)" : "left (lime)";
        if (bodyPartType == BodyPartType.Head)
            sideText = ""; // No side for head
        else
            sideText = " " + sideText;

        Debug.Log("FAIL! Missed the" + sideText + " " + bodyPartType.ToString().ToLower() + " target!");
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

        // Shake animation
        while (elapsed < shakeAnimDuration)
        {
            elapsed += Time.deltaTime;

            // Random shake offset
            float xOffset = Random.Range(-shakeIntensity, shakeIntensity);
            float yOffset = Random.Range(-shakeIntensity, shakeIntensity);

            transform.position = originalPosition + new Vector3(xOffset, yOffset, 0);

            // Fade out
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