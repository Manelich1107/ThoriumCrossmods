using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class BeetleBlaster : ThoriumItem
{
	public static readonly int DamageReduction = 10;

	public static readonly int MovementReduction = 50;

	public static readonly int SaveAmmoChance = 25;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DamageReduction, MovementReduction, SaveAmmoChance });

	public override void SetDefaults()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 36;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 4;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 12, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.UseSound = SoundID.Item41;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-8f, 0f);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		velocity = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(8f));
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<BeetleBlasterPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(position + muzzleOffset, 4, 4, 14, velocity.X * 0.25f + Utils.NextFloat(Main.rand, 0f, 0.25f), velocity.Y * 0.25f + Utils.NextFloat(Main.rand, 0f, 0.25f), 125, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
		player.itemRotation += Utils.NextFloat(Main.rand, -0.1f, 0.1f);
		Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		player.GetThoriumPlayer().itemBeetleBlasterTimer = 20;
		return false;
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		return Main.rand.Next(100) >= SaveAmmoChance;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBeetleBlaster, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1929, 1);
		donatorRecipe.AddIngredient(2218, 6);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
