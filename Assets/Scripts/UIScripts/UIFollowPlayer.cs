using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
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
    private float renderTimer;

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
        if (targetController.hasBeenHit && !isRendering)
        {
            ActivateRenders();
        }
        else if (targetController.hasBeenHit && isRendering)
        {
            renderTimer = 2f;
        }

        if (isRendering && renderTimer >= 0f)
        {
            renderTimer -= Time.deltaTime;
        }
        else if (isRendering && renderTimer <= 0f)
        {
            DeactivateRenders();
        }
    }

    private void DeactivateRenders()
    {
        isRendering = false;
        foreach (GameObject go in renders)
            go.SetActive(false);
    }

    private void ActivateRenders()
    {
        isRendering = true;
        foreach (GameObject go in renders)
            go.SetActive(true);
        renderTimer = 2f;
    }
}