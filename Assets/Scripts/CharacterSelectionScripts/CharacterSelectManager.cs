using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CharacterSelectManager : MonoBehaviour
{
    [Header("Character Information")]
    public GameObject menuPlayerPrefab;
    public CharacterData[] characters;

    [Header("Scene To Load")]
    public string sceneToLoad;
    public GameObject charactersPanel;
    public GameObject confirmPanel;

    [Header("Player One")]
    public GameObject playerOneTurn;
    public GameObject playerOneWait;
    public GameObject playerOneReady;

    [Header("Player Two")]
    public GameObject playerTwoTurn;
    public GameObject playerTwoWait;
    public GameObject playerTwoReady;

    [SerializeField] private Selectable defaultSelected;

    [Header("Timer Before Start Infos")]
    [SerializeField] private float timerBeforeStart;
    private float currentTimer;
    [SerializeField] private TMP_Text textTimerBeforeStart;
    [SerializeField] private GameObject panelTimerBeforeStart;
    private bool TimerOn;

    public List<PlayerInput> playerInputTaGrandMere;
    [SerializeField] private InputSystemUIInputModule uiInputModule;
    private InputActionAsset defaultUIActions;
    [SerializeField] private GameObject invisiblePanel;
    [SerializeField] private Button[] buttons;
    [SerializeField] private TMP_Text[] nameText = new TMP_Text[2];
    [SerializeField] private Image[] profileImage = new Image[2];

    // stores the selected characters and input devices for both players. static so the data persists when changing scenes 🚀🚀🚀🚀🚀
    public static CharacterData[] Picked = new CharacterData[2];
    public static InputDevice[] Devices = new InputDevice[2];

    private readonly int[] index = { -1, -1 };
    private readonly bool[] locked = new bool[2];

    public int ActivePlayer => !locked[0] ? 0 : 1; // returns the first player who hasn't confirmed their selection 🚀🚀🚀🚀🚀
    public int InactivePlayer => locked[0] ? 0 : 1;
    public int GetSelection(int player) => index[player]; // returns the currently selected character index for a player 🚀🚀🚀🚀

    private void Start()
    {
        // reset stored selections and input devices when entering the menu 🚀🚀🚀🚀🚀🚀🚀🚀
        Devices = new InputDevice[2];
        Picked = new CharacterData[2];

        int i = 0;
        foreach (Gamepad g in Gamepad.all) // automatically assign available gamepads to the first two players 🚀🚀🚀🚀🚀🚀
        {
            if (i >= 2) break;
            PlayerInput.Instantiate(menuPlayerPrefab, i++, "Gamepad", -1, g);
        }

        if (i < 2 && Keyboard.current != null) // if fewer than two gamepads are connected, use the keyboard for another player 🚀🚀
            PlayerInput.Instantiate(menuPlayerPrefab, i, "Keyboard&Mouse", -1, Keyboard.current);

        // set up inputs
        playerInputTaGrandMere.Clear();
        foreach (PlayerInput input in PlayerInput.all)
        {
            if (playerInputTaGrandMere.Count >= 2 || playerInputTaGrandMere.Contains(input)) continue;
            playerInputTaGrandMere.Add(input);
        }

        // set up timer
        currentTimer = timerBeforeStart;

        if (uiInputModule != null) defaultUIActions = uiInputModule.actionsAsset;

        
        // disables the 5th and 6th button depending on if Frog.PNG and Zebi la Nouille are unlocked
        buttons[4].interactable = SaveData.instance.IsFrogPNGUnlocked();
        buttons[5].interactable = SaveData.instance.IsZebiLaNouilleUnlocked();
    }

    private void Update()
    {
        //Debug.Log(InactivePlayer);
        //Debug.Log(ActivePlayer);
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

        if (GetSelection(ActivePlayer) >= 0)
        {
            UpdateProfile(ActivePlayer, characters[GetSelection(ActivePlayer)]);
        }

        if (TimerOn)
        {
            if (currentTimer > 0)
            {
                currentTimer -= Time.deltaTime;
                textTimerBeforeStart.text = Mathf.CeilToInt(Mathf.Max(0f, currentTimer)).ToString();
                Debug.Log("timerBeforeStart: " + currentTimer.ToString("F"));
            }
            else
            {
                TimerOn = false;
                StartGame();
                SceneManager.LoadScene(sceneToLoad);
            }
        }

        bool allReady = locked[0] && locked[1];

        foreach (PlayerInput input in playerInputTaGrandMere)
        {
            if (allReady || input.playerIndex == ActivePlayer)
            {
                if (!input.inputIsActive)
                {
                    input.ActivateInput();
                    Debug.Log("trying to activate input for " + input.playerIndex);
                }
            }
            else
            {
                if (input.inputIsActive) input.DeactivateInput();
            }
        }

        if (uiInputModule != null && playerInputTaGrandMere.Count > 0)
        {
            if (allReady)
            {
                uiInputModule.actionsAsset = defaultUIActions;
            }
            else if (ActivePlayer < playerInputTaGrandMere.Count)
            {
                uiInputModule.actionsAsset = playerInputTaGrandMere[ActivePlayer].actions;
            }
        }
    }

    // selects a character for whichever player is currently active 🚀🚀🚀🚀🚀🚀
    public void SelectCurrent(int character)
    {
        Select(ActivePlayer, character);
        //Debug.Log("CharacterSelectManager.SelectCurrent: " + character);
    }

    // confirms the selection of whichever player is currently active 🚀🚀🚀🚀
    public void ConfirmCurrent() => Confirm(ActivePlayer);

    public void CancelCurrent()
    {
        if (confirmPanel.activeSelf)
        {
            confirmPanel.SetActive(false);
            charactersPanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelected.gameObject);
            return;
        }

        Debug.Log("Cancel Current");
        foreach (Button button in buttons) button.interactable = true;
        buttons[4].interactable = SaveData.instance.IsFrogPNGUnlocked();
        buttons[5].interactable = SaveData.instance.IsZebiLaNouilleUnlocked();
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(defaultSelected.gameObject);
        invisiblePanel.SetActive(false);

        if (locked[1]) Cancel(1);
        else Cancel(0);

        confirmPanel.SetActive(false);
        panelTimerBeforeStart.SetActive(false);
        charactersPanel.SetActive(true);
    }
    
    public void Select(int player, int character)
    {
        if (character < 0 || character >= characters.Length) return;
        if (!IsCharacterUnlocked(character)) return;

        index[player] = character;
        confirmPanel.SetActive(true);
        charactersPanel.SetActive(false);
    }

    public void Confirm(int player)
    {
        // a player cannot confirm without selecting a character or if both players have selected the same character 🚀🚀🚀
        
        if (index[player] < 0) return;
        int otherPlayer = 1 - player;
        if (locked[otherPlayer] && index[otherPlayer] == index[player]) return;
        
        locked[player] = true;
        buttons[index[player]].interactable = false;
        if (locked[0])
        {
            playerOneReady.SetActive(true);
        }
        if (locked[1])
        {
            playerTwoReady.SetActive(true);
        }

        // start the game once both players have confirmed 🚀🚀🚀🚀🚀🚀
        if (locked[0] && locked[1])
        {
            panelTimerBeforeStart.SetActive(true);
            foreach (Button button in buttons) button.interactable = false;
            invisiblePanel.SetActive(true);

            // start timer
            currentTimer = timerBeforeStart;
            TimerOn = true;
        }
        else if (!(locked[0] && locked[1]))
        {
            // stop timer
            TimerOn = false;
        }

        confirmPanel.SetActive(false);
        charactersPanel.SetActive(true);
    }

    public void Cancel(int player)
    {
        locked[player] = false;
        if (index[player] >= 0 && IsCharacterUnlocked(index[player]))
            buttons[index[player]].interactable = true;
        confirmPanel.SetActive(false);
        charactersPanel.SetActive(true);
        TimerOn = false;
        playerOneReady.SetActive(locked[0]);
        playerTwoReady.SetActive(locked[1]);
        //locked[player] = false; // unlocks player's selection so they can choose another character 🚀🚀🚀🚀🚀
    }

    private void StartGame()
    {
        foreach (PlayerInput input in PlayerInput.all) // save the input device assigned to each player before changing scenes 🚀🚀🚀🚀🚀🚀
            if (input.playerIndex >= 0 && input.playerIndex < 2)
                Devices[input.playerIndex] = input.devices.Count > 0 ? input.devices[0] : null;

        for (int i = 0; i < 2; i++)
            Picked[i] = characters[index[i]]; // store the selected CharacterData (character prefab) for each player 🚀🚀🚀
    }

    public void UpdateProfile(int activeplayer, CharacterData character)
    {
        nameText[activeplayer].text = character.characterName;
        profileImage[activeplayer].sprite = character.characterPortrait;
    }

    public void InvisibleButton()
    {
        // cancel timer
        if (TimerOn)
        {
            Debug.Log("Cancel");
            Cancel(1);
            Cancel(0);
            foreach (Button button in buttons) button.interactable = true;
            buttons[4].interactable = SaveData.instance.IsFrogPNGUnlocked();
            buttons[5].interactable = SaveData.instance.IsZebiLaNouilleUnlocked();
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelected.gameObject);
            invisiblePanel.SetActive(false);
            panelTimerBeforeStart.SetActive(false);
            currentTimer = timerBeforeStart;
            TimerOn = false;
        }

    }

    private bool IsCharacterUnlocked(int character)
    {
        if (character == 4) return SaveData.instance.IsFrogPNGUnlocked();
        if (character == 5) return SaveData.instance.IsZebiLaNouilleUnlocked();
        return true;
    }
}