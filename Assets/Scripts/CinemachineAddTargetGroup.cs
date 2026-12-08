using UnityEngine;
using Unity.Cinemachine;

public class CinemachineAddTargetGroup : MonoBehaviour
{
    public CinemachineTargetGroup targetGroup;
    public GameObject[] targets;

    public void Awake()
    {
        targetGroup = FindAnyObjectByType<CinemachineTargetGroup>();
    }

    public void OnPlayerJoined()
    {
        targets = GameObject.FindGameObjectsWithTag("Player");
        AddTarget(targets);
    }

    public void AddTarget(GameObject[] targets)
    {
        foreach (GameObject g in targets)
        {
            targetGroup.AddMember(g.transform, 1, 3);
        }
    }
}
