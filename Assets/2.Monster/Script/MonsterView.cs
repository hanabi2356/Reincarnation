using System;
using UnityEngine;
using VContainer;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterView : MonoBehaviour, IMonsterView, IDamageable
{
    // 셰이더의 _FlashAmount를 가리키는 ID. 매번 문자열로 찾지 않도록 저장해 둔다
    private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");


    [SerializeField] private  MonsterStatData _statData;
    [SerializeField, Tooltip("피격 시 출력할 점멸의 지속 시간")] private float _flashDuration = 0.1f;
    private MonsterPresenter _presenter;
    private Rigidbody2D _rb;
    private SpriteRenderer _renderer;
    private Material _material;
    private CancellationTokenSource _flashCts;
    private IPlayerTarget _playerTarget;

    public Vector2 Position =>_rb.position;
    public IPlayerTarget Target => _playerTarget;


    [Inject]
    public void Construct(IPlayerTarget target)
    {
        _playerTarget = target; 
    }


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _renderer = GetComponentInChildren<SpriteRenderer>();
        _material = _renderer.material;
        _presenter = new MonsterPresenter(this, _statData);
    }
    private void Start()
    {
        
    }
    private void FixedUpdate()
    {
        _presenter.UpdateMovement();
        
    }

    private void OnDestroy()
    {
        CancelFlash();
        Destroy(_material);
    }

    public void SetLinearVelocity(Vector2 velocity)
    {
        _rb.linearVelocity = velocity;
    }


    public void PlayHitEffect()
    {
        CancelFlash();
        _flashCts = new CancellationTokenSource();
        FlashAsync(_flashCts.Token).Forget();
    }

    /// <summary>
    /// 스프라이트를 하얗게 만들고 _flashDuration이 지나면 원래 색으로 되돌린다
    /// </summary>
    /// <param name="ct">점멸을 중단할 때 사용하는 취소 토큰</param>
    /// <returns></returns>
    private async UniTaskVoid FlashAsync(CancellationToken ct)
    {
        _material.SetFloat(FlashAmountId, 1.0f);
        await UniTask.Delay(TimeSpan.FromSeconds(_flashDuration), cancellationToken: ct);
        _material.SetFloat(FlashAmountId, 0.0f);
    }

    /// <summary>
    /// 진행 중인 점멸이 있으면 취소하고 취소 소스를 정리한다
    /// </summary>
    private void CancelFlash()
    {
        if (_flashCts == null) return;

        _flashCts.Cancel();
        _flashCts.Dispose();
        _flashCts = null;
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public void CheckAttackRange(float range)
    {
        Gizmos.color = Color.azure;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private void OnDrawGizmosSelected()
    {
        CheckAttackRange(_statData.AttackRange);
    }

    public void ApplayDamage(float damage)
    {
        _presenter.ApplyDamage(damage);
    }

  
}
