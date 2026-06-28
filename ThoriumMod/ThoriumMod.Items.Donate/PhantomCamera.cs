using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class PhantomCamera : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 48;
		((ModItem)this).Item.DamageType = DamageClass.Magic;
		((ModItem)this).Item.mana = 14;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PhantomCameraPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(6f, 0f);
	}

	public override bool? UseItem(Player player)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		SoundEngine.PlaySound(ref SoundID.Camera, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return base.UseItem(player);
	}

	public override void HoldItem(Player player)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int cameraType = ModContent.ProjectileType<PhantomCameraPro2>();
		if (player.ownedProjectileCounts[cameraType] < 1)
		{
			Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, cameraType, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == cameraType)
			{
				projectile.timeLeft = 2;
			}
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile((IEntitySource)(object)source, ((Entity)player).Center.X + (float)(((Entity)player).direction * 120), ((Entity)player).Center.Y, 0f, 0f, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(new Vector2(((Entity)player).Center.X - 2f + (float)(((Entity)player).direction * 26), ((Entity)player).Center.Y), 4, 4, 229, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 100, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePhantomCamera, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(38, 1);
		donatorRecipe.AddIngredient(530, 10);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 4);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
