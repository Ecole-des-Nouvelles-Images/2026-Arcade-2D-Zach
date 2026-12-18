using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using Sequence = DG.Tweening.Sequence;

public class MosquitoManager : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private Transform _spawnPosition;
    [SerializeField] private Vector3 _spawnScale;
    [SerializeField] private Color _spawnColor;
    [SerializeField] private float _spawnToInit;
    [SerializeField] private Transform _midSpawnPosition;
    [SerializeField] private Transform _initPosition;
    [SerializeField] private Vector3 _initScale;
    [SerializeField] private Color _initColor;
    [SerializeField] private Vector3 _currentPosition;
    [SerializeField] private Vector3 _lastPosition;
    [SerializeField] private Sequence _mosquitoSequence;
    [SerializeField] private bool _restingState;
    [SerializeField] private SplineAnimate _splineAnimate;
    [SerializeField] private SplineContainer _currentSpline;
    [SerializeField] private float _restingCooldown;
    [SerializeField] private float _restingTime;
    private Rigidbody2D rb;

    void Awake()
    {
        transform.localScale = _spawnScale;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.color = _spawnColor;
        _spriteRenderer.sortingLayerName = "Background";
        _mosquitoSequence = DOTween.Sequence();
        _splineAnimate = GetComponent<SplineAnimate>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        transform.position = _spawnPosition.position;
        _mosquitoSequence.Append(transform.DOMove(_midSpawnPosition.position, _spawnToInit/2));
        _mosquitoSequence.Append(transform.DOMove(_initPosition.position, _spawnToInit/2));
        transform.DOScale(_initScale, _spawnToInit);
        _spriteRenderer.DOColor(_initColor, _spawnToInit);
        
        _restingState = false;
    }

    void Update()
    {
        if (transform.position == _midSpawnPosition.position) _spriteRenderer.sortingLayerName = "Gameplay";
        _currentPosition = transform.position;
        if (_currentPosition == _initPosition.position && _spriteRenderer.sortingLayerName == "Background")
            _spriteRenderer.sortingLayerName = "Gameplay";
        if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_restingState && _spriteRenderer.sortingLayerName == "Gameplay" && _restingCooldown <= 0){
            StartFlight(_currentSpline);
            _restingState = false;
        }
        if (_restingCooldown > 0) _restingCooldown -= Time.deltaTime;
        
        _lastPosition = _currentPosition;
    }
    private void StartFlight(SplineContainer spline)
    {
        _splineAnimate.Restart(true);
        _splineAnimate.Container = spline;
        _splineAnimate.Play();
    }

    public void SetGrabbed(bool grabbed)
    {
        if (grabbed)
        {
            _splineAnimate.Pause();
            _mosquitoSequence.Pause();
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
            if (!_restingState)
                _splineAnimate.Play();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("MosquitoRestingPoint") && !_restingState && _spriteRenderer.sortingLayerName == "Gameplay")
        {
            _restingCooldown = _restingTime;
            _restingState = true;
            _currentSpline = other.GetComponentInChildren<SplineContainer>();
        }
    }
}
