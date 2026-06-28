using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Spawn;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "PrismaticSpray" })]
public class WondrousWand : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 56;
		((ModItem)this).Item.mana = 14;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 24;
		((ModItem)this).Item.useAnimation = 24;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item34;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyPro>();
		((ModItem)this).Item.shootSpeed = 8f;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem == ((ModItem)this).Item)
		{
			return;
		}
		if (player.altFunctionUse == 2)
		{
			mult = 0f;
			return;
		}
		float newMult = player.GetThoriumPlayer().itemWondrousWandStage switch
		{
			WondrousWandStage.Fire => 1f, 
			WondrousWandStage.Ice => 0.5f, 
			WondrousWandStage.Shadow => 0.5f, 
			WondrousWandStage.Ichor => 2f, 
			WondrousWandStage.CursedFlame => 0.5f, 
			_ => -1f, 
		};
		if (newMult >= 0f)
		{
			mult = newMult;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item9;
			return;
		}
		switch (player.GetThoriumPlayer().itemWondrousWandStage)
		{
		case WondrousWandStage.Fire:
			((ModItem)this).Item.UseSound = SoundID.Item43;
			break;
		case WondrousWandStage.Ice:
			((ModItem)this).Item.UseSound = SoundID.Item24;
			break;
		case WondrousWandStage.Shadow:
			((ModItem)this).Item.UseSound = SoundID.Item13;
			break;
		case WondrousWandStage.Ichor:
			((ModItem)this).Item.UseSound = SoundID.Item21;
			break;
		case WondrousWandStage.CursedFlame:
			((ModItem)this).Item.UseSound = SoundID.Item34;
			break;
		}
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 3f;
		}
		return player.GetThoriumPlayer().itemWondrousWandStage switch
		{
			WondrousWandStage.Fire => 1f, 
			WondrousWandStage.Ice => 2f, 
			WondrousWandStage.Shadow => 2f, 
			WondrousWandStage.Ichor => 0.5f, 
			WondrousWandStage.CursedFlame => 3f, 
			_ => 0.75f, 
		};
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 20f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			thoriumPlayer.itemWondrousWandFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemWondrousWandStage);
		}
		else
		{
			ThoriumPlayer thoriumPlayer2 = player.GetThoriumPlayer();
			if (thoriumPlayer2.itemWondrousWandStage == WondrousWandStage.Fire)
			{
				int numberProjectiles = 5;
				for (int i = 0; i < numberProjectiles; i++)
				{
					Vector2 perturbedSpeed = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(10f));
					float scale = 1f - Utils.NextFloat(Main.rand) * 0.3f;
					perturbedSpeed *= scale;
					Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<WondrousWandPro1>(), (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				}
			}
			else if (thoriumPlayer2.itemWondrousWandStage == WondrousWandStage.Ice)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.75f, ModContent.ProjectileType<WondrousWandPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			else if (thoriumPlayer2.itemWondrousWandStage == WondrousWandStage.Shadow)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<WondrousWandPro3>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			else if (thoriumPlayer2.itemWondrousWandStage == WondrousWandStage.Ichor)
			{
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.5f, ModContent.ProjectileType<WondrousWandPro4>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
			else if (thoriumPlayer2.itemWondrousWandStage == WondrousWandStage.CursedFlame)
			{
				velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(5f));
				Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.25f, ModContent.ProjectileType<WondrousWandPro5>(), (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePrismaticSpray, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SoulofPlight>(), 8);
		donatorRecipe.AddIngredient(2161, 1);
		donatorRecipe.AddIngredient(522, 15);
		donatorRecipe.AddIngredient(521, 10);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePrismaticSpray, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe2.AddIngredient(ModContent.ItemType<SoulofPlight>(), 8);
		donatorRecipe2.AddIngredient(2161, 1);
		donatorRecipe2.AddIngredient(1332, 15);
		donatorRecipe2.AddIngredient(521, 10);
		donatorRecipe2.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe2.Register();
	}
}
