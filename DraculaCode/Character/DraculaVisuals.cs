using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Dracula.DraculaCode.Character;

internal static class DraculaVisuals
{
    public const string TexturePath = $"{MainFile.ResPath}/images/character/dracula.png";
    public const string AttackTexturePath = $"{MainFile.ResPath}/images/character/dracula_attack.png";
    public const string CastTexturePath = $"{MainFile.ResPath}/images/character/dracula_cast.png";
    public const string Idle = "idle";
    public const string Attack = "attack";
    public const string Cast = "cast";
    public const string Block = "block";
    public const string Hurt = "hurt";
    public const string Dead = "dead";

    private static readonly Vector2 BasePosition = new(0f, -158f);
    private static readonly Vector2 BaseScale = new(0.25f, 0.25f);
    private static readonly Color BaseColor = Colors.White;

    public static NCreatureVisuals? Create()
    {
        var texture = GD.Load<Texture2D>(TexturePath);
        var attackTexture = GD.Load<Texture2D>(AttackTexturePath);
        var castTexture = GD.Load<Texture2D>(CastTexturePath);
        if (texture is null || attackTexture is null || castTexture is null)
        {
            MainFile.Logger.Error("Dracula combat texture failed to load.");
            return null;
        }

        var visuals = new NCreatureVisuals();
        visuals.AddUnique(new Control(), "FormVfx");

        var animatedRoot = new Node2D { Name = "AnimatedRoot" };
        var sprite = new Sprite2D
        {
            Name = "DraculaSprite",
            Texture = texture,
            Position = BasePosition,
            Scale = BaseScale,
            Centered = true
        };
        animatedRoot.AddChild(sprite);

        var player = new AnimationPlayer { Name = "AnimationPlayer" };
        animatedRoot.AddChild(player);
        var library = new AnimationLibrary();
        library.AddAnimation(Idle, MakeIdle(texture));
        library.AddAnimation(Attack, MakeAttack(attackTexture));
        library.AddAnimation(Cast, MakeCast(castTexture));
        library.AddAnimation(Block, MakeBlock(texture));
        library.AddAnimation(Hurt, MakeHurt(texture));
        library.AddAnimation(Dead, MakeDeath(texture));
        player.AddAnimationLibrary(string.Empty, library);

        visuals.AddUnique(animatedRoot, "Visuals");
        visuals.AddUnique(new Control
        {
            Position = new Vector2(-125f, -315f),
            Size = new Vector2(250f, 315f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        }, "Bounds");
        visuals.AddUnique(new Marker2D { Position = new Vector2(0f, -155f) }, "CenterPos");
        visuals.AddUnique(new Marker2D { Position = new Vector2(0f, -320f) }, "IntentPos");
        return visuals;
    }

    private static Animation MakeIdle(Texture2D idleTexture)
    {
        var anim = NewAnimation(1.8f, true);
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, idleTexture));
        AddTrack(anim, "DraculaSprite:position", (0f, BasePosition), (0.9f, BasePosition + new Vector2(0f, -5f)), (1.8f, BasePosition));
        AddTrack(anim, "DraculaSprite:scale", (0f, BaseScale), (0.9f, new Vector2(0.252f, 0.247f)), (1.8f, BaseScale));
        return anim;
    }

    private static Animation MakeAttack(Texture2D attackTexture)
    {
        var anim = NewAnimation(0.42f);
        var idleTexture = GD.Load<Texture2D>(TexturePath)!;
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, attackTexture), (0.41f, idleTexture));
        var attackBase = new Vector2(52f, -116f);
        AddTrack(anim, "DraculaSprite:position", (0f, attackBase + new Vector2(-14f, 0f)),
            (0.18f, attackBase + new Vector2(22f, -2f)), (0.34f, attackBase + new Vector2(35f, -2f)),
            (0.40f, attackBase), (0.42f, BasePosition));
        return anim;
    }

    private static Animation MakeCast(Texture2D castTexture)
    {
        var anim = NewAnimation(0.58f);
        var idleTexture = GD.Load<Texture2D>(TexturePath)!;
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, castTexture), (0.57f, idleTexture));
        AddTrack(anim, "DraculaSprite:position", (0f, BasePosition), (0.28f, BasePosition + new Vector2(0f, -5f)),
            (0.58f, BasePosition));
        AddTrack(anim, "DraculaSprite:scale", (0f, BaseScale), (0.28f, new Vector2(0.27f, 0.27f)), (0.58f, BaseScale));
        AddTrack(anim, "DraculaSprite:modulate", (0f, BaseColor), (0.28f, new Color(1.35f, 0.48f, 0.58f, 1f)), (0.58f, BaseColor));
        return anim;
    }

    private static Animation MakeBlock(Texture2D idleTexture)
    {
        var anim = NewAnimation(0.46f);
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, idleTexture));
        AddTrack(anim, "DraculaSprite:position", (0f, BasePosition),
            (0.12f, BasePosition + new Vector2(-12f, 5f)), (0.30f, BasePosition + new Vector2(-12f, 5f)),
            (0.46f, BasePosition));
        AddTrack(anim, "DraculaSprite:scale", (0f, BaseScale), (0.12f, new Vector2(0.235f, 0.265f)),
            (0.30f, new Vector2(0.235f, 0.265f)), (0.46f, BaseScale));
        AddTrack(anim, "DraculaSprite:modulate", (0f, BaseColor), (0.12f, new Color(0.55f, 0.75f, 1.35f, 1f)),
            (0.46f, BaseColor));
        return anim;
    }

    private static Animation MakeHurt(Texture2D idleTexture)
    {
        var anim = NewAnimation(0.48f);
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, idleTexture));
        AddTrack(anim, "DraculaSprite:position", (0f, BasePosition), (0.08f, BasePosition + new Vector2(-34f, 7f)),
            (0.20f, BasePosition + new Vector2(12f, 0f)), (0.32f, BasePosition + new Vector2(-8f, 2f)),
            (0.48f, BasePosition));
        AddTrack(anim, "DraculaSprite:modulate", (0f, BaseColor), (0.08f, new Color(1.8f, 0.18f, 0.18f, 1f)),
            (0.22f, new Color(1.3f, 0.45f, 0.45f, 1f)), (0.48f, BaseColor));
        return anim;
    }

    private static Animation MakeDeath(Texture2D idleTexture)
    {
        var anim = NewAnimation(0.9f);
        AddDiscreteTrack(anim, "DraculaSprite:texture", (0f, idleTexture));
        AddTrack(anim, "DraculaSprite:position", (0f, BasePosition), (0.9f, BasePosition + new Vector2(-20f, 38f)));
        AddTrack(anim, "DraculaSprite:rotation", (0f, 0f), (0.9f, -1.15f));
        AddTrack(anim, "DraculaSprite:modulate", (0f, BaseColor), (0.65f, new Color(0.55f, 0.08f, 0.12f, 1f)),
            (0.9f, new Color(0.35f, 0f, 0.05f, 0f)));
        return anim;
    }

    private static Animation NewAnimation(float length, bool loop = false) => new()
    {
        Length = length,
        LoopMode = loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None
    };

    private static void AddTrack<T>(Animation animation, string path, params (float Time, T Value)[] keys)
    {
        var track = animation.AddTrack(Animation.TrackType.Value);
        animation.TrackSetPath(track, new NodePath(path));
        animation.ValueTrackSetUpdateMode(track, Animation.UpdateMode.Continuous);
        foreach (var (time, value) in keys)
            animation.TrackInsertKey(track, time, Variant.From(value));
    }

    private static void AddDiscreteTrack<T>(Animation animation, string path, params (float Time, T Value)[] keys)
    {
        var track = animation.AddTrack(Animation.TrackType.Value);
        animation.TrackSetPath(track, new NodePath(path));
        animation.ValueTrackSetUpdateMode(track, Animation.UpdateMode.Discrete);
        foreach (var (time, value) in keys)
            animation.TrackInsertKey(track, time, Variant.From(value));
    }
}
