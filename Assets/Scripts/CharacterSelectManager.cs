using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : MonoBehaviour
{
    public GameObject menuPlayerPrefab;
    public CharacterData[] characters;
    public string sceneToLoad;

    public static CharacterData[] Picked = new CharacterData[2];
    public static InputDevice[] Devices = new InputDevice[2];

    private readonly int[] index = { -1, -1 };
    private readonly bool[] locked = new bool[2];

    public int ActivePlayer => !locked[0] ? 0 : 1;
    public int GetSelection(int player) => index[player];

    private void Start()
    {
        Devices = new InputDevice[2];
        Picked = new CharacterData[2];

        int i = 0;
        foreach (Gamepad g in Gamepad.all)
        {
            if (i >= 2) break;
            PlayerInput.Instantiate(menuPlayerPrefab, i++, "Gamepad", -1, g);
        }

        if (i < 2 && Keyboard.current != null)
            PlayerInput.Instantiate(menuPlayerPrefab, i, "Keyboard&Mouse", -1, Keyboard.current);
    }

    public void SelectCurrent(int character) => Select(ActivePlayer, character);
    public void ConfirmCurrent() => Confirm(ActivePlayer);

    public void CancelCurrent()
    {
        if (locked[1]) Cancel(1);
        else if (locked[0]) Cancel(0);
    }

    public void Select(int player, int character)
    {
        if (character < 0 || character >= characters.Length) return;
        if (locked[player] || character == index[1 - player]) return;
        index[player] = character;
    }

    public void Confirm(int player)
    {
        if (index[player] < 0 || index[player] == index[1 - player]) return;
        locked[player] = true;
        if (locked[0] && locked[1]) StartGame();
    }

    public void Cancel(int player) => locked[player] = false;

    private void StartGame()
    {
        foreach (PlayerInput input in PlayerInput.all)
            if (input.playerIndex >= 0 && input.playerIndex < 2)
                Devices[input.playerIndex] = input.devices.Count > 0 ? input.devices[0] : null;

        for (int i = 0; i < 2; i++)
            Picked[i] = characters[index[i]];

        SceneManager.LoadScene(sceneToLoad);
    }
}