using BaseLib.Abstracts;
using Dracula.DraculaCode.Extensions;
using Godot;

namespace Dracula.DraculaCode.Character;

public class DraculaPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Dracula.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}