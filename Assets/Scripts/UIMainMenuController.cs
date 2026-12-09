using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIMainMenuController : MonoBehaviour
{
    public RectTransform[] buttons;
    public Selectable defaultButton;
    public float slideDuration = 0.6f;
    public float delayBetweenButtons = 0.2f;

    private Vector2[] startPositions;
    private Coroutine selectRoutine;

    private void Awake()
    {
        startPositions = new Vector2[buttons.Length];
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null)
                startPositions[i] = buttons[i].anchoredPosition;
        }
    }

    private void OnEnable()
    {
        SlideInButtons();
        selectRoutine = StartCoroutine(SelectDefaultNextFrame());
    }

    private void OnDisable()
    {
        if (selectRoutine != null)
        {
            StopCoroutine(selectRoutine);
            selectRoutine = null;
        }

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null)
                buttons[i].DOKill();
        }
    }

    private void SlideInButtons()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            RectTransform button = buttons[i];
            if (button == null) continue;

            button.DOKill();

            Vector2 targetPosition = startPositions[i];
            button.anchoredPosition = new Vector2(-500f, targetPosition.y);

            button.DOAnchorPos(targetPosition, slideDuration)
                .SetEase(Ease.OutBack)
                .SetDelay(i * delayBetweenButtons)
                .SetUpdate(true);
        }
    }

    private IEnumerator SelectDefaultNextFrame()
    {
        yield return null;

        if (EventSystem.current == null || defaultButton == null)
        {
            yield break;
        }

        if (!defaultButton.gameObject.activeInHierarchy || !defaultButton.IsInteractable())
        {
            yield break;
        }

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(defaultButton.gameObject);
    }
}
