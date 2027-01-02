using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatData", menuName = "Create Scriptable Objects/PlayerStatData")]
public class PlayerStatData : ScriptableObject
{
    [SerializeField] private int _hp;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _attackInterval;
    [SerializeField] private float _attackRange;
    [SerializeField] private float _attackPower;

    public int MaxHp => _hp;
    public float MoveSpeed => _moveSpeed;
    public float AttackInterval => _attackInterval;
    public float AttackRange => _attackRange;
    public float AttackPower => _attackPower;
}
