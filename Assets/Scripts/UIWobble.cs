using DG.Tweening;
using UnityEngine;

public class UIWobble : MonoBehaviour
{
    public float endSize, time = 0.35f;

    Tween tween;

    private void Update()
    {
        if (gameObject.transform.localScale.x == endSize)
        {
            transform.DOScale(1f, time);
        }
        else if (gameObject.transform.localScale.x == 1f)
        {
            transform.DOScale(endSize, time);
        }
    }    
}
