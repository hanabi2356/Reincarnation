using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPresenter
{
    private readonly IPlayerView _view;
    private readonly PlayerStatData _statData;

    private bool _isFacingRight;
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
    }

    
    public void UpdateLookAt()
    {
        float inputX = _view.MoveInput.x;
        if (inputX == 0.0f) return;

        bool isFacingRight = inputX > 0.0f;
        if (isFacingRight == _isFacingRight) return;

        _isFacingRight = isFacingRight;
        _view.SetRotationY(isFacingRight ? 180.0f : 0.0f);
    }
}
