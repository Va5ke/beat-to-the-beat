using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject[] tutorialPages;

    [Header("Buttons")]
    public Button nextButton1;
    public Button prevButton2;
    public Button nextButton2;
    public Button prevButton3;
    public Button playDemoButton;
    public Button practiceModeButton;

    [Header("Hand Cursor")]
    public RectTransform handCursor;
    public float cursorSmoothSpeed = 10f;

    [Header("Settings")]
    public float hoverDuration = 2.0f;

    [Header("Kinect Settings")]
    public float kinectXScale = 1f; // Adjust these values to scale Kinect coordinates
    public float kinectYScale = 1f;
    public Vector2 kinectOffset = Vector2.zero; // Offset to adjust position

    private int currentPage = 0;
    private KinectManager manager;
    private Button currentHoveredButton = null;
    private float hoverTimer = 0f;
    private Vector3 targetCursorPosition;
    private Canvas canvas;

    [Header("Scripts")]
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private ObjectSpawner objectSpawner;
    [SerializeField] private DepthImageViewer depthImageViewer;

    void Start()
    {
        manager = KinectManager.Instance;

        // Get canvas component
        canvas = handCursor.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Hand cursor is not inside a Canvas!");
            return;
        }

        // Find the components in the scene
        musicManager = FindObjectOfType<MusicManager>();
        objectSpawner = FindObjectOfType<ObjectSpawner>();

        // Disable spawner and music at start
        if (objectSpawner != null)
            objectSpawner.enabled = false;
        if (musicManager != null)
            musicManager.enabled = false;

        // Show only first page
        ShowPage(0);

        // Set up button listeners
        if (nextButton1 != null) SetupButton(nextButton1);
        if (prevButton2 != null) SetupButton(prevButton2);
        if (nextButton2 != null) SetupButton(nextButton2);
        if (prevButton3 != null) SetupButton(prevButton3);
        if (playDemoButton != null) SetupButton(playDemoButton);
        if (practiceModeButton != null) SetupButton(practiceModeButton);

        // Hide cursor initially
        if (handCursor != null)
            handCursor.gameObject.SetActive(false);
    }

    void SetupButton(Button button)
    {
        button.interactable = true;
    }

    void Update()
    {
        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            UpdateHandCursor();
            CheckButtonHover();
        }
        else
        {
            if (handCursor != null && handCursor.gameObject.activeSelf)
                handCursor.gameObject.SetActive(false);
        }
    }

    void UpdateHandCursor()
    {
        uint userId = manager.GetPlayer1ID();

        if (manager.IsJointTracked(userId, (int)KinectWrapper.NuiSkeletonPositionIndex.HandRight))
        {
            Vector3 handPos = manager.GetJointPosition(userId, (int)KinectWrapper.NuiSkeletonPositionIndex.HandRight);

            // DEBUG: Log the raw hand position
            // Debug.Log($"Raw Kinect Hand Pos: X={handPos.x:F2}, Y={handPos.y:F2}, Z={handPos.z:F2}");

            // Convert Kinect coordinates to screen space
            Vector2 screenPos = KinectToScreenPosition(handPos);

            // DEBUG: Log the converted screen position
            // Debug.Log($"Converted Screen Pos: X={screenPos.x:F0}, Y={screenPos.y:F0}");

            // Convert screen position to canvas local position
            Vector2 localPos;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.GetComponent<RectTransform>(),
                screenPos,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main,
                out localPos))
            {
                targetCursorPosition = localPos;

                // Smooth cursor movement
                handCursor.anchoredPosition = Vector2.Lerp(
                    handCursor.anchoredPosition,
                    targetCursorPosition,
                    Time.deltaTime * cursorSmoothSpeed
                );

                // DEBUG: Log final cursor position
                // Debug.Log($"Cursor Position: {handCursor.anchoredPosition}");
            }

            // Make cursor visible
            if (!handCursor.gameObject.activeSelf)
                handCursor.gameObject.SetActive(true);
        }
        else
        {
            if (handCursor.gameObject.activeSelf)
                handCursor.gameObject.SetActive(false);
        }
    }

    Vector2 KinectToScreenPosition(Vector3 kinectPos)
    {

        float normalizedX = (kinectPos.x + 0.1f);
        float normalizedY = (kinectPos.y - 0.8f);

        // Apply scaling and offset
        normalizedX = (normalizedX * kinectXScale) + kinectOffset.x;
        normalizedY = (normalizedY * kinectYScale) + kinectOffset.y;

        // Clamp to screen
        normalizedX = Mathf.Clamp01(normalizedX);
        normalizedY = Mathf.Clamp01(normalizedY);

        float screenX = normalizedX * Screen.width;
        float screenY = normalizedY * Screen.height;

        return new Vector2(screenX, screenY);
    }

    void CheckButtonHover()
    {
        if (!handCursor.gameObject.activeSelf)
            return;

        Button hoveredButton = GetButtonUnderCursor();

        if (hoveredButton != null && hoveredButton == currentHoveredButton)
        {
            hoverTimer += Time.deltaTime;
            UpdateButtonHoverVisual(hoveredButton, hoverTimer / hoverDuration);

            if (hoverTimer >= hoverDuration)
            {
                ActivateButton(hoveredButton);
                hoverTimer = 0f;
                currentHoveredButton = null;
            }
        }
        else
        {
            if (currentHoveredButton != null)
            {
                ResetButtonHoverVisual(currentHoveredButton);
            }

            currentHoveredButton = hoveredButton;
            hoverTimer = 0f;
        }
    }

    Button GetButtonUnderCursor()
    {
        if (!handCursor.gameObject.activeSelf)
            return null;

        Vector3 cursorScreenPos = RectTransformUtility.WorldToScreenPoint(
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main,
            handCursor.position
        );

        Button[] buttonsToCheck = GetCurrentPageButtons();

        foreach (Button button in buttonsToCheck)
        {
            if (button != null && button.gameObject.activeSelf)
            {
                RectTransform buttonRect = button.GetComponent<RectTransform>();
                if (RectTransformUtility.RectangleContainsScreenPoint(
                    buttonRect,
                    cursorScreenPos,
                    canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main))
                {
                    return button;
                }
            }
        }

        return null;
    }

    Button[] GetCurrentPageButtons()
    {
        switch (currentPage)
        {
            case 0:
                return new Button[] { nextButton1 };
            case 1:
                return new Button[] { prevButton2, nextButton2 };
            case 2:
                return new Button[] { prevButton3, playDemoButton, practiceModeButton };
            default:
                return new Button[0];
        }
    }

    void UpdateButtonHoverVisual(Button button, float progress)
    {
        button.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.1f, progress);

        // Optional: Change button color
        ColorBlock colors = button.colors;
        colors.normalColor = Color.Lerp(Color.white, new Color(0.8f, 0.9f, 1f), progress);
        button.colors = colors;
    }

    void ResetButtonHoverVisual(Button button)
    {
        button.transform.localScale = Vector3.one;

        // Reset button color
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        button.colors = colors;
    }

    void ActivateButton(Button button)
    {
        ResetButtonHoverVisual(button);

        if (button == nextButton1 || button == nextButton2)
        {
            NextPage();
        }
        else if (button == prevButton2 || button == prevButton3)
        {
            PrevPage();
        }
        else if (button == playDemoButton)
        {
            StartGame();
        }
        else if (button == practiceModeButton)
        {
            StartPracticeMode();
        }
    }

    void NextPage()
    {
        if (currentPage < tutorialPages.Length - 1)
        {
            currentPage++;
            ShowPage(currentPage);
        }
    }

    void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            ShowPage(currentPage);
        }
    }

    void ShowPage(int pageIndex)
    {
        for (int i = 0; i < tutorialPages.Length; i++)
        {
            tutorialPages[i].SetActive(i == pageIndex);
        }
    }

    void StartGame()
    {
        Debug.Log("Starting Demo Mode!");
        manager.DisplayUserMap = false;
        manager.DisplayColorMap = false;
        if (depthImageViewer != null)
        {
            depthImageViewer.enabled = true;
        }
        foreach (GameObject page in tutorialPages)
        {
            page.SetActive(false);
        }

        handCursor.gameObject.SetActive(false);
        this.enabled = false;

        // Enable spawner and set to demo mode
        if (objectSpawner != null)
        {
            objectSpawner.enabled = true;
            objectSpawner.SetGameMode(GameMode.Demo);
        }

        if (musicManager != null)
        {
            musicManager.enabled = true;
        }
    }

    void StartPracticeMode()
    {
        manager.DisplayUserMap = false;
        manager.DisplayColorMap = false;
        if (depthImageViewer != null)
        {
            depthImageViewer.enabled = true;
        }
        Debug.Log("Starting Practice Mode!");

        foreach (GameObject page in tutorialPages)
        {
            page.SetActive(false);
        }

        handCursor.gameObject.SetActive(false);
        this.enabled = false;

        // Enable spawner and set to practice mode
        if (objectSpawner != null)
        {
            objectSpawner.enabled = true;
            objectSpawner.SetGameMode(GameMode.Practice);
        }
    }

    // Helper method to debug Kinect coordinates
    public void DebugKinectCoordinates()
    {
        if (manager && manager.IsInitialized() && manager.IsUserDetected())
        {
            uint userId = manager.GetPlayer1ID();
            Vector3 handPos = manager.GetJointPosition(userId, (int)KinectWrapper.NuiSkeletonPositionIndex.HandRight);
            Debug.Log($"DEBUG - Kinect Hand Position: X={handPos.x:F3}, Y={handPos.y:F3}, Z={handPos.z:F3}");
            Debug.Log($"Screen dimensions: {Screen.width}x{Screen.height}");

            // Also check other joints for reference
            Vector3 shoulderPos = manager.GetJointPosition(userId, (int)KinectWrapper.NuiSkeletonPositionIndex.ShoulderRight);
            Vector3 headPos = manager.GetJointPosition(userId, (int)KinectWrapper.NuiSkeletonPositionIndex.Head);
            Debug.Log($"Shoulder: X={shoulderPos.x:F3}, Y={shoulderPos.y:F3}");
            Debug.Log($"Head: X={headPos.x:F3}, Y={headPos.y:F3}");
        }
    }

    public void ReturnToMenu()
    {
        manager.DisplayUserMap = true;
        manager.DisplayColorMap = true;

        if (depthImageViewer != null)
        {
            depthImageViewer.enabled = false;
        }

        Debug.Log("Returning to main menu...");

        // Show third page (main menu)
        ShowPage(2); // Assuming page 2 is your main menu page

        // Show cursor
        if (handCursor != null)
            handCursor.gameObject.SetActive(true);

        // Make sure menu manager is enabled
        this.enabled = true;

        // Stop any music that might be playing
        if (musicManager != null)
        {
            musicManager.StopMusic();
            musicManager.enabled = false;
        }
    }
}