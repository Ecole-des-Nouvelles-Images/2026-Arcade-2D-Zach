using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class UIPanelController : MonoBehaviour
{
    [SerializeField] private float offsetX = -500f;
    [SerializeField] private float slideDuration = 0.6f;
    [SerializeField] private Selectable defaultSelected;

    private RectTransform panelRect;
    private Vector2 targetPosition;
    private Coroutine selectRoutine;

    private void Awake()
    {
        panelRect = GetComponent<RectTransform>();
        targetPosition = panelRect.anchoredPosition;
    }

    private void OnEnable()
    {
        SlideIn();
        selectRoutine = StartCoroutine(SelectDefaultNextFrame());
    }

    private void OnDisable()
    {
        if (selectRoutine != null)
        {
            StopCoroutine(selectRoutine);
            selectRoutine = null;
        }

        panelRect.DOKill();
    }

    private void SlideIn()
    {
        panelRect.DOKill();
        panelRect.anchoredPosition = new Vector2(targetPosition.x + offsetX, targetPosition.y);

        panelRect.DOAnchorPos(targetPosition, slideDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);
    }

    private IEnumerator SelectDefaultNextFrame()
    {
        yield return null;

        if (EventSystem.current == null || defaultSelected == null)
            yield break;

        if (!defaultSelected.gameObject.activeInHierarchy || !defaultSelected.IsInteractable())
            yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(defaultSelected.gameObject);
    }
}