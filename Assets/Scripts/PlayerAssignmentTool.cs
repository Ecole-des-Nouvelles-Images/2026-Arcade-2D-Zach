using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class PlayerAssignmentTool : MonoBehaviour
{
    public CinemachineTargetGroup targetGroup;
    public static List<GameObject> players = new List<GameObject>();
    [SerializeField] private UIFollowPlayer[] playerStunBars;

    public void Awake()
    {
        targetGroup = FindAnyObjectByType<CinemachineTargetGroup>();
        players.Clear();
    }

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        if (!players.Contains(playerInput.gameObject))
        {
            players.Add(playerInput.gameObject);
        }

        AddTarget(players);
        int index = playerInput.playerIndex;

        if (index >= 0 && index < playerStunBars.Length)
        {
            UIFollowPlayer assignedBar = playerStunBars[index];
            assignedBar.SetTarget(playerInput.transform);

            if (playerInput.TryGetComponent(out PlayerController player))
            {
                player.AssignStunBar(assignedBar);
            }
        }
    }

    public void AddTarget(List<GameObject> targets)
    {
        if (targetGroup == null) return;
        foreach (GameObject g in targets)
        {
            targetGroup.RemoveMember(g.transform);
            targetGroup.AddMember(g.transform, 1, 1.5f);
        }
    }

    public void OnPlayerLeft(PlayerInput playerInput)
    {
        players.Remove(playerInput.gameObject);
        int index = playerInput.playerIndex;

        if (targetGroup != null) targetGroup.RemoveMember(playerInput.transform);
        if (index >= 0 && index < playerStunBars.Length)
        {
            playerStunBars[index].SetTarget(null);
        }
    }

    private void OnDestroy()
    {
        players.Clear();
    }
}