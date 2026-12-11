using UnityEngine;

public class TowerFall : MonoBehaviour
{
    [SerializeField] private float _rumbleMagnitude;
    [SerializeField] private float _rumbleSpeed;
    private Vector2 _startingPosition;
    private float _rumbleDuration;
    [SerializeField] private bool _intermission1;
    [SerializeField] private ParticleSystem _particleEmmision;
    void Start()
    {
        _startingPosition = transform.position;
        _rumbleDuration = 5f;
        _intermission1 = false;
        
    }

    void Update()
    {
        if (_intermission1)
        {
            if (_rumbleDuration > 0) _rumbleDuration -= Time.deltaTime;
            if (transform.position.y >= -3 && _rumbleDuration <= 3)
                gameObject.transform.Translate(
                    Random.Range(_startingPosition.x - _rumbleMagnitude, _startingPosition.x + _rumbleMagnitude),
                    (transform.position.y - _rumbleSpeed) * Time.deltaTime, 0);
            if (transform.position.y >= -3 && _rumbleDuration > 3)
                gameObject.transform.Translate(
                    Random.Range(_startingPosition.x - _rumbleMagnitude, _startingPosition.x + _rumbleMagnitude),
                    0, 0);
            if (transform.position.y <= -3)
            {
                _particleEmmision.Stop();
                _intermission1 = false;
            }
        }
    }
    [ContextMenu("Intermission 1")]
    public void Intermisssion1()
    {
        _intermission1 = true;
        _particleEmmision.Play();
    }
}
