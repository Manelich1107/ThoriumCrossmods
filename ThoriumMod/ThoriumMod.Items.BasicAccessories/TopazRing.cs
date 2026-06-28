using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TopazRing : GemRingBase
{
	public override int PrimaryIngredientType => 180;

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage(DamageClass.Throwing).Flat += StatIncrease;
	}
}
