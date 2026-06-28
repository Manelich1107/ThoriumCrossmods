using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "PhantomCannon" })]
public class PhantomArmCannon : ThoriumItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.damage = 50;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((ModItem)this).Item.channel = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.shoot = 134;
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.useAmmo = AmmoID.Rocket;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			player.channel = (((ModItem)this).Item.channel = false);
			((ModItem)this).Item.reuseDelay = 30;
			((ModItem)this).Item.noUseGraphic = false;
			return;
		}
		((ModItem)this).Item.noUseGraphic = true;
		player.channel = (((ModItem)this).Item.channel = true);
		if (player.GetThoriumPlayer().itemPhantomArmCannon)
		{
			((ModItem)this).Item.reuseDelay = 30;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 12;
		}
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
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item33, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.1f, ModContent.ProjectileType<PhantomArmCannonPro5>(), (int)((float)damage * 1.5f), knockback * 2f, ((Entity)player).whoAmI, Main.MouseWorld.X, Main.MouseWorld.Y, 0f);
		}
		else
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<PhantomArmCannonPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePhantomCannon, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3261, 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 8);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
