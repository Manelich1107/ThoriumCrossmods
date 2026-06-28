using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossLich;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SpiritBand : ModItem
{
	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = -1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		if (!player.setVortex && !player.HasBuff(ModContent.BuffType<Corporeal>()))
		{
			player.GetThoriumPlayer().spiritBand = true;
			if (!hideVisual)
			{
				player.shroomiteStealth = true;
				player.stealth = 0.75f;
				player.stealthTimer = 10;
			}
		}
	}
}
