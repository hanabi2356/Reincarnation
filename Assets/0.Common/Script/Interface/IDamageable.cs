using UnityEngine;

public interface IDamageable
{
    /// <summary>
    /// Presenter에 구현된 ApplayDamage를 감싸는 함수
    /// </summary>
    /// <param name="damage">입는 피해</param>
    public void ApplayDamage(float damage);
}
