using CalamityMod;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Buffs;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class ElementalReaper : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 180;
		base.scytheSoulCharge = 2;
		((Entity)((ModItem)this).Item).width = 73;
		((Entity)((ModItem)this).Item).height = 88;
		((ModItem)this).Item.value = Item.sellPrice(0, 28, 0, 0);
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ElementalReaperPro>();
		((ModItem)this).Item.shootSpeed = 0.1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).rightClickListener = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer ragnarokplayer = player.GetRagnarokModPlayer();
		if (player.altFunctionUse == 2 && ragnarokplayer.elementalReaperCD == 0)
		{
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, Vector2.Zero, ModContent.ProjectileType<ElementalBuff>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			player.AddBuff(ModContent.BuffType<ElementalScytheCooldown>(), 1200, true, false);
			ragnarokplayer.elementalReaperCD = 1200;
		}
		else if (player.altFunctionUse != 2)
		{
			Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Vector2 vel1 = default(Vector2);
			((Vector2)(ref vel1))._002Ector(10f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel1, ModContent.ProjectileType<ElementalReaperPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Vector2 vel2 = default(Vector2);
			((Vector2)(ref vel2))._002Ector(0f, 10f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel2, ModContent.ProjectileType<ElementalReaperPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Vector2 vel3 = default(Vector2);
			((Vector2)(ref vel3))._002Ector(-10f, 0f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel3, ModContent.ProjectileType<ElementalReaperPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
			Vector2 vel4 = default(Vector2);
			((Vector2)(ref vel4))._002Ector(0f, -10f);
			Projectile.NewProjectileDirect((IEntitySource)(object)source, position, vel4, ModContent.ProjectileType<ElementalReaperPro2>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		return false;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<TerraScythe>(), 1).AddIngredient(3467, 5)
			.AddIngredient(ModContent.ItemType<LifeAlloy>(), 5)
			.AddIngredient(ModContent.ItemType<CelestialFragment>(), 10)
			.AddTile(412)
			.Register();
	}
}
