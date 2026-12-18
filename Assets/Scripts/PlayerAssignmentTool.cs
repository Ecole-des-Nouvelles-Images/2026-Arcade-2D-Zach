using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;


public class PlayerAssignmentTool : MonoBehaviour
{
    public CinemachineTargetGroup targetGroup;
    public GameObject[] cinemachineTargets;
    [SerializeField] private Transform[] playerSpawnPoints = new Transform[2];
    [SerializeField] private UIFollowPlayer[] playerStunBars;

    public void Awake()
    {
        targetGroup = FindAnyObjectByType<CinemachineTargetGroup>();
    }

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        cinemachineTargets = GameObject.FindGameObjectsWithTag("Player");
        AddTarget(cinemachineTargets);
        int index = playerInput.playerIndex;

        playerInput.transform.position = playerSpawnPoints[index].position;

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

    public void AddTarget(GameObject[] targets)
    {
        if (targetGroup == null) return;
        foreach (GameObject g in targets)
        {
            targetGroup.RemoveMember(g.transform);
            targetGroup.AddMember(g.transform, 1, 3);
        }
        
    }
    public void OnPlayerLeft(PlayerInput playerInput)
    {
        int index = playerInput.playerIndex;

        if (targetGroup != null) targetGroup.RemoveMember(playerInput.transform);
        if (index >= 0 && index < playerStunBars.Length)
        {
            playerStunBars[index].SetTarget(null);
        }
    }
}
