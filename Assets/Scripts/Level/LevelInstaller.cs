using UnityEngine;
using Zenject;

[RequireComponent(
    typeof(LevelStagesManager),
    typeof(LevelGameplayManager),
    typeof(CoroutineManager)
)]
public class LevelInstaller : MonoInstaller
{
    [SerializeField] private LevelStagesManager _levelStageManager;
    [SerializeField] private LevelGameplayManager _levelGameplayManager;
    [SerializeField] private CoroutineManager _coroutineManager;

    public override void InstallBindings()
    {
        Container
            .Bind<LevelStagesManager>()
            .FromInstance(_levelStageManager)
            .AsSingle();

        Container
            .Bind<LevelGameplayManager>()
            .FromInstance(_levelGameplayManager)
            .AsSingle();

        Container
            .BindInterfacesAndSelfTo<ObjectsPoolsManager>()
            .AsSingle()
            .NonLazy();

        Container
            .Bind<CoroutineManager>()
            .FromInstance(_coroutineManager)
            .AsSingle();
    }
}