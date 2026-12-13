public abstract class GameplayState : State
{
    protected readonly GamePlayController Controller;
    protected InputService Input => Controller.Input;
    protected GamePlayTilemapView TilemapView => Controller.Tilemap;
    // protected GamePlayUIView UIView => Controller.UIView;
    protected LevelService Level => Controller.LevelService;

    public GameplayState(GamePlayController controller)
    {
        Controller = controller;
    }
}