using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Cil;

namespace Celeste.Mod.LylyraHelper.Entities;

[CustomEntity("LylyraHelper/RotateSpinnerReverser")]
public class RotateSpinnerReverser : Entity
{
    private enum Modes
    {
        OnDash, MatchFlag
    }
    
    private Modes Mode;
    private string Flag;
    private string PauseFlag { get; set; }
    private string ForceOffFlag { get; set; }
    
    public RotateSpinnerReverser(EntityData data, Vector2 offset) : base(data.Position + offset)
    {
        Mode = Modes.OnDash;
        if (data.Attr("mode") == "Match Flag")
        {
            Mode = Modes.MatchFlag;
        }
        Flag = data.Attr("flag");
        PauseFlag = data.Attr("pauseFlag");
        ForceOffFlag = data.Attr("DisableFlag");
        
        Add(new DashListener(OnDash));
    }


    public override void Update()
    {
        base.Update();
        if (ForceOffFlag != "" && SceneAs<Level>().Session.GetFlag(ForceOffFlag))
        {
            LylyraHelperModule.Session.ReverseRotateSpinners = false;
        }

        if (PauseFlag != "" && SceneAs<Level>().Session.GetFlag(PauseFlag))
        {
            return;
        }
        
        switch (Mode)
        {
            case Modes.OnDash:
                break;
            case Modes.MatchFlag:
                if (Flag != "")
                {
                    LylyraHelperModule.Session.ReverseRotateSpinners = SceneAs<Level>().Session.GetFlag(Flag);
                }
                break;
        }
    }

    private void OnDash(Vector2 direction)
    {
        if (PauseFlag != "" && SceneAs<Level>().Session.GetFlag(PauseFlag))
        {
            return;
        }

        LylyraHelperModule.Session.ReverseRotateSpinners = !LylyraHelperModule.Session.ReverseRotateSpinners;

    }

    public static void Load()
    {
        IL.Celeste.RotateSpinner.Update += PatchRotateSpinner;
    }

    public static void Unload()
    {
        IL.Celeste.RotateSpinner.Update -= PatchRotateSpinner;
    }

    private static void PatchRotateSpinner(ILContext il)
    {
        ILCursor c = new ILCursor(il);
        if (c.TryGotoNext(MoveType.After, instr => instr.MatchCallvirt<RotateSpinner>("get_Clockwise")))
        {
            c.EmitDelegate(Reverse);
        }
    }

    private static bool Reverse(bool orig)
    {
        return orig ^ LylyraHelperModule.Session.ReverseRotateSpinners;
    }
    
}