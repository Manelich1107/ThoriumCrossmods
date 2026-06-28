using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class BloodyPaganStaff : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.StaffMinionSlotsRequired[((ModItem)this).Item.type] = 2f;
	}

	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 72;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 60, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = SoundID.Item83;
		((ModItem)this).Item.buffType = ModContent.BuffType<BloodyPaganStaffBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<BloodyPaganStaffPro>();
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
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBloodyPaganStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(1225, 20);
		donatorRecipe.AddIngredient(ModContent.ItemType<CursedCloth>(), 20);
		donatorRecipe.AddIngredient(899, 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
