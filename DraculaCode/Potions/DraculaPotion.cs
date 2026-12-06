using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Dracula.DraculaCode.Character;
using Dracula.DraculaCode.Extensions;

namespace Dracula.DraculaCode.Potions;

[Pool(typeof(DraculaPotionPool))]
public abstract class DraculaPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}