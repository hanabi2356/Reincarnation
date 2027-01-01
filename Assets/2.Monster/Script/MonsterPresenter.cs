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
        if(Vector2.Distance(_view.Target.Position, _view.Position) < _statData.AttackRange)
        {
            _view.SetLinearVelocity(Vector2.zero);
            return;
        }

        Vector2 direction = _view.Target.Position - _view.Position;
        _view.SetLinearVelocity(_statData.MoveSpeed * direction.normalized);
    }
}
