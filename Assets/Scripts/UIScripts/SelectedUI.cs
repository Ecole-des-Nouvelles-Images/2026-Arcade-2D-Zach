using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectedUI : MonoBehaviour
{
    public float endSize = 1.08f, time = 0.35f;
    bool wereChosen;
    Tween tween;

    void Update()
    {
        bool isChosen = EventSystem.current.currentSelectedGameObject == gameObject;

        if (isChosen == wereChosen)
        {
            return;
        }
        
        wereChosen = isChosen;

        tween?.Kill();
        tween = isChosen
            ? DOTween.Sequence()
                .Append(transform.DOScale(endSize, time))
                .Append(transform.DOScale(1f, time))
                .SetLoops(-1).SetUpdate(true)
            : transform.DOScale(1f, 0.15f).SetUpdate(true);
    }

    void OnDisable()
    {
        wereChosen = false;
        tween?.Kill();
        transform.localScale = Vector3.one;
    }
}