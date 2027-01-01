using UnityEngine;

public class MonsterPresenter 
{

    private readonly IMonsterView _view;
    private readonly MonsterStatData _statData;

    public MonsterPresenter(IMonsterView view, MonsterStatData statData)
    {
        _view = view;
        _statData = statData;
    }


    public void UpdateMovement()
    {
        Vector2 direction = _view.Target.Position - _view.Position;
        _view.SetLinearVelocity(_statData.MoveSpeed * direction.normalized);
    }
}
