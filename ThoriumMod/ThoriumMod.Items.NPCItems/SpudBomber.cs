using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.NPCItems;

public class SpudBomber : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 25, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item61;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.Spud>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<Spud>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}
}
