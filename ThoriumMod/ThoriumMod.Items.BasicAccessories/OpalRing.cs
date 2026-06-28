using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.BasicAccessories;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class OpalRing : GemRingBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<Opal>();

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance).Flat += StatIncrease;
	}
}
