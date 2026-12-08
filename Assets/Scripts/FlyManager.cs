using System;
using UnityEngine;
using UnityEngine.Splines;
using Random = UnityEngine.Random;

public class FlyManager : MonoBehaviour
{
    private Vector3 _currentPosition;
    private Vector3 _lastPosition;
    private SpriteRenderer _spriteRenderer;
    private SplineAnimate _splineAnimate;
    [SerializeField] private bool _flyIsResting;
    [SerializeField] private float _flyRestCooldown;
    [SerializeField] private float _flyRestDuration;
    [SerializeField] private SplineContainer[]  _splineList;
    [SerializeField] private SplineContainer _currentSpline;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentSpline = _splineList[Random.Range(0, _splineList.Length)];
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _splineAnimate = GetComponent<SplineAnimate>();
        StartFlight(_currentSpline);
    }

    // Update is called once per frame
    void Update()
    {
        _currentPosition = transform.position;
        if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_flyIsResting && _flyRestCooldown > 0) _flyRestCooldown -= Time.deltaTime;
        else if(_flyIsResting &&  _flyRestCooldown <= 0)
        {
            _flyIsResting = false;
            _currentSpline = _splineList[Random.Range(0, _splineList.Length)];
            StartFlight(_currentSpline);
        }
        _lastPosition = _currentPosition;

    }
    private void StartFlight(SplineContainer spline)
    {
        _splineAnimate.Restart(false);
        _splineAnimate.Container = spline;
        _splineAnimate.Play();
    }

    private void OnTriggerEnter2D (Collider2D other)
    {
        Debug.Log("Contact with : "  + other.gameObject.tag);
        if (other.gameObject.CompareTag("FlyRestingPoint"))
        {
            _flyIsResting = true;
            _flyRestCooldown = _flyRestDuration;
        }
    }
}
