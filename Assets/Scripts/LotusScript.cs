using UnityEngine;

public class LotusScript : MonoBehaviour
{
    public bool hasBeenUsed;
    [SerializeField] private float retractTime;
    private float retractTimer;
    private Vector3 originalScale = new Vector3(2, 2, 1);
    [SerializeField] private Vector3 scaleToSwitchTo = new Vector3(0.5f, 0.5f, 0.5f);

    private void Start()
    {
        transform.localScale = originalScale;
        retractTimer = retractTime;
    }
    private void Update()
    {
        if (hasBeenUsed && retractTimer > 0)
        {
            retractTimer -= Time.deltaTime;
            transform.localScale = scaleToSwitchTo;
        }
        if (hasBeenUsed && retractTimer <= 0)
        {
            hasBeenUsed = false;
            retractTimer = retractTime;
            transform.localScale = originalScale;
        }
    }
}
