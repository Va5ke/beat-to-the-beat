using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour 
{
    public AudioClip musicTrack;
    private AudioSource audioSource;
    private KinectManager manager;
    private bool musicStarted = false;
    
    void Start()
    {
        manager = KinectManager.Instance;
        
        // Get or add AudioSource component
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Configure audio source
        audioSource.clip = musicTrack;
        audioSource.playOnAwake = false;
        audioSource.loop = true; // Set to false if you want it to play once
    }
    
    void Update()
    {
        // Check if Kinect is initialized and user is detected
        if(manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            // Start music only once when player is first detected
            if(!musicStarted && musicTrack != null)
            {
                audioSource.Play();
                musicStarted = true;
                Debug.Log("Music started - Player detected!");
            }
        }
    }
    
    // Optional: Call this method to stop and reset the music
    public void StopMusic()
    {
        if(audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            musicStarted = false;
        }
    }
    
    // Optional: Call this method to restart the music
    public void RestartMusic()
    {
        StopMusic();
        musicStarted = false;
    }
}
