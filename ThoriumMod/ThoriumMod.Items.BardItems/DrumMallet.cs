using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class DrumMallet : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<JumpHeight>(1);
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = false;
	}

	public override void SetBardDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 9;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 30);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DrumMalletPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			int xOffset = ((((Entity)player).direction > 0) ? (-38) : 38) / 2;
			if (!Collision.CanHit(((Entity)player).Center, 1, 1, new Vector2(((Entity)player).Center.X - (float)xOffset, ((Entity)player).Center.Y), 1, 1))
			{
				velocity *= 0f;
			}
		}
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.altFunctionUse == 2)
		{
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == type)
				{
					projectile.Kill();
				}
			}
			return true;
		}
		return false;
	}

	public override void BardHoldItem(Player player)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (player.itemAnimation == 6 && player.altFunctionUse != 2)
		{
			IEntitySource source_ItemUse = player.GetSource_ItemUse(((ModItem)this).Item, (string)null);
			int xOffset = ((((Entity)player).direction > 0) ? (-38) : 38);
			Projectile.NewProjectile(source_ItemUse, ((Entity)player).Center.X - (float)xOffset, ((Entity)player).Center.Y, 0f, 0f, ModContent.ProjectileType<DrumMalletPro2>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
	}

	public override void ModifyInspirationCost(Player player, ref int cost)
	{
		if (player.altFunctionUse == 2)
		{
			cost = 5;
		}
		else
		{
			cost = 0;
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<Cloth>(), 6);
		obj.AddRecipeGroup(RecipeGroupID.Wood, 8);
		obj.AddTile(18);
		obj.Register();
	}
}
