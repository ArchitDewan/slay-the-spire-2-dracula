using MegaCrit.Sts2.Core.Entities.Powers;

namespace Dracula.DraculaCode.Powers;

public sealed class BloodPower : DraculaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
