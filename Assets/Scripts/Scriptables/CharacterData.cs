using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Character", fileName = "NewCharacter")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public Sprite portrait;
    public Color nameColor;
}
