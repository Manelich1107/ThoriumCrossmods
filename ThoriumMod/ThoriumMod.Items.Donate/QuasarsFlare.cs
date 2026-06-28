using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Projectiles;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "CelestialBow" })]
public class QuasarsFlare : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 220;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 25, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(ModContent.RarityType<BloodOrangeRarity>());
		((ModItem)this).Item.UseSound = SoundID.Item5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<QuasarsFlarePro>();
		((ModItem)this).Item.shootSpeed = 15f;
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
		isCheat = true;
	}

	public override bool CanConsumeAmmo(Item ammo, Player player)
	{
		return false;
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
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.itemQuasarsFlareCounter >= 9)
		{
			SoundEngine.PlaySound(ref SoundID.Item4, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity * 0.5f, ModContent.ProjectileType<QuasarsFlarePro2>(), (int)((float)damage * 1.5f), knockback * 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.itemQuasarsFlareCounter = 0;
		}
		else
		{
			Vector2 perturbedSpeed = Utils.RotatedByRandom(velocity, (double)MathHelper.ToRadians(4f));
			Projectile.NewProjectile((IEntitySource)(object)source, position, perturbedSpeed, ModContent.ProjectileType<QuasarsFlarePro>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			thoriumPlayer.itemQuasarsFlareCounter++;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleQuasarsFlare, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3029, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<InfernoEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<DeathEssence>(), 3);
		donatorRecipe.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		donatorRecipe.AddIngredient(3467, 20);
		donatorRecipe.AddIngredient(3459, 26);
		donatorRecipe.AddIngredient(3456, 26);
		donatorRecipe.AddIngredient(3457, 26);
		donatorRecipe.AddIngredient(3458, 26);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
