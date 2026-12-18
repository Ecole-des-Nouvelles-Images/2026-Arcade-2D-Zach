using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines;
using Random = UnityEngine.Random;

using Sequence = DG.Tweening.Sequence;

public class MosquitoManager : MonoBehaviour
{
    /*private SpriteRenderer _spriteRenderer;
    //[SerializeField] private Transform _spawnPosition;
    //[SerializeField] private Vector3 _spawnScale;
    //[SerializeField] private Color _spawnColor;
    [SerializeField] private float _spawnToInit;
    [SerializeField] private Transform _midSpawnPosition;
    //[SerializeField] private Transform _initPosition;
    [SerializeField] private Vector3 _initScale;
    [SerializeField] private Color _initColor;
    [SerializeField] private Vector3 _currentPosition;
    [SerializeField] private Vector3 _lastPosition;
    [SerializeField] private Sequence _mosquitoSequence;
    [SerializeField] private bool _restingState;
    [SerializeField] private SplineAnimate _splineAnimate;
    [SerializeField] private float _restingCooldown;
    [SerializeField] private float _restingTime;
    
    [SerializeField] private List<SplineContainer>  _splineList;
    [SerializeField] private SplineContainer _currentSpline;*/

    //private Rigidbody2D rb;
    
    private Rigidbody2D rb;
    private bool isGrabbed;
    private Vector3 _currentPosition;
    private Vector3 _lastPosition;
    private SpriteRenderer _spriteRenderer;
    private SplineAnimate _splineAnimate;
    [SerializeField] private float _contactCooldown;
    [SerializeField] private bool _onRestingPoint;
    [SerializeField] private bool _mosquitoIsResting;
    [SerializeField] private float _mosquitoRestCooldown;
    [SerializeField] private float _mosquitoRestDuration;
    [SerializeField] private List<SplineContainer>  _splineList;
    [SerializeField] private SplineContainer _currentSpline;

    void Awake()
    {
        //transform.localScale = _spawnScale;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        //_spriteRenderer.color = _spawnColor;
        //_spriteRenderer.sortingLayerName = "Background";
        //_mosquitoSequence = DOTween.Sequence();
        _splineAnimate = GetComponent<SplineAnimate>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        /*transform.position = _spawnPosition.position;
        _mosquitoSequence.Append(transform.DOMove(_midSpawnPosition.position, _spawnToInit/2));
        _mosquitoSequence.Append(transform.DOMove(_initPosition.position, _spawnToInit/2));
        transform.DOScale(_initScale, _spawnToInit);
        _spriteRenderer.DOColor(_initColor, _spawnToInit);*/
        
        //_restingState = false;
        
        _currentPosition = transform.position;
        _lastPosition = transform.position;
        
        //_splineList.Add(GameObject.FindWithTag("MosquitoRestingPoint").GetComponentInChildren<SplineContainer>());
    }

    void Update()
    {
        /*if (transform.position == _midSpawnPosition.position) _spriteRenderer.sortingLayerName = "Gameplay";
        _currentPosition = transform.position;*/
        /*if (_currentPosition == _initPosition.position && _spriteRenderer.sortingLayerName == "Background")
            _spriteRenderer.sortingLayerName = "Gameplay";*/
        
        /*if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_restingState && _spriteRenderer.sortingLayerName == "Gameplay" && _restingCooldown <= 0){
            StartFlight(_currentSpline);
            _restingState = false;
        }
        if (_restingCooldown > 0) _restingCooldown -= Time.deltaTime;
        
        _lastPosition = _currentPosition;*/
        
        _currentPosition = transform.position;
        if (_contactCooldown > 0) _contactCooldown -= Time.deltaTime;
        if (_lastPosition != _currentPosition)
        {
            if (_currentPosition.x > _lastPosition.x) _spriteRenderer.flipX = true;
            else if (_currentPosition.x < _lastPosition.x) _spriteRenderer.flipX = false;
        }
        if (_mosquitoIsResting && _mosquitoRestCooldown > 0) _mosquitoRestCooldown -= Time.deltaTime;
        else if(_mosquitoIsResting &&  _mosquitoRestCooldown <= 0 && _onRestingPoint)
        {
            _mosquitoIsResting = false;
            _currentSpline = _splineList[Random.Range(0, _splineList.Count)];
            StartFlight(_currentSpline);
        }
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
            //_mosquitoSequence.Pause();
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
            if (!_mosquitoIsResting)
                _splineAnimate.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("MosquitoRestingPoint") && _contactCooldown <= 0 &&
            !_mosquitoIsResting /*&& !_mosquitoIsResting && _spriteRenderer.sortingLayerName == "Gameplay"*/)
        {
            _onRestingPoint = true;
            _splineList.Clear();
            _mosquitoIsResting = true;
            _mosquitoRestCooldown = _mosquitoRestDuration;

            foreach (Transform child in other.transform)
            {
                _splineList.Add(child.GetComponent<SplineContainer>());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("MosquitoRestingPoint"))
        {
            _onRestingPoint = false;
            _mosquitoIsResting = false;
            _splineList.Clear();
        }
    }
}
