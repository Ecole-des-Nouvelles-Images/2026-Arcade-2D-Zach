using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Multiplayer.PlayMode;

public class UpdatePlayerProfile : MonoBehaviour
{
    [Header("Profile UI")]
    public TMP_Text nameText;
    public Image profileImage;

    public void UpdateProfile(int playerindex, CharacterData character)
    {
        if (character == null)
        {
            nameText.text = "Choisissez un personnage";
            profileImage.sprite = null;
            return;
        }
        nameText.text = character.characterName;
        profileImage.sprite = character.characterPortrait;
    }
}