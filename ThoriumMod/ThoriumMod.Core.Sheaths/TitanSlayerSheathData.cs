using Terraria;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Sheaths;

public class TitanSlayerSheathData : SheathData
{
	public override float DamageMultiplier => 20f;

	public override int DustType => 88;

	public override int DustAlpha => 0;

	public override float DustScale => 1.25f;

	protected override bool CanTriggerStrikeOnNPC(Player player, NPC target)
	{
		return target.IsBossOrRelated();
	}
}
