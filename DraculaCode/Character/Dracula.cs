using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Dracula.DraculaCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using Dracula.DraculaCode.Cards;
using Dracula.DraculaCode.Relics;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Dracula.DraculaCode.Character;

public class Dracula : PlaceholderCharacterModel
{
    public const string CharacterId = "Dracula";
    
    public static readonly Color Color = new("8F172C");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 72;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<StrikeDracula>(),
        ModelDb.Card<StrikeDracula>(),
        ModelDb.Card<StrikeDracula>(),
        ModelDb.Card<StrikeDracula>(),
        ModelDb.Card<DefendDracula>(),
        ModelDb.Card<DefendDracula>(),
        ModelDb.Card<DefendDracula>(),
        ModelDb.Card<DefendDracula>(),
        ModelDb.Card<TasteOfBlood>(),
        ModelDb.Card<CrimsonVeil>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<CrimsonSignet>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<DraculaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<DraculaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<DraculaPotionPool>();

    public override NCreatureVisuals? CreateCustomVisuals() => DraculaVisuals.Create();
    public override string CustomVisualPath => SceneHelper.GetScenePath("creature_visuals/fallback");
    protected override IEnumerable<string> ExtraAssetPaths =>
        [DraculaVisuals.TexturePath, DraculaVisuals.AttackTexturePath, DraculaVisuals.CastTexturePath];

    public override CreatureAnimator GenerateAnimator(MegaSprite controller, Creature creature)
    {
        var idle = new AnimState(DraculaVisuals.Idle, isLooping: true);

        AnimState Once(string name)
        {
            var state = new AnimState(name);
            state.AddNextState(idle, () => true);
            return state;
        }

        var animator = new CreatureAnimator(idle, controller);
        animator.AddAnyState("Idle", idle);
        animator.AddAnyState("Attack", Once(DraculaVisuals.Attack));
        animator.AddAnyState("heavyAttack", Once(DraculaVisuals.Attack));
        animator.AddAnyState("Cast", Once(DraculaVisuals.Cast));
        animator.AddAnyState("PowerUp", Once(DraculaVisuals.Cast));
        animator.AddAnyState("Block", Once(DraculaVisuals.Block));
        animator.AddAnyState("Defend", Once(DraculaVisuals.Block));
        animator.AddAnyState("Hit", Once(DraculaVisuals.Hurt));
        animator.AddAnyState("Dead", new AnimState(DraculaVisuals.Dead));
        animator.AddAnyState("Relaxed", idle);
        return animator;
    }
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectBg =>
        $"{MainFile.ResPath}/scenes/screens/char_select/char_select_bg_dracula.tscn";
}
