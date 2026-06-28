using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Bronze;

[LegacyName(new string[] { "GorganGazeStaff" })]
public class GorgonGazeStaff : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 14;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GorgonGazeStaffPro>();
		((ModItem)this).Item.shootSpeed = 0.1f;
	}

	public override void HoldItem(Player player)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int pro = ModContent.ProjectileType<GorgonGazeStaffPro2>();
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			IEntitySource source = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
			if (player.ownedProjectileCounts[pro] < 1)
			{
				Projectile.NewProjectileDirect(source, ((Entity)player).Center, Vector2.Zero, pro, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == pro)
			{
				projectile.timeLeft = 10;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		int pro = ModContent.ProjectileType<GorgonGazeStaffPro2>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == pro)
			{
				projectile.ai[0] = 30f;
			}
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<BronzeAlloyFragments>(), 10);
		obj.AddTile(16);
		obj.Register();
	}
}
