using UnityEngine;

/// <summary>
/// Present가 플레이어 View에 요구하는 기능을 정의
/// </summary>
public interface IPlayerView 
{
    /// <summary>
    /// 현재 이동 입력(방향과 세기)
    /// </summary>
    public Vector2 MoveInput { get; }

    /// <summary>
    /// 계산이 끝난 이동 속도를 화면의 플레이어에 적용한다
    /// </summary>
    /// <param name="velocity">적용할 속도</param>
    public void SetLinearVelocity(Vector2 velocity);

    /// <summary>
    /// X, Z 각도는 유지하고 Y 각도만 변경한다.
    /// </summary>
    /// <param name="y">적용할 Y축 각도(도 단위)</param>
    public void SetRotationY(float y);

    /// <summary>
    /// 공격 시 발생하는 것들을 호출하는 함수
    /// </summary>
    public void PlayAttack();

    /// <summary>
    /// 플레이어 중심의 공격 범위 안에 있는 대상 레이어의 콜라이더를 모두 반환한다
    /// </summary>
    /// <returns></returns>
    public Collider2D[] OverlapCheck();
    
}
