using UnityEngine;
using VContainer;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterView : MonoBehaviour, IMonsterView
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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

    public void CheckAttackRange(float range)
    {
        Gizmos.color = Color.azure;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private void OnDrawGizmosSelected()
    {
        CheckAttackRange(_statData.AttackRange);
    }
}
