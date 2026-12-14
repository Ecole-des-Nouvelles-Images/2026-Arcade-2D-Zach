using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using Sequence = DG.Tweening.Sequence;

public class MosquitoManager : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private Vector3 _spawnPosition;
    [SerializeField] private Vector3 _spawnScale;
    [SerializeField] private Color _spawnColor;
    [SerializeField] private float _spawnToInit;
    [SerializeField] private Vector3 _midSpawnPosition;
    [SerializeField] private Vector3 _initPosition;
    [SerializeField] private Vector3 _initScale;
    [SerializeField] private Color _initColor;
    [SerializeField] private Vector3 _currentPosition;
    [SerializeField] private Vector3 _lastPosition;
    [SerializeField] private Sequence _mosquitoSequence;
    [SerializeField] private bool _restingState;
    [SerializeField] private SplineAnimate _splineAnimate;
    [SerializeField] private SplineContainer _currentSpline;
    [SerializeField] private float _restingCooldown;

    void Awake()
    {
        transform.position = _spawnPosition;
        transform.localScale = _spawnScale;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.color = _spawnColor;
        _spriteRenderer.sortingLayerName = "Background";
        _mosquitoSequence = DOTween.Sequence();
    }

    private void Start()
    {
        _currentPosition = transform.position;
        _lastPosition = transform.position;
        _mosquitoSequence.Append(transform.DOMove(_initPosition, _spawnToInit/2));
        _mosquitoSequence.Append(transform.DOMove(_midSpawnPosition, _spawnToInit/2));
        transform.DOScale(_initScale, _spawnToInit);
        _spriteRenderer.DOColor(_initColor, _spawnToInit);
        _restingState = false;
    }

    void Update()
    {
        _currentPosition = transform.position;
        if (!_restingState){StartFlight(_currentSpline);
        }
        if (_currentPosition == _initPosition && _spriteRenderer.sortingLayerName == "Background")
            _spriteRenderer.sortingLayerName = "Gameplay";
        if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_restingState){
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("MosquitoRestingPoint") && !_restingState)
        {
            _restingState = true;
            _currentSpline = other.GetComponentInChildren<SplineContainer>();
        }
    }
}
