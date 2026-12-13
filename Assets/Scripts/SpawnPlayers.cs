using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnPlayers : MonoBehaviour
{
    public Transform[] spawnPoints;

    private void Start()
    {
        PlayerInputManager manager = FindAnyObjectByType<PlayerInputManager>();
        if (manager == null) return;

        manager.DisableJoining();
        manager.joinBehavior = PlayerJoinBehavior.JoinPlayersManually;

        for (int i = 0; i < 2; i++)
        {
            if (CharacterSelectManager.Picked[i] == null) continue;

            manager.playerPrefab = CharacterSelectManager.Picked[i].characterPrefab;
            PlayerInput input = manager.JoinPlayer(i, -1, null, CharacterSelectManager.Devices[i]);

            if (input != null && spawnPoints != null && i < spawnPoints.Length && spawnPoints[i] != null)
            {
                input.transform.position = spawnPoints[i].position;
            }
        }
    }
}