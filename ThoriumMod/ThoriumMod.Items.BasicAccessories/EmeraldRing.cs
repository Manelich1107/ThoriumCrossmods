using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class EmeraldRing : GemRingBase
{
	public override int PrimaryIngredientType => 179;

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage(DamageClass.Ranged).Flat += StatIncrease;
	}
}
