using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Character", menuName = "Game/Character")]
public class CharacterData : ScriptableObject
{
    [Header("Character Information")]
    public string characterName;

    public Sprite characterPortrait;

    [Header("Character Prefab")]
    public GameObject characterPrefab;
}