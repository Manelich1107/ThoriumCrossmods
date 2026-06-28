using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ArsenalStaff : ThoriumItem
{
	public const int MaxCount = 4;

	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 12;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<ArsenalStaffBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ArsenalStaffCounterPro>();
	}

	public override bool CanUseItem(Player player)
	{
		return player.ownedProjectileCounts[((ModItem)this).Item.shoot] < 4;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		Projectile.NewProjectileDirect((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleArsenalStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 12);
		donatorRecipe.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 10);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
