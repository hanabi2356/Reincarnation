using UnityEngine;

[CreateAssetMenu(fileName = "MonsterStatData", menuName = "Create Scriptable Objects/MonsterStatData")]
public class MonsterStatData : ScriptableObject
{
    [SerializeField] private int _hp;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _attackInterval;
    [SerializeField] private float _attackRange;

    public int Hp => _hp;
    public float MoveSpeed => _moveSpeed;
    public float AttackInterval => _attackInterval;
    public float AttackRange => _attackRange;


}
