using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerView : MonoBehaviour, IPlayerView
{
    
    [SerializeField, Tooltip("Player/Move วาด็")] InputActionReference _inputAction; 
    [SerializeField] private PlayerStatData _statData;

    private Rigidbody2D _rb;
    private PlayerPresenter _presenter;

    public Vector2 MoveInput => _inputAction.action.ReadValue<Vector2>();

    private void Awake()
    {
        _rb=GetComponent<Rigidbody2D>();
        _presenter = new PlayerPresenter(this, _statData);
    }

    private void OnEnable()
    {
        _inputAction.action.Enable();
    }

    private void OnDisable()
    {
        _inputAction.action.Disable();
    }

    public void SetLinearVelocity(Vector2 velocity)
    {
        _rb.linearVelocity = velocity;
    }
    public void SetRotationY(float y)
    {
        Vector3 currentAngle = transform.eulerAngles;

        transform.rotation = Quaternion.Euler(currentAngle.x, y, currentAngle.z);
    }

    private void Update()
    {
        _presenter.UpdateLookAt();
    }
    private void FixedUpdate()
    {
        _presenter.UpdateMovement();
    }

    
}
