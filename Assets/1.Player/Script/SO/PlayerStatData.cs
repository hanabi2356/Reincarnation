using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatData", menuName = "Create Scriptable Objects/PlayerStatData")]
public class PlayerStatData : ScriptableObject
{
    [SerializeField, Readonly] private float _moveSpeed = 5;
    public float MoveSpeed => _moveSpeed;

}
