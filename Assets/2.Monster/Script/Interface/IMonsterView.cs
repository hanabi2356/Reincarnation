using UnityEngine;

public interface IMonsterView
{
    public Vector2 Position { get; }
    public IPlayerTarget Target { get; }
    public void SetLinearVelocity(Vector2 velocity);

#if UNITY_EDITOR 
    /// <summary>
    /// 몬스터의 공격 범위를 확인하는 에디터용 함수
    /// 추후 공격 판정을 체크하는 모양이 여러 개가 되었을 때 확장하기위해 함수를 별도로 만들놨음
    /// </summary>
    /// <param name="range">공격 범위</param>
    public void CheckAttackRange(float range);
#endif
}
