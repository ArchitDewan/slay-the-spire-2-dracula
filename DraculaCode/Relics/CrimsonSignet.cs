using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Dracula.DraculaCode.Powers;

namespace Dracula.DraculaCode.Relics;

public sealed class CrimsonSignet : DraculaRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<BloodPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 2, Owner.Creature, null);
    }
}
