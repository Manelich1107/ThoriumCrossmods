using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class HeavensGate : ThoriumItem
{
	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { HolyGlare.EnemyDamageTakenIncrease });

	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 24;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 20;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 10;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item92;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<HeavensGatePro>();
		((ModItem)this).Item.shootSpeed = 6f;
	}

	public override bool? UseItem(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ((ModItem)this).Item.UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return base.UseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		player.ChangeDir(Math.Sign(velocity.X));
		for (int k = 0; k < 3; k++)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(-30 * ((Entity)player).direction) + (float)Main.rand.Next(-30, 31), ((Entity)player).Center.Y + (float)Main.rand.Next(-20, 16), velocity.X, velocity.Y, type, (int)((float)damage * 0.75f), knockback, ((Entity)player).whoAmI, (float)Main.rand.Next(5), 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleHeavensGate, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3783, 2);
		donatorRecipe.AddIngredient(ModContent.ItemType<PharaohsBreath>(), 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
