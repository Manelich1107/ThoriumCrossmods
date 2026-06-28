using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class ValkyrieBlade : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.StaffMinionSlotsRequired[((ModItem)this).Item.type] = 2f;
	}

	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 38;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(6);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<ValkyrieBladeBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ValkyrieBladePro>();
	}

	public override bool CanUseItem(Player player)
	{
		return (float)player.maxMinions >= Sets.StaffMinionSlotsRequired[((ModItem)this).Item.type];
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
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleValkyrieBlade, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1225, 12);
		donatorRecipe.AddIngredient(547, 6);
		donatorRecipe.AddIngredient(549, 6);
		donatorRecipe.AddIngredient(548, 6);
		donatorRecipe.AddIngredient(521, 6);
		donatorRecipe.AddIngredient(520, 6);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
