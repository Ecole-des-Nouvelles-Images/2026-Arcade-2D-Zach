using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIFollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 worldOffset = new Vector3(-5f, 2.5f, 0f);
    [SerializeField] private Image fillImage;
    [SerializeField] private GameObject[] renders;
    
    private PlayerController targetController;
    public Image FillImage => fillImage;

    private Camera mainCam;
    private RectTransform rectTransform;
    private bool isRendering;

    private void Awake()
    {
        mainCam = Camera.main;
        rectTransform = GetComponent<RectTransform>();
        
        if (target == null) gameObject.SetActive(false);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetController = target.GetComponent<PlayerController>();
        gameObject.SetActive(target != null);
        DeactivateRenders();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 screenPos = mainCam.WorldToScreenPoint(target.position + worldOffset);
        rectTransform.position = screenPos;
        if (targetController.hasBeenHit)
        {
            StartCoroutine(ActivateRenders());
        }
    }

    private void DeactivateRenders()
    {
        foreach (GameObject go in renders)
            go.SetActive(false);
    }

    private IEnumerator ActivateRenders()
    {
        foreach (GameObject go in renders)
            go.SetActive(true);
        yield return new WaitForSeconds(2f);
        DeactivateRenders();
    }
}