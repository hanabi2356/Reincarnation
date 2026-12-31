using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatData", menuName = "Create Scriptable Objects/PlayerStatData")]
public class PlayerStatData : ScriptableObject
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _attackInterval;
    public float MoveSpeed => _moveSpeed;
    public float AttackInterval => _attackInterval;
}
