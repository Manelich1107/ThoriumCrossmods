using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

public class LightBringerWarhammer : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 64;
		((ModItem)this).Item.mana = 35;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 34;
		((ModItem)this).Item.useAnimation = 34;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 8f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LightBringerWarhammerPro2>();
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-14f, 0f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse != 2)
		{
			mult = 0f;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useStyle = 5;
			((ModItem)this).Item.UseSound = SoundID.Item74;
			((ModItem)this).Item.noMelee = true;
		}
		else
		{
			((ModItem)this).Item.useStyle = 1;
			((ModItem)this).Item.UseSound = SoundID.Item1;
			((ModItem)this).Item.noMelee = false;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			int shield = ModContent.ProjectileType<LightBringerWarhammerPro>();
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == shield)
				{
					projectile.Kill();
				}
			}
			for (int l = 0; l < 4; l++)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, shield, (int)((float)damage * 0.8f), knockback, ((Entity)player).whoAmI, (float)l, 0f, 0f);
			}
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(((Entity)player).direction * 100), ((Entity)player).Center.Y + 16f, 0f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
