using UnityEngine;
using UnityEngine.UI;

public class UIFollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.5f, 0f);
    
    [SerializeField] private Image fillImage; 
    public Image FillImage => fillImage;

    private Camera mainCam;
    private RectTransform rectTransform;

    private void Awake()
    {
        mainCam = Camera.main;
        rectTransform = GetComponent<RectTransform>();
        
        if (target == null) gameObject.SetActive(false);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        gameObject.SetActive(target != null);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 screenPos = mainCam.WorldToScreenPoint(target.position + worldOffset);
        rectTransform.position = screenPos;
    }
}