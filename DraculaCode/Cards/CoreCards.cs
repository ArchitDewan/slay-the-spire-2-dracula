using BaseLib.Utils;
using BaseLib.Extensions;
using Dracula.DraculaCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Dracula.DraculaCode.Cards;

internal static class BloodActions
{
    public static int Amount(DraculaCard card) => card.Owner.Creature.GetPower<BloodPower>()?.Amount ?? 0;

    public static Task Gain(DraculaCard card, PlayerChoiceContext context, int amount) =>
        PowerCmd.Apply<BloodPower>(context, card.Owner.Creature, amount, card.Owner.Creature, card);

    public static Task LoseHp(DraculaCard card, PlayerChoiceContext context, int amount) =>
        CreatureCmd.Damage(context, card.Owner.Creature, amount,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, card, null);
}

public sealed class StrikeDracula : DraculaCard
{
    public StrikeDracula() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithTags(CardTag.Strike);
        WithDamage(6, 3);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p) =>
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_attack_slash").Execute(c);
}

public sealed class DefendDracula : DraculaCard
{
    public DefendDracula() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
        WithTags(CardTag.Defend);
        WithBlock(5, 3);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p) => await CommonActions.CardBlock(this, p);
}

public sealed class TasteOfBlood : DraculaCard
{
    public TasteOfBlood() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithDamage(7, 3);
        WithVar("Blood", 2, 1);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_dramatic_stab").Execute(c);
        await BloodActions.Gain(this, c, DynamicVars["Blood"].IntValue);
    }
}

public sealed class CrimsonVeil : DraculaCard
{
    public CrimsonVeil() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
        WithBlock(7, 3);
        WithVar("Blood", 1, 1);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardBlock(this, p);
        await BloodActions.Gain(this, c, DynamicVars["Blood"].IntValue);
    }
}

public sealed class Bloodletting : DraculaCard
{
    public Bloodletting() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithVar("HpLoss", 3, 0);
        WithVar("Blood", 4, 2);
        WithCards(1, 0);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await BloodActions.LoseHp(this, c, DynamicVars["HpLoss"].IntValue);
        await BloodActions.Gain(this, c, DynamicVars["Blood"].IntValue);
        await CommonActions.Draw(this, c);
    }
}

public sealed class NightClaw : DraculaCard
{
    public NightClaw() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) => WithDamage(8, 3);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_attack_slash").Execute(c);
        if (BloodActions.Amount(this) >= 3)
            await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_attack_slash").Execute(c);
    }
}

public sealed class MistGuard : DraculaCard
{
    public MistGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) => WithBlock(9, 4);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardBlock(this, p);
        if (BloodActions.Amount(this) >= 3) await CommonActions.CardBlock(this, p);
    }
}

public sealed class BatSwarm : DraculaCard
{
    public BatSwarm() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) => WithDamage(5, 2);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        for (var i = 0; i < 3; i++)
            await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_dramatic_stab").Execute(c);
    }
}

public sealed class DarkGift : DraculaCard
{
    public DarkGift() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithCards(2, 1);
        WithVar("Blood", 1, 1);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.Draw(this, c);
        await BloodActions.Gain(this, c, DynamicVars["Blood"].IntValue);
    }
}

public sealed class Impale : DraculaCard
{
    public Impale() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) => WithDamage(18, 7);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p) =>
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_dramatic_stab").Execute(c);
}

public sealed class SanguineRite : DraculaCard
{
    public SanguineRite() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("HpLoss", 5, 0);
        WithPower<StrengthPower>(2, 1);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await BloodActions.LoseHp(this, c, DynamicVars["HpLoss"].IntValue);
        await PowerCmd.Apply<StrengthPower>(c, Owner.Creature, DynamicVars.Strength.IntValue, Owner.Creature, this);
    }
}

public sealed class BloodStorm : DraculaCard
{
    public BloodStorm() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) => WithDamage(12, 5);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_attack_slash").Execute(c);
        if (BloodActions.Amount(this) >= 5)
            await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_attack_slash").Execute(c);
    }
}

public sealed class ThrallsOffering : DraculaCard
{
    public ThrallsOffering() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(6, 3);
        WithCards(2, 0);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardBlock(this, p);
        await CommonActions.Draw(this, c);
    }
}

public sealed class Feast : DraculaCard
{
    public Feast() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) => WithDamage(20, 8);
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CommonActions.CardAttack(this, p, vfx: "vfx/vfx_dramatic_stab").Execute(c);
        await BloodActions.Gain(this, c, 3);
    }
}

public sealed class LordOfNight : DraculaCard
{
    public LordOfNight() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithPower<StrengthPower>(3, 2);
        WithVar("Blood", 5, 2);
    }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await PowerCmd.Apply<StrengthPower>(c, Owner.Creature, DynamicVars.Strength.IntValue, Owner.Creature, this);
        await BloodActions.Gain(this, c, DynamicVars["Blood"].IntValue);
    }
}
