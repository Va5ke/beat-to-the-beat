using UnityEngine;
using System.Collections;

public class CubeTarget : MonoBehaviour 
{
    private bool requiresRightHand = true;
    private float hitWindowDuration = 1f;
    private float spawnTime;
    private bool hasBeenHit = false;
    private bool isAnimating = false;
    
    private Vector3 originalScale;
    private KinectManager manager;
    
    // Animation settings
    private float successScaleMultiplier = 1.5f;
    private float successAnimDuration = 0.3f;
    
    private float shakeIntensity = 0.2f;
    private float shakeAnimDuration = 0.3f;
    
    void Start()
    {
        spawnTime = Time.time;
        originalScale = transform.localScale;
        manager = KinectManager.Instance;
    }
    
    public void Initialize(bool needsRightHand)
    {
        requiresRightHand = needsRightHand;
    }
    
    void Update () 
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
        if(hasBeenHit || isAnimating)
            return;
        
        // Check if we're still within the hit window
        if(Time.time > spawnTime + hitWindowDuration)
            return;
        
        // Check if the correct hand collider hit this cube
        bool isRightHandCollider = other.gameObject.name.Contains("HandRight");
        bool isLeftHandCollider = other.gameObject.name.Contains("HandLeft");
        
        if((requiresRightHand && isRightHandCollider) || (!requiresRightHand && isLeftHandCollider))
        {
            Hit();
        }
    }
    
    void Hit()
    {
        hasBeenHit = true;
        Debug.Log("SUCCESS! Hit the " + (requiresRightHand ? "red (right)" : "lime (left)") + " cube!");
        StartCoroutine(SuccessAnimation());
    }
    
    void Miss()
    {
        hasBeenHit = true; // Prevent multiple miss calls
        Debug.Log("FAIL! Missed the " + (requiresRightHand ? "red (right)" : "lime (left)") + " cube!");
        StartCoroutine(FailAnimation());
    }
    
    IEnumerator SuccessAnimation()
    {
        isAnimating = true;
        float elapsed = 0f;
        Vector3 targetScale = originalScale * successScaleMultiplier;
        
        // Scale up
        while(elapsed < successAnimDuration / 2)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (successAnimDuration / 2);
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        // Scale back down and fade
        elapsed = 0f;
        while(elapsed < successAnimDuration / 2)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / (successAnimDuration / 2);
            transform.localScale = Vector3.Lerp(targetScale, originalScale * 0.1f, t);
            
            // Fade out
            Renderer renderer = GetComponent<Renderer>();
            if(renderer != null)
            {
                Color color = renderer.material.color;
                color.a = 1f - t;
                renderer.material.color = color;
            }
            
            yield return null;
        }
        
        Destroy(gameObject);
    }
    
    IEnumerator FailAnimation()
    {
        isAnimating = true;
        float elapsed = 0f;
        Vector3 originalPosition = transform.position;
        
        // Shake animation
        while(elapsed < shakeAnimDuration)
        {
            elapsed += Time.deltaTime;
            
            // Random shake offset
            float xOffset = Random.Range(-shakeIntensity, shakeIntensity);
            float yOffset = Random.Range(-shakeIntensity, shakeIntensity);
            
            transform.position = originalPosition + new Vector3(xOffset, yOffset, 0);
            
            // Fade out
            Renderer renderer = GetComponent<Renderer>();
            if(renderer != null)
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
