using UnityEngine;

[CreateAssetMenu(menuName = "Cutscene/Cutscene Sequence", fileName = "NewCutsceneSequence")]
public class CutsceneSequence : ScriptableObject
{
    [System.Serializable]
    public class CutsceneData
    {
        [TextArea(2, 5)]
        public string text = "Dialogue text here...";
        public Sprite image;
        public AudioClip audioClip;
    }

    public CutsceneData[] cutsceneEntries;
}
