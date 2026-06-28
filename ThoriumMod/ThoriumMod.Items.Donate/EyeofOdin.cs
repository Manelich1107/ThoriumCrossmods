using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "OdinsEye" })]
public class EyeofOdin : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 44;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<EyeofOdinBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<EyeofOdinPro>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		Projectile.NewProjectileDirect((IEntitySource)(object)source, Main.MouseWorld, velocity, type, damage, knockback, Main.myPlayer, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleEyeofOdin, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<ThoriumBar>(), 14);
		donatorRecipe.AddIngredient(ModContent.ItemType<ConcentratedThorium>(), 5);
		donatorRecipe.AddIngredient(520, 2);
		donatorRecipe.AddIngredient(521, 2);
		donatorRecipe.AddTile(ModContent.TileType<SoulForgeNew>());
		donatorRecipe.Register();
	}
}
