using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class PillPopper : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 52;
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 0;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item11;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PillPopperPro>();
		((ModItem)this).Item.shootSpeed = 10f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<Pill>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 2f);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void UseAnimation(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.reuseDelay = 32;
		}
		else
		{
			((ModItem)this).Item.reuseDelay = 0;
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Vector2 muzzleOffset = Vector2.Normalize(velocity) * 25f;
		if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
		{
			position += muzzleOffset;
		}
		if (player.altFunctionUse == 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<PillPopperPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		else
		{
			int shot = Main.rand.Next(3);
			if (player.GetThoriumPlayer().darkAura)
			{
				shot = Main.rand.Next(4);
			}
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<PillPopperPro>(), damage, knockback, ((Entity)player).whoAmI, 0f, (float)shot, 0f);
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePillPopper, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1344, 15);
		donatorRecipe.AddIngredient(324, 1);
		donatorRecipe.AddIngredient(2766, 5);
		donatorRecipe.AddIngredient(ModContent.ItemType<Pill>(), 100);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
