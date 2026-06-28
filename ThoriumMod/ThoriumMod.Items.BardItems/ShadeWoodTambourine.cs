using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class ShadeWoodTambourine : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<MovementSpeed>(1);
		Empowerments.AddInfo<JumpHeight>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 16;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 10;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 27, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShadeWoodTambourinePro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 0;
		}
		else
		{
			cost = 1;
		}
	}

	public override bool CanPlayInstrument(Player player)
	{
		if (player.altFunctionUse == 2 && player.ownedProjectileCounts[((ModItem)this).Item.shoot] == 1)
		{
			return true;
		}
		if (player.altFunctionUse != 2)
		{
			return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 1;
		}
		return false;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == ((ModItem)this).Item.shoot)
				{
					Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)projectile).Center, Vector2.Zero, ModContent.ProjectileType<ShadeWoodTambourinePro2>(), damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			return false;
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Tambourine>(), 1);
		obj.AddIngredient(1257, 8);
		obj.AddIngredient(911, 10);
		obj.AddTile(18);
		obj.Register();
	}
}
