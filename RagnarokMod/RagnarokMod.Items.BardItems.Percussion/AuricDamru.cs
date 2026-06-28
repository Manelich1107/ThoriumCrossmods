using System;
using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Percussion;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Sounds;

namespace RagnarokMod.Items.BardItems.Percussion;

public class AuricDamru : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<AttackSpeed>((byte)3, 0);
		base.Empowerments.AddInfo<LifeRegeneration>((byte)3, 0);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, 10f);
	}

	public override void SetBardDefaults()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 2000;
		((BardItem)this).InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.scale = 0.7f;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.UseSound = ThoriumSounds.Bongo;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AuricDamruShock>();
		((ModItem)this).Item.shootSpeed = 0f;
		((ModItem)this).Item.autoReuse = true;
		CalamityUtils.Calamity(((ModItem)this).Item).donorItem = true;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override bool CanPlayInstrument(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.shootSpeed = 17f;
		}
		else
		{
			((ModItem)this).Item.shootSpeed = 0f;
		}
		return ((BardItem)this).CanPlayInstrument(player);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<AuricDamruFlareBomb>(), (int)((float)damage * 1f), knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<AuricDamruShock>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void OnPlayInstrument(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int num = 50;
		for (int i = 0; i < num; i++)
		{
			Vector2 vector = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)num), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			Dust dust = Dust.NewDustPerfect(((Entity)player).Center + vector * 15f, 127, (Vector2?)(vector * 4f), 0, default(Color), 1f);
			dust.scale = 1.35f;
			dust.noGravity = true;
		}
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<AuricBar>(), 5);
		recipe.AddIngredient(ModContent.ItemType<Bongos>(), 1);
		recipe.AddTile<CosmicAnvil>();
		recipe.Register();
	}
}
