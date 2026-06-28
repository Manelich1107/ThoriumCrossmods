using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AmethystRing : GemRingBase
{
	public override int PrimaryIngredientType => 181;

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetArmorPenetration(DamageClass.Generic) += StatIncrease;
	}
}
