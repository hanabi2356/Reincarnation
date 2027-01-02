using UnityEngine;

public interface IMonsterView
{
    public Vector2 Position { get; }
    public IPlayerTarget Target { get; }

    /// <summary>
    /// 계산이 끝난 이동 속도를 몬스터에 적용한다
    /// </summary>
    /// <param name="velocity">적용할 속도</param>
    public void SetLinearVelocity(Vector2 velocity);

    /// <summary>
    /// 피격 시 하얗게 점멸하는 효과를 재생한다
    /// </summary>
    public void PlayHitEffect();

    /// <summary>
    /// 체력이 0이 되었을 때 몬스터를 제거한다
    /// <summary>
    public void Die();

    

#if UNITY_EDITOR 
    /// <summary>
    /// 몬스터의 공격 범위를 확인하는 에디터용 함수
    /// 추후 공격 판정을 체크하는 모양이 여러 개가 되었을 때 확장하기위해 함수를 별도로 만들놨음
    /// </summary>
    /// <param name="range">공격 범위</param>
    public void CheckAttackRange(float range);
#endif
}
