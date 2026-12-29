using UnityEngine;

/// <summary>
/// Camera가 Player를 추격하도록 하는 클래스
/// </summary>
public class FollowCamera : MonoBehaviour
{
    [SerializeField] private float _speed = 3.5f;
    private Transform _playerTransform;

    private void Awake()
    {
        _playerTransform = GameObject.FindWithTag("Player").transform;
    }
    void Start()
    {
       transform.position = GetTargetPosition();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void LateUpdate()
    {
        float t = 1.0f - Mathf.Exp(-_speed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, GetTargetPosition(), t);
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 target = _playerTransform.position;
        target.z=transform.position.z;

        return target;
    }

}
