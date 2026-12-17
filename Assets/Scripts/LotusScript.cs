using System;
using UnityEngine;

public class LotusScript : MonoBehaviour
{
    public bool isUsed = false;
    [SerializeField] private float retractTime;
    private float retractTimer;
    private Vector3 originalScale = new Vector3(2, 2, 1);
    [SerializeField] private Vector3 scaleToSwitchTo = new Vector3(0.5f, 0.5f, 0.5f);
    private bool hasBeenUsed;
    private ParticleSystem particles;

    private void Awake()
    {
        particles = GetComponentInChildren<ParticleSystem>();
    }

    private void Start()
    {
        transform.localScale = originalScale;
        retractTimer = retractTime;
    }
    private void Update()
    {
        if (isUsed && retractTimer > 0)
        {
            retractTimer -= Time.deltaTime;
            transform.localScale = scaleToSwitchTo;
        }
        if (isUsed && retractTimer <= 0)
        {
            isUsed = false;
            retractTimer = retractTime;
            transform.localScale = originalScale;
        }

        if (isUsed ^ hasBeenUsed)
        {
            particles.Play();
        }
    }

    private void LateUpdate()
    {
        hasBeenUsed = isUsed;
    }
}
