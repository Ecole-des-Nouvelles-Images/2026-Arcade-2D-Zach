using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterSelectManager : MonoBehaviour
{
    public GameObject menuPlayerPrefab;
    public CharacterData[] characters;
    public string sceneToLoad;

    public GameObject charactersPanel;
    public GameObject confirmPanel;

    public GameObject playerOneTurn;
    public GameObject playerOneWait;
    
    public GameObject playerTwoTurn;
    public GameObject playerTwoWait;
    
    [SerializeField] private TMP_Text[] nameText = new TMP_Text[2];
    [SerializeField] private Image[] profileImage = new Image[2];
    
    // stores the selected characters and input devices for both players. static so the data persists when changing scenes 🚀🚀🚀🚀🚀
    public static CharacterData[] Picked = new CharacterData[2];
    public static InputDevice[] Devices = new InputDevice[2];

    private readonly int[] index = { -1, -1 };
    private readonly bool[] locked = new bool[2];

    public int ActivePlayer => !locked[0] ? 0 : 1; // returns the first player who hasn't confirmed their selection 🚀🚀🚀🚀🚀
    public int GetSelection(int player) => index[player]; // returns the currently selected character index for a player 🚀🚀🚀🚀🚀

    private void Start()
    {
        // reset stored selections and input devices when entering the menu 🚀🚀🚀🚀🚀
        Devices = new InputDevice[2];
        Picked = new CharacterData[2];

        int i = 0;
        foreach (Gamepad g in Gamepad.all) // automatically assign available gamepads to the first two players 🚀🚀🚀🚀🚀
        {
            if (i >= 2) break;
            PlayerInput.Instantiate(menuPlayerPrefab, i++, "Gamepad", -1, g);
        }

        if (i < 2 && Keyboard.current != null) // if fewer than two gamepads are connected, use the keyboard for another player 🚀🚀🚀🚀🚀
            PlayerInput.Instantiate(menuPlayerPrefab, i, "Keyboard&Mouse", -1, Keyboard.current);
    }
    
    private void Update()
    {
        Debug.Log(ActivePlayer);
        if (ActivePlayer == 0)
        {
            playerOneTurn.SetActive(true);
            playerOneWait.SetActive(false);
            playerTwoTurn.SetActive(false);
            playerTwoWait.SetActive(true);
        }
        else if (ActivePlayer == 1)
        {
            playerOneTurn.SetActive(false);
            playerOneWait.SetActive(true);
            playerTwoTurn.SetActive(true);
            playerTwoWait.SetActive(false);
        }
        
        if (GetSelection(ActivePlayer) < 0) return;
        UpdateProfile(ActivePlayer, characters[GetSelection(ActivePlayer)]);
    }

    // selects a character for whichever player is currently active 🚀🚀🚀🚀🚀
    public void SelectCurrent(int character)
    {
        Select(ActivePlayer, character);
        Debug.Log("CharacterSelectManager.SelectCurrent: " + character);
    }

    // confirms the selection of whichever player is currently active 🚀🚀🚀🚀🚀
    public void ConfirmCurrent() => Confirm(ActivePlayer);

    public void CancelCurrent()
    {
        if (locked[1]) Cancel(1);
        else if (locked[0]) Cancel(0); // prioritizes cancelling the second player's confirmation. if they aren't locked, allows the first player to cancel instead 🚀🚀🚀🚀🚀
        confirmPanel.SetActive(false);
        charactersPanel.SetActive(true);
    }

    public void Select(int player, int character)
    {
        if (character < 0 || character >= characters.Length) return; // ignore invalid character index 🚀🚀🚀🚀🚀
        // if (locked[player] || character == index[1 - player]) return; // prevent changing a confirmed selection or selecting the other player's character 🚀🚀🚀🚀🚀
        index[player] = character;
        confirmPanel.SetActive(true);
        charactersPanel.SetActive(false);
    }

    public void Confirm(int player)
    {
        // a player cannot confirm without selecting a character or if both players have selected the same character 🚀🚀🚀🚀🚀
        locked[player] = true;

        if (locked[0] && locked[1])
        {
            
        } // start the game once both players have confirmed 🚀🚀🚀🚀🚀
        confirmPanel.SetActive(false);
        charactersPanel.SetActive(true);
    }


    public void Cancel(int player)
    {
        confirmPanel.SetActive(false);
        charactersPanel.SetActive(true);
        //locked[player] = false; // unlocks player's selection so they can choose another character 🚀🚀🚀🚀🚀
    } 

    private void StartGame()
    {
        foreach (PlayerInput input in PlayerInput.all) // save the input device assigned to each player before changing scenes 🚀🚀🚀🚀🚀
            if (input.playerIndex >= 0 && input.playerIndex < 2)
                Devices[input.playerIndex] = input.devices.Count > 0 ? input.devices[0] : null;

        for (int i = 0; i < 2; i++) 
            Picked[i] = characters[index[i]]; // store the selected CharacterData (character prefab) for each player 🚀🚀🚀🚀🚀

        
        SceneManager.LoadScene(sceneToLoad);
    }
    public void UpdateProfile(int activeplayer, CharacterData character)
    {
        /*if (character == null)
        {
            nameText[activeplayer].text = "Choisissez un personnage";
            profileImage[activeplayer].sprite = null;
            return;
        }*/
        nameText[activeplayer].text = character.characterName;
        profileImage[activeplayer].sprite = character.characterPortrait;
    }
}