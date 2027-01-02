using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
public class PlayerPresenter
{
    private readonly IPlayerView _view;
    private readonly PlayerStatData _statData;

    private bool _isFacingRight;
    private Collider2D[] _overlaps;

    /// <summary>
    /// 사용할 View와 Model을 외부에서 받아 저장한다.
    /// </summary>
    /// <param name="view">입력을 제공하고 속도를 적용할 View</param>
    /// <param name="statData">플레이어 수치 데이터</param>
    public PlayerPresenter(IPlayerView view, PlayerStatData statData)
    {
        _view = view;
        _statData = statData;
    }

    /// <summary>
    /// 물리 주기마다 입력에 이동 속도를 곱해 view에 전달한다
    /// </summary>
    public void UpdateMovement()
    {
        _view.SetLinearVelocity(_view.MoveInput * _statData.MoveSpeed);
        _view.PlayMoveAnimation(_statData.MoveSpeed, _view.MoveInput != Vector2.zero);

    }

    /// <summary>
    /// 좌우 입력 방향이 바뀌었을 때만 View의 Y축 각도를 변경한다
    /// </summary>
    public void UpdateLookAt()
    {
        float inputX = _view.MoveInput.x;
        if (inputX == 0.0f) return;

        bool isFacingRight = inputX > 0.0f;
        if (isFacingRight == _isFacingRight) return;

        _isFacingRight = isFacingRight;
        _view.SetRotationY(isFacingRight ? 180.0f : 0.0f);
    }

    
    /// <summary>
    /// 취소될 때까지 공격 간격만큼 대기한 뒤 View에 공격 1회를 지시한다
    /// </summary>
    /// <param name="ct">반복을 멈출 때 사용하는 취소 토큰</param>
    public async UniTaskVoid RepeatAttack(CancellationToken ct)
    {
        while(ct.IsCancellationRequested == false)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_statData.AttackInterval), cancellationToken: ct);
            _view.PlayAttack();
            _overlaps = _view.OverlapCheck();
            HitTarget();
        }
    }

    private void HitTarget()
    {
        foreach (Collider2D overlap in _overlaps)
        {
            if (overlap.TryGetComponent(out IDamageable target))
            {
                target.ApplayDamage(_statData.AttackPower);
            }
        }
    }
}
