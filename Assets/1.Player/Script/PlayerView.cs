using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using System.Threading;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerView : MonoBehaviour, IPlayerView, IPlayerTarget
{
    
    [SerializeField, Tooltip("Player/Move 할당")] InputActionReference _inputAction;
    [SerializeField] LayerMask _targetLayer;
    [SerializeField] private PlayerStatData _statData;
    [SerializeField] ParticleSystem _attackEffect; //나중에 Addressables로 옮긴 후 거기서 로드하는 방식으로 변경예정
    [SerializeField] Vector2 _attackPointOffset;
    private Rigidbody2D _rb;
    private PlayerPresenter _presenter;
    private CancellationTokenSource _attackCts; //비활성화될 때 공격 반복을 멈추기 위한 취소 소스
    private Animator _anim;
    public Vector2 MoveInput => _inputAction.action.ReadValue<Vector2>();

    public Vector2 Position => _rb.position;

    private void Awake()
    {
        _rb=GetComponent<Rigidbody2D>();
        _anim=GetComponentInChildren<Animator>();
        _presenter = new PlayerPresenter(this, _statData);
    }

    private void Start()
    {
    }

    private void OnEnable()
    {
        _inputAction.action.Enable();
        _attackCts = new CancellationTokenSource();
        _presenter.RepeatAttack(_attackCts.Token).Forget();
    }

    private void OnDisable()
    {
        _inputAction.action.Disable();

        _attackCts.Cancel();
        _attackCts.Dispose();
    }
    private void Update()
    {
        _presenter.UpdateLookAt();
    }
    private void FixedUpdate()
    {
        _presenter.UpdateMovement();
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

    

    public void PlayAttack()
    {
        // 재생 중에 Play()만 호출하면 무시되므로, 먼저 비우고 다시 재생한다
        _attackEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _attackEffect.Play(true);
    }

    public Collider2D[] OverlapCheck()
    {
        Vector3 offset = new Vector3(_attackPointOffset.x, _attackPointOffset.y, 0.0f);
        return Physics2D.OverlapCircleAll(transform.position + offset, _statData.AttackRange, _targetLayer);
    }

    public void PlayMoveAnimation(float moveSpeed, bool isMove)
    {
        _anim.SetBool("IsMove", isMove);
        _anim.SetFloat("MoveSpeed", moveSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 offset = new Vector3(_attackPointOffset.x, _attackPointOffset.y, 0.0f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + offset, _statData.AttackRange);
    }
}
