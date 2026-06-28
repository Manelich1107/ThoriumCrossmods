using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.BasicAccessories;

[LegacyName(new string[] { "PearlRing", "OnyxRing" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AquamarineRing : GemRingBase
{
	public override int PrimaryIngredientType => ModContent.ItemType<Aquamarine>();

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance).Flat += StatIncrease;
	}
}
