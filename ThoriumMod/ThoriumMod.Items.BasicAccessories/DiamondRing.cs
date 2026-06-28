using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class DiamondRing : GemRingBase
{
	public override int StatIncrease => 2;

	public override int PrimaryIngredientType => 182;

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetCritChance(DamageClass.Generic) += StatIncrease;
	}
}
