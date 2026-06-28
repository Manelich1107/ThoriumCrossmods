using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "SandBag" })]
public class SandShiftersPouch : ModItem
{
	public override void SetDefaults()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.mana = 100;
		((ModItem)this).Item.channel = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 60, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SandShiftersPouchPro>();
	}
}
