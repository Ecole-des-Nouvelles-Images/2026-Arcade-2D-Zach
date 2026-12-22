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

        if (EventSystem.current == null)
            yield break;

        Selectable target = defaultSelected;

        // if defaultSelected is uninteractable, find the first available selectable thing in this panel
        if (target == null || !target.gameObject.activeInHierarchy || !target.IsInteractable())
        {
            target = null;
            foreach (Selectable s in GetComponentsInChildren<Selectable>())
            {
                if (s.gameObject.activeInHierarchy && s.IsInteractable())
                {
                    target = s;
                    break;
                }
            }
        }

        if (target == null)
            yield break;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target.gameObject);
    }
}