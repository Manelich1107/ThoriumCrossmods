using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[LegacyName(new string[] { "AmberMinion" })]
public class PrehistoricAmberStaff : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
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
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(1);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<PrehistoricAmberStaffBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<PrehistoricAmberStaffTRexPro>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int dinoType;
		if (thoriumPlayer.minionPrehistoricAmberStaffShift == 0)
		{
			dinoType = ModContent.ProjectileType<PrehistoricAmberStaffTRexPro>();
			thoriumPlayer.minionPrehistoricAmberStaffShift = 1;
		}
		else
		{
			dinoType = ModContent.ProjectileType<PrehistoricAmberStaffPterosPro>();
			thoriumPlayer.minionPrehistoricAmberStaffShift = 0;
		}
		Projectile.NewProjectileDirect((IEntitySource)(object)source, Main.MouseWorld, velocity, dinoType, damage, knockback, Main.myPlayer, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.togglePrehistoricAmberStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3380, 12);
		donatorRecipe.AddIngredient(999, 2);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
