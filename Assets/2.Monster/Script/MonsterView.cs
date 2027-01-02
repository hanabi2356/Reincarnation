using UnityEngine;
using VContainer;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterView : MonoBehaviour, IMonsterView, IDamageable
{
    [SerializeField] private  MonsterStatData _statData;
    private MonsterPresenter _presenter;
    private Rigidbody2D _rb;

    public Vector2 Position =>_rb.position;


    private IPlayerTarget _playerTarget;
    public IPlayerTarget Target => _playerTarget;


    [Inject]
    public void Construct(IPlayerTarget target)
    {
        _playerTarget = target; 
    }


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _presenter = new MonsterPresenter(this, _statData);
    }

    private void FixedUpdate()
    {
        _presenter.UpdateMovement();
        
    }

    public void SetLinearVelocity(Vector2 velocity)
    {
        _rb.linearVelocity = velocity;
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
