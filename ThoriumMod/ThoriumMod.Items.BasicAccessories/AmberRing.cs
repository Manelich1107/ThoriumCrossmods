using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AmberRing : GemRingBase
{
	public override int PrimaryIngredientType => 999;

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage(DamageClass.Summon).Flat += StatIncrease;
	}
}
