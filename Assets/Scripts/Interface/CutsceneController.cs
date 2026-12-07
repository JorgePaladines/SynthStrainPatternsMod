using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// DESIGN PATTERN: Singleton
/// This class uses a singleton pattern because a cutscene can happen in any scene and from any trigger, so having a globally accessible controller makes it easier to manage cutscenes without needing to reference specific objects in each scene.
/// It manages the cutscene system, including displaying cutscene images and text, handling audio playback, and controlling the flow of cutscene sequences.
/// It also allows for skipping cutscenes and ensures smooth transitions between cutscene entries.
/// </summary>
public class CutsceneController : MonoBehaviour
{
    private static CutsceneController instance;
    public static CutsceneController Instance => instance;

    [Header("UI References")]
    private UIDocument cutsceneDocument;
    private VisualElement rootContainer;
    private VisualElement screenshotContainer1;
    private VisualElement screenshotContainer2;
    private VisualElement cutscenePicture1;
    private VisualElement cutscenePicture2;
    private VisualElement cutsceneTextContainer1;
    private VisualElement cutsceneTextContainer2;
    private Label cutsceneText1;
    private Label cutsceneText2;
    
    [Header("Audio")]
    private AudioSource audioSource;
    
    // Track which slot is currently active
    private bool useSlot1 = true;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 1f;

    [Header("State")]
    private CutsceneTrigger currentTrigger;
    private CutsceneSequence currentSequence;
    private int currentIndex = 0;
    private bool isCutsceneActive = false;
    private bool isTransitioning = false;
    [SerializeField] private bool skipRequested = false;
    private Coroutine currentTransition;

    private void Awake()
    {
        // Make this a singleton
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        cutsceneDocument = GetComponent<UIDocument>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        rootContainer = cutsceneDocument.rootVisualElement.Q<VisualElement>("root-container");
        
        screenshotContainer1 = cutsceneDocument.rootVisualElement.Q<VisualElement>("screenshot-container-1");
        screenshotContainer2 = cutsceneDocument.rootVisualElement.Q<VisualElement>("screenshot-container-2");
        
        cutscenePicture1 = screenshotContainer1.Q<VisualElement>("cutscene-picture");
        cutscenePicture2 = screenshotContainer2.Q<VisualElement>("cutscene-picture");
        
        cutsceneTextContainer1 = cutsceneDocument.rootVisualElement.Q<VisualElement>("text-container-1");
        cutsceneTextContainer2 = cutsceneDocument.rootVisualElement.Q<VisualElement>("text-container-2");
        cutsceneText1 = cutsceneTextContainer1.Q<Label>("cutscene-text");
        cutsceneText2 = cutsceneTextContainer2.Q<Label>("cutscene-text");

        // Initially hide cutscene UI
        rootContainer.style.display = DisplayStyle.None;
        
        // Set initial opacities
        cutscenePicture1.style.opacity = 0;
        cutscenePicture2.style.opacity = 0;
        cutsceneTextContainer1.style.opacity = 0;
        cutsceneTextContainer2.style.opacity = 0;
    }

    void Start()
    {
        // Subscribe to submit input
        if (InputController.Instance != null)
        {
            InputController.Instance.OnUISubmit += OnCutsceneSubmit;
            InputController.Instance.PauseEvent += SkipCutscene;
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.OnUISubmit -= OnCutsceneSubmit;
            InputController.Instance.PauseEvent -= SkipCutscene;
        }
    }

    public void StartCutscene(CutsceneTrigger trigger, CutsceneSequence sequence)
    {
        if(skipRequested){
            EndCutscene();
            return;
        }

        if (isCutsceneActive || sequence == null || sequence.cutsceneEntries.Length == 0)
            return;

        currentTrigger = trigger;
        currentSequence = sequence;
        currentIndex = 0;
        isCutsceneActive = true;

        // Show cutscene UI
        rootContainer.style.display = DisplayStyle.Flex;

        // Start first entry
        ShowCutsceneEntry(currentIndex);
    }

    /// <summary>
    /// Displays a cutscene entry by index
    /// </summary>
    private void ShowCutsceneEntry(int index)
    {
        if(skipRequested){
            EndCutscene();
            return;
        }

        if (index >= currentSequence.cutsceneEntries.Length)
        {
            // Fade out and end cutscene
            if (currentTransition != null)
            {
                StopCoroutine(currentTransition);
            }
            currentTransition = StartCoroutine(FadeOutAndEnd());
            return;
        }

        CutsceneSequence.CutsceneData entry = currentSequence.cutsceneEntries[index];
        
        if (currentTransition != null)
        {
            StopCoroutine(currentTransition);
        }
        
        currentTransition = StartCoroutine(FadeInEntry(entry));
    }

