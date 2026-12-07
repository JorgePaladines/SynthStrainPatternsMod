using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// DESIGN PATTERN: Singleton
/// This class uses a singleton pattern to ensure only one DialogueController instance exists and can be accessed globally.
/// It manages the dialogue system, including displaying dialogue lines, handling speaker portraits and names, and
/// controlling the flow of dialogue sequences.
/// </summary>
public class DialogueController : MonoBehaviour
{
    private static DialogueController instance;
    public static DialogueController Instance => instance;
    private DialogueTrigger currentDialogueTrigger;

    private UIDocument dialogueUIDocument;
    private VisualElement dialogueRoot;
    private VisualElement screenDimmer;
    private VisualElement dialogueContainer;
    private Label dialogueText;
    private Label speakerNameLabel;
    private VisualElement leftPortrait;
    private VisualElement rightPortrait;

    private DialogueSequence currentDialogue;
    private int currentLineIndex = 0;
    private bool isDialogueActive = false;
    private bool isTyping = false;

    public Action OnDialogueStart;
    public Action OnDialogueEnd;

    private void Awake()
    {
        // Make this a singleton
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        dialogueUIDocument = GetComponent<UIDocument>();

        dialogueRoot = dialogueUIDocument.rootVisualElement;
        screenDimmer = dialogueRoot.Q<VisualElement>("screen-dimmer");
        dialogueContainer = dialogueRoot.Q<VisualElement>("dialogue-container");
        dialogueText = dialogueRoot.Q<Label>("dialogue-text");
        speakerNameLabel = dialogueRoot.Q<Label>("character-name");
        leftPortrait = dialogueRoot.Q<VisualElement>("left-portrait");
        rightPortrait = dialogueRoot.Q<VisualElement>("right-portrait");

        // Initially hide dialogue UI
        screenDimmer.style.display = DisplayStyle.None;
        dialogueContainer.style.display = DisplayStyle.None;

        // Subscribe to interact input
        if (InputController.Instance != null)
        {
            InputController.Instance.SubmitEvent += OnDialogueAction;
        }
    }

    /// <summary>
    /// Cleans up event subscriptions on destroy
    /// </summary>
    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.SubmitEvent -= OnDialogueAction;
        }
    }

    /// <summary>
    /// Starts a dialogue sequence with the given dialogue trigger and dialogue data
    /// </summary>
    /// <param name="dialogueTrigger">The trigger that initiated the dialogue</param>
    /// <param name="dialogue">The dialogue sequence to display</param>
    public void StartDialogue(DialogueTrigger dialogueTrigger, DialogueSequence dialogue)
    {
        if (isDialogueActive) return;

        currentDialogueTrigger = dialogueTrigger;
        leftPortrait.style.backgroundImage = new StyleBackground();
        rightPortrait.style.backgroundImage = new StyleBackground();

        currentDialogue = dialogue;
        currentLineIndex = 0;

        screenDimmer.style.display = DisplayStyle.Flex;
        screenDimmer.AddToClassList("visible");
        StartCoroutine(StartDialogueCoroutine(dialogue));
    }

    /// <summary>
    /// Coroutine to start dialogue after a brief delay
    /// </summary>
    private IEnumerator StartDialogueCoroutine(DialogueSequence dialogue)
    {
        yield return new WaitForSeconds(0.25f); // Small delay to ensure UI is ready
        dialogueContainer.style.display = DisplayStyle.Flex;
        isDialogueActive = true;
        StartDialogue(null, dialogue);
        DisplayLine(currentLineIndex);
    }

    /// <summary>
    /// Displays the dialogue line at the specified index
    /// </summary>
    private void DisplayLine(int index)
    {
        if (index >= currentDialogue.lines.Length)
        {
            EndDialogue();
            return;
        }

        var line = currentDialogue.lines[index];
        CharacterData characterData = line.speaker;
        var speakerSide = line.speakerSide;
        speakerNameLabel.text = characterData.characterName; // Set speaker name

        // Set name color
        if (characterData.nameColor != null)
            speakerNameLabel.style.color = characterData.nameColor;

        if (speakerSide == DialogueSequence.SpeakerSide.Left)
        {
            // Highlight active speaker
            if (characterData.portrait != null)
            {
                leftPortrait.style.backgroundImage = new StyleBackground(characterData.portrait);
                leftPortrait.RemoveFromClassList("dimmer");
                rightPortrait.AddToClassList("dimmer");
            }
        }
        else
        {
            // Highlight active speaker
            if (characterData.portrait != null)
            {
                rightPortrait.style.backgroundImage = new StyleBackground(characterData.portrait);
                leftPortrait.AddToClassList("dimmer");
                rightPortrait.RemoveFromClassList("dimmer");
            }
        }

        // Type out text
        StartCoroutine(TypeText(line.text));
    }

    /// <summary>
    /// Types out the dialogue text letter by letter
    /// </summary>
    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.03f); // Typing speed
        }

        isTyping = false;
    }

    /// <summary>
    /// Handles dialogue actions such as advancing lines or skipping typing
    /// </summary>
    private void OnDialogueAction(object sender, EventArgs e)
    {
        if (!isDialogueActive) return;

        if (isTyping)
        {
            // Skip typing animation
            StopAllCoroutines();
            dialogueText.text = currentDialogue.lines[currentLineIndex].text;
            isTyping = false;
        }
        else
        {
            // Advance to next line
            ++currentLineIndex;
            DisplayLine(currentLineIndex);
        }
    }

    /// <summary>
    /// Ends the current dialogue sequence and resets the UI
    /// </summary>
    private void EndDialogue()
    {
        isDialogueActive = false;
        dialogueContainer.style.display = DisplayStyle.None;
        screenDimmer.RemoveFromClassList("visible");
        StartCoroutine(ReLightScreen());
        OnDialogueEnd?.Invoke();
        currentDialogue = null;
        currentLineIndex = 0;
    }

    /// <summary>
    /// Coroutine to re-light the screen after dialogue ends
    /// </summary>
    private IEnumerator ReLightScreen()
    {
        yield return new WaitForSeconds(0.25f); // Wait for dimmer animation
        screenDimmer.style.display = DisplayStyle.None;
        currentDialogueTrigger.DialogueEnd();
        currentDialogueTrigger = null; // Clear reference to current dialogue trigger
    }
}
