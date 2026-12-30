using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatData", menuName = "Create Scriptable Objects/PlayerStatData")]
public class PlayerStatData : ScriptableObject
{
    [SerializeField, Readonly] private float _moveSpeed = 5.0f;
    [SerializeField, Readonly] private float _attackInterval = 1.0f;
    public float MoveSpeed => _moveSpeed;
    public float AttackInterval => _attackInterval;
}
