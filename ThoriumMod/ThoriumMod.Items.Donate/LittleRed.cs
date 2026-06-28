using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

public class LittleRed : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 118;
		((ModItem)this).Item.crit = 6;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.UseSound = SoundID.Item40;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-38f, 4f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useAmmo = 0;
		}
		else
		{
			((ModItem)this).Item.useAmmo = AmmoID.Bullet;
		}
		return base.CanUseItem(player);
	}

	public override void UseAnimation(Player player)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.UseSound = SoundID.Item71;
			((ModItem)this).Item.noUseGraphic = true;
			((ModItem)this).Item.autoReuse = false;
			player.channel = (((ModItem)this).Item.channel = true);
			((ModItem)this).Item.useAmmo = 0;
		}
		else
		{
			((ModItem)this).Item.UseSound = SoundID.Item40;
			((ModItem)this).Item.noUseGraphic = false;
			((ModItem)this).Item.autoReuse = true;
			player.channel = (((ModItem)this).Item.channel = false);
			((ModItem)this).Item.useAmmo = AmmoID.Bullet;
		}
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (type == 14)
		{
			type = ModContent.ProjectileType<LittleRedPro2>();
		}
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
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<LittleRedPro>(), (int)((float)damage * 0.33f), knockback * 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			return false;
		}
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(position + muzzleOffset, 4, 4, 115, velocity.X * 0.35f + Utils.NextFloat(Main.rand, 0f, 0.35f), velocity.Y * 0.35f + Utils.NextFloat(Main.rand, 0f, 0.35f), 125, default(Color), 1.75f);
			Main.dust[dust].noGravity = true;
		}
		if (((Entity)player).velocity.X != 0f || ((Entity)player).velocity.Y != 0f)
		{
			((Entity)player).velocity = ((Entity)player).velocity + -velocity * 0.35f;
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		return true;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleLittleRed, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe.AddIngredient(391, 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<Petal>(), 8);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleLittleRed, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(ModContent.ItemType<StrangePlating>(), 12);
		donatorRecipe2.AddIngredient(ModContent.ItemType<SteamBattery>(), 10);
		donatorRecipe2.AddIngredient(1198, 8);
		donatorRecipe2.AddIngredient(ModContent.ItemType<Petal>(), 8);
		donatorRecipe2.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe2.Register();
	}
}