    /// <summary>
    /// Fades in a cutscene entry (image and text)
    /// </summary>
    private IEnumerator FadeInEntry(CutsceneSequence.CutsceneData entry)
    {
        if(skipRequested){
            EndCutscene();
            yield break;
        }
        isTransitioning = true;

        // Determine which slots to use
        VisualElement newPicture = useSlot1 ? cutscenePicture1 : cutscenePicture2;
        VisualElement oldPicture = useSlot1 ? cutscenePicture2 : cutscenePicture1;
        VisualElement newTextContainer = useSlot1 ? cutsceneTextContainer1 : cutsceneTextContainer2;
        VisualElement oldTextContainer = useSlot1 ? cutsceneTextContainer2 : cutsceneTextContainer1;
        Label newText = useSlot1 ? cutsceneText1 : cutsceneText2;

        // Check if the image is the same as the previous one
        bool sameImage = false;
        if (currentIndex > 0 && entry.image != null)
        {
            var previousEntry = currentSequence.cutsceneEntries[currentIndex - 1];
            if (previousEntry.image != null && previousEntry.image.name == entry.image.name)
            {
                sameImage = true;
            }
        }

        // Set new content
        if (entry.image != null && !sameImage)
        {
            newPicture.style.backgroundImage = new StyleBackground(entry.image);
        }
        newText.text = entry.text;

        if (sameImage)
        {
            // Same image - just cross-fade the text
            newTextContainer.style.opacity = 0;
            
            // Keep the current picture visible, don't switch slots for images
            // Copy the image to the new slot so it stays visible
            newPicture.style.backgroundImage = oldPicture.style.backgroundImage;
            newPicture.style.opacity = 1;
            oldPicture.style.opacity = 1;

            // Cross-fade only the text
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;
                
                // Fade in new text
                newTextContainer.style.opacity = Mathf.Lerp(0, 1, t);
                
                // Fade out old text
                oldTextContainer.style.opacity = Mathf.Lerp(1, 0, t);

                yield return null;
            }

            // Ensure final opacity values
            newTextContainer.style.opacity = 1;
            oldTextContainer.style.opacity = 0;
        }
        else
        {
            // Different image - cross-fade both image and text
            
            // Start new elements at 0 opacity
            newPicture.style.opacity = 0;
            newTextContainer.style.opacity = 0;

            // Cross-fade
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeDuration;
                
                // Fade in new elements
                newPicture.style.opacity = Mathf.Lerp(0, 1, t);
                newTextContainer.style.opacity = Mathf.Lerp(0, 1, t);
                
                // Fade out old elements
                oldPicture.style.opacity = Mathf.Lerp(1, 0, t);
                oldTextContainer.style.opacity = Mathf.Lerp(1, 0, t);
                yield return null;
            }

            // Ensure final opacity values
            newPicture.style.opacity = 1;
            newTextContainer.style.opacity = 1;
            oldPicture.style.opacity = 0;
            oldTextContainer.style.opacity = 0;
        }

        // Play audio if available
        if (entry.audioClip != null)
        {
            audioSource.clip = entry.audioClip;
            audioSource.Play();
        }

        // Toggle slot for next transition
        useSlot1 = !useSlot1;

        isTransitioning = false;
        currentTransition = null;
    }

    /// <summary>
    /// Fades out current entry and ends the cutscene
    /// </summary>
    private IEnumerator FadeOutAndEnd()
    {
        isTransitioning = true;

        // Determine which slot is currently visible
        VisualElement currentPicture = useSlot1 ? cutscenePicture2 : cutscenePicture1;
        VisualElement currentTextContainer = useSlot1 ? cutsceneTextContainer2 : cutsceneTextContainer1;

        // Fade out
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            
            currentPicture.style.opacity = Mathf.Lerp(1, 0, t);
            currentTextContainer.style.opacity = Mathf.Lerp(1, 0, t);
            
            yield return null;
        }

        // Ensure final opacity
        currentPicture.style.opacity = 0;
        currentTextContainer.style.opacity = 0;

        isTransitioning = false;
        currentTransition = null;

        // Now end the cutscene
        EndCutscene();
    }

    /// <summary>
    /// Handles cutscene advance input
    /// </summary>
    private void OnCutsceneSubmit()
    {
        if (!isCutsceneActive) return;

        if (isTransitioning)
        {
            // Stop audio if playing
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            
            // Skip transition - show immediately
            if (currentTransition != null)
            {
                StopCoroutine(currentTransition);
                currentTransition = null;
            }

            // Determine which slot is the new one
            VisualElement newPicture = useSlot1 ? cutscenePicture1 : cutscenePicture2;
            VisualElement oldPicture = useSlot1 ? cutscenePicture2 : cutscenePicture1;
            VisualElement newTextContainer = useSlot1 ? cutsceneTextContainer1 : cutsceneTextContainer2;
            VisualElement oldTextContainer = useSlot1 ? cutsceneTextContainer2 : cutsceneTextContainer1;

            newPicture.style.opacity = 1;
            newTextContainer.style.opacity = 1;
            oldPicture.style.opacity = 0;
            oldTextContainer.style.opacity = 0;

            // Toggle slot for next transition
            useSlot1 = !useSlot1;
            
            isTransitioning = false;
        }
        else
        {
            // Stop audio if playing before advancing
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            
            // Advance to next entry
            ++currentIndex;
            ShowCutsceneEntry(currentIndex);
        }
    }

    /// <summary>
    /// Ends the cutscene and cleans up
    /// </summary>
    private void EndCutscene()
    {
        isCutsceneActive = false;
        isTransitioning = false;
        
        // Stop any playing audio
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        // Hide cutscene UI
        rootContainer.style.display = DisplayStyle.None;

        // Invoke callback
        if (currentTrigger != null)
        {
            currentTrigger.CutsceneEnd();
        }

        // Clear references
        currentTrigger = null;
        currentSequence = null;
        currentIndex = 0;
    }

    /// <summary>
    /// Skips the cutscene entirely
    /// </summary>
    public void SkipCutscene(object sender, EventArgs e)
    {
        skipRequested = true;

        // Immediately end the cutscene
        if (currentTransition != null)
        {
            StopCoroutine(currentTransition);
            currentTransition = null;
        }

        EndCutscene();
    }
}
