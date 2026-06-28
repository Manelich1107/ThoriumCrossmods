using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class Kusarigama : ScytheItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Sets.SkipsInitialUseSound[((ModItem)this).Type] = true;
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 18;
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.Kusarigama>();
		((ModItem)this).Item.useAnimation = 72;
		((ModItem)this).Item.useTime = 36;
		base.scytheSoulCharge = 1;
		((ThoriumItem)this).healDisplay = true;
		((ThoriumItem)this).healType = (HealType)3;
		((ThoriumItem)this).healBonusMax = 2;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(velocity), type, damage, knockback, ((Entity)player).whoAmI, (player.itemAnimation < player.itemAnimationMax) ? 0f : 1f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		return false;
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(1786, 1).AddIngredient(85, 5)
			.AddTile(16)
			.Register();
	}
}
