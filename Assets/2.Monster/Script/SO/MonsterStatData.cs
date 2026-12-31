using UnityEngine;

[CreateAssetMenu(fileName = "MonsterStatData", menuName = "Create Scriptable Objects/MonsterStatData")]
public class MonsterStatData : ScriptableObject
{
    [SerializeField] private int _hp;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _attackInterval;
    [SerializeField] private float _attackRange;

    public int hp => _hp;
    public float moveSpeed => _moveSpeed;
    public float attackInterval => _attackInterval;
    public float attackRange => _attackRange;


}
