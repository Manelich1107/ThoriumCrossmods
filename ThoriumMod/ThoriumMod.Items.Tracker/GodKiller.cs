using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Tracker;

public class GodKiller : ModItem
{
	public override void SetDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.rare = 8;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.UseSound = SoundID.Item13;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GodKillerPro>();
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 0f);
	}
}
