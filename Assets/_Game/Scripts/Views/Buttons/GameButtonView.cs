using UnityEngine;

public class GameButtonView : ButtonView
{
    [SerializeField] GameEventsEnum eventType;

    protected override void HandleClick()
    {
        GameEvents.ButtonClick?.Invoke(eventType);
    }
}

