using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// 씬에서 공유할 의존성을 VContainer에 등록하는 클래스
/// </summary>
public class GameLifeTimeScope : LifetimeScope
{
    [SerializeField, Tooltip("씬에 배치된 Player 할당")] private PlayerView _playerView;

    /// <summary>
    /// 컨테이너가 만들어질 때 호출되며, 씬의 PlayerView를 IPlayerTarget으로 등록한다
    /// </summary>
    /// <param name="builder">의존성을 등록할 컨테이너 빌더</param>
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(_playerView).As<IPlayerTarget>();
    }

}
