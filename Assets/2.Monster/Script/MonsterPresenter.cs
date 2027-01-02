using UnityEngine;

public class MonsterPresenter 
{

    private readonly IMonsterView _view;
    private readonly MonsterStatData _statData;

    private int _currentHp;

    /// <summary>
    /// View와 수치 데이터를 저장하고, 현재 체력을 최대 체력으로 초기화한다
    /// </summary>
    /// <param name="view">위치를 제공하고 결과를 적용할 View</param>
    /// <param name="statData">몬스터 수치 데이터</param>
    public MonsterPresenter(IMonsterView view, MonsterStatData statData)
    {
        _view = view;
        _statData = statData;
        _currentHp = _statData.Hp;
    }

    /// <summary>
    /// 공격 범위 밖이면 플레이어를 추적하고, 범위 안이면 멈춘다
    /// </summary>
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

    /// <summary>
    /// 피해를 정수로 바꿔 체력에서 빼고, 체력이 0이 되면 사망을 지시한다
    /// 이미 죽은 상태라면 무시해 사망이 두 번 처리되지 않게 한다
    /// </summary>
    /// <param name="damage">배율 계산이 끝난 피해량</param>
    public void ApplyDamage(float damage)
    {
        if (_currentHp <= 0) return;

        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(damage));
        _currentHp = Mathf.Max(0, _currentHp - finalDamage);
        if(_currentHp <= 0)
        {
            _view.Die();
        }

        _view.PlayHitEffect();
    }
}
