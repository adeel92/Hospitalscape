using Isometric;
using Isometric.Tutorial;

public class SimpleHintPlayer : SimpleHintTarget
{
    protected override void OnEnable()
    {
        base.OnEnable();
        GlobalEventHolder.OnPlayerStartedMoving += HideHint;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        GlobalEventHolder.OnPlayerStartedMoving -= HideHint;
    }
}
