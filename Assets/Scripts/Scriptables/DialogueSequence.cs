using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Sequence", fileName = "NewDialogue")]
public class DialogueSequence : ScriptableObject
{
    public enum SpeakerSide { Left, Right }

    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(2, 5)]
        public string text = "Dialogue text here...";
        public CharacterData speaker;
        public SpeakerSide speakerSide = SpeakerSide.Left;
        public float displayDuration = 2f; // Optional auto-advance
    }
    
    public DialogueLine[] lines;
}
