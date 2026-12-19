using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using Random = UnityEngine.Random;

public class FlyManager : MonoBehaviour
{
    private Rigidbody2D rb;
    private FlyScript flyScript;
    private bool isGrabbed;
    private Vector3 _currentPosition;
    private Vector3 _lastPosition;
    private SpriteRenderer _spriteRenderer;
    private SplineAnimate _splineAnimate;
    [SerializeField] private float _contactCooldown;
    [SerializeField] private bool _onRestingPoint;
    [SerializeField] private bool _flyIsResting;
    [SerializeField] private float _flyRestCooldown;
    [SerializeField] private float _flyRestDuration;
    [SerializeField] private List<SplineContainer>  _splineList;
    [SerializeField] private SplineContainer _currentSpline;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        flyScript = GetComponent<FlyScript>();
    }
    
    void Start()
    {
        //_currentSpline = _splineList[Random.Range(0, _splineList.Count)];
        
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _splineAnimate = GetComponent<SplineAnimate>();
        
        //StartFlight(_currentSpline);
        
        _currentPosition = transform.position;
        _lastPosition = transform.position;
    }

    void Update()
    {
        if (flyScript != null && flyScript.IsChewing) return;
        _currentPosition = transform.position;
        if (_contactCooldown > 0) _contactCooldown -= Time.deltaTime;
        if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_flyIsResting && _flyRestCooldown > 0) _flyRestCooldown -= Time.deltaTime;
        else if(_flyIsResting &&  _flyRestCooldown <= 0 && _onRestingPoint)
        {
            _flyIsResting = false;
            _currentSpline = _splineList[Random.Range(0, _splineList.Count)];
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

    public void SetGrabbed(bool grabbed)
    {
        isGrabbed = grabbed;
        if (grabbed)
        {
            if (_splineAnimate != null) _splineAnimate.Pause();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.gravityScale = 0f;
            }
        }
        else
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            if (!_flyIsResting && (flyScript == null || !flyScript.IsChewing))
                _splineAnimate.Play();
        }
    }
    
    public void SetChewing()
    {
        if (_splineAnimate != null) _splineAnimate.Pause();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }
    
    private void OnTriggerEnter2D (Collider2D other)
    {
        if (other.gameObject.CompareTag("FlyRestingPoint") && _contactCooldown <= 0 && !_flyIsResting)
        {
            //_contactCooldown = 2;
            _onRestingPoint = true;
            _splineList.Clear();
            _flyIsResting = true;
            _flyRestCooldown = _flyRestDuration;
            
            foreach (Transform child in other.transform)
            {
                _splineList.Add(child.GetComponent<SplineContainer>());
            }
            /*for (int i = 0; i <= other.transform.childCount; i++)
            {
                _splineList.Add(other.transform.GetChild(i).GetComponent<SplineContainer>());
            }*/
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("FlyRestingPoint"))
        {
            _onRestingPoint = false;
            _flyIsResting = false;
            _splineList.Clear();
        }
    }
}
