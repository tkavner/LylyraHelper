using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;

namespace Celeste.Mod.LylyraHelper.Code.Triggers.SS2024;

/// <summary>
/// Lets you manually curse or uncurse the player using a trigger.
/// </summary>
[CustomEntity("LylyraHelper/SSC2024/SetCursedStatusTrigger")]
public class SetCursedStatusTrigger : Trigger
{
    private bool Curse;
    private bool OneTime;

    public SetCursedStatusTrigger(EntityData data, Vector2 offset) : base(data, offset)
    {
        Curse = data.Bool("curse");
        OneTime =  data.Bool("oneTime");
    }


    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        if (Curse)
        {
            LylyraHelperModule.Session.SetCurse(IsPlayerDashing(player));
        }
        else
        {
            LylyraHelperModule.Session.ResetCurse();
        }

        if (OneTime)
        {
            Scene.Remove(this);
        }
    }
    private bool IsPlayerDashing(Player player)
    {
        return player.StateMachine.State == Player.StDash || player.StateMachine.State == Player.StDreamDash || player.StateMachine.State == Player.StRedDash;
    }
}