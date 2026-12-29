using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMoveTest : MonoBehaviour
{

    [SerializeField] private float _moveSpeed = 5.0f;
    [SerializeField] private InputActionReference _moveAction;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;

    private void Awake()
    {
       _rb = GetComponent<Rigidbody2D>();    
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _moveInput = _moveAction.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * _moveSpeed;
    }
}
