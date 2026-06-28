using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.HealerPro.Other;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.Donate;

namespace RagnarokMod.Items.HealerItems.Other;

public class VerdurantBloom : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.damage = 150;
		base.healType = (HealType)1;
		base.healAmount = 2;
		base.healDisplay = true;
		base.isHealer = true;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.UseSound = SoundID.Item32;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<VerdurantBloomPro>();
		((ModItem)this).Item.shootSpeed = 22f;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 newVelocity = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(-21f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity.X, newVelocity.Y, ModContent.ProjectileType<VerdurantBloomPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity2 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(-14f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity2.X, newVelocity2.Y, ModContent.ProjectileType<VerdurantBloomPro3>(), 0, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity3 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(-7f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity3.X, newVelocity3.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity4 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(0f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity4.X, newVelocity4.Y, ModContent.ProjectileType<VerdurantBloomPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity5 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(7f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity5.X, newVelocity5.Y, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity6 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(14f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity6.X, newVelocity6.Y, ModContent.ProjectileType<VerdurantBloomPro3>(), 0, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		Vector2 newVelocity7 = Utils.RotatedBy(velocity, (double)MathHelper.ToRadians(21f), default(Vector2));
		Projectile.NewProjectile((IEntitySource)(object)source, position.X, position.Y, newVelocity7.X, newVelocity7.Y, ModContent.ProjectileType<VerdurantBloomPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		return false;
	}

	public override void AddRecipes()
	{
		Recipe recipe = ((ModItem)this).CreateRecipe(1);
		recipe.AddIngredient(ModContent.ItemType<UelibloomBar>(), 12);
		recipe.AddIngredient(ModContent.ItemType<BalanceBloom>(), 1);
		recipe.AddTile(412);
		recipe.Register();
	}
}
