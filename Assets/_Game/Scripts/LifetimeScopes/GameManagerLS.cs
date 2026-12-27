
using System;
using System.Collections.Generic;
using AdsLib;
using IAPLib;
using UnityEngine;
using VContainer;
using VContainer.Unity;



public class GameManagerLS : LifetimeScope
{
    [SerializeField] AdsSettingSO AdsSetting;
    [SerializeField] GameSetting GameSetting;
    [SerializeField] List<WorldLevelDto> AllWorldLevels;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(AdsSetting);
        builder.RegisterInstance(GameSetting);
        builder.RegisterInstance(AllWorldLevels).AsSelf();

        builder.RegisterEntryPoint<GameManager>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<SceneController>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<AuthService>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<FacebookService>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<DBService>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<ProfileSerice>(Lifetime.Singleton).AsSelf();
        builder.RegisterEntryPoint<LevelService>(Lifetime.Singleton).AsSelf();
        // builder.RegisterEntryPoint<DownloadService>(Lifetime.Singleton).AsSelf();

        builder.Register<IAPManager>(Lifetime.Singleton).AsSelf();
        builder.Register<AdsManager>(Lifetime.Singleton).AsSelf();
        builder.Register<FactoryService>(Lifetime.Singleton);
    }
}

[Serializable]
public class GameSetting
{
    public bool RunFullProcess;
}


