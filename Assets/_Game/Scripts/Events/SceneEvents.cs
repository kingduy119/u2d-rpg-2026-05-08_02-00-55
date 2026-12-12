

using System;
using System.Collections.Generic;
using Characters;
using IAPLib;
using UnityEngine;

public enum AuthMethods
{
    Anonymously,
    Facebook,
    FacebookUnlink,
    Google,
    Logout
}

public enum SceneEnums
{
    GameMenu,
    GameAuth,
    GamePlay,
    GameLoading
}

public static class SceneEvents
{
    public static string GAME_MENU = "GameMenu";
    public static string GAME_AUTH = "GameAuth";
    public static string GAME_LOADING = "GameLoading";

    public static Action<string> ChangeScene;
}

public static class ButtonEvents
{
    public static Action<BottomBarView> BottomBarClick;
    public static Action<ButtonView> InventorySlotClick;

    public static Action<ButtonView, LevelDto> OnSelectLevel;

    public static Action<ButtonView, CharacterSO> SelectByCharacterSO;

    public static Action<string> OnClick;
    public static Action<ButtonView, CharacterSO> GamePlayCardSelect;

    public static Action<AuthMethods> OnAuth;
    public static Action<string> ConfirmChangeNickname;
}

public static class ShopEvents
{
    public static Action<ShopItemDto> ShopItemSelect;
}

public static class GamePlayEvents
{
    // public static Action<Resources> ResourcesBroadcast;
    public static Action<ButtonView, CharacterSO, Resources> CterCardSelect;
}

public static class FactoryEvents
{
    public static Action<CharacterSO, Transform> SpawnCharacter;
}

public static class GameDefenseEvents
{
    public static Action<ITargetController> ChangeTilemapPosition;
}


public static class GameEvents
{
    public static Action<int> LoadingBar;
    public static Action<GameEventsEnum> ButtonClick;

    public static Action<WorldLevelDto> WorldLevelUnlock;
    public static Action<LevelDto> LevelUnlock;
}

public enum GameEventsEnum
{
    Settings,
    Pause,
    NavToMenu
}