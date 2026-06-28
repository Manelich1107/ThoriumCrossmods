using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class MastersLibram : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 24;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<MastersLibramBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<DummyDamage>();
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2)
		{
			mult = 0f;
		}
	}

	public override void UseAnimation(Player player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.UseSound = ((player.altFunctionUse == 2) ? SoundID.Item9 : SoundID.Item44);
	}

	public override float UseSpeedMultiplier(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			return 3.75f;
		}
		return 1f;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.altFunctionUse == 2)
		{
			thoriumPlayer.itemMasterLibramFade = 1.8f;
			MiscHelper.CycleEnum(ref thoriumPlayer.itemMasterLibramStage);
		}
		else
		{
			player.AddBuff(((ModItem)this).Item.buffType, 3600, true, false);
			int bookType = thoriumPlayer.itemMasterLibramStage switch
			{
				MastersLibramStage.Water => ModContent.ProjectileType<MastersLibramPro1>(), 
				MastersLibramStage.CursedFlame => ModContent.ProjectileType<MastersLibramPro4>(), 
				MastersLibramStage.Ichor => ModContent.ProjectileType<MastersLibramPro6>(), 
				MastersLibramStage.Crystal => ModContent.ProjectileType<MastersLibramPro5>(), 
				MastersLibramStage.Shadow => ModContent.ProjectileType<MastersLibramPro3>(), 
				MastersLibramStage.Death => ModContent.ProjectileType<MastersLibramPro2>(), 
				_ => 0, 
			};
			if (bookType > 0)
			{
				Projectile.NewProjectileDirect((IEntitySource)(object)source, Main.MouseWorld, velocity, bookType, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f).originalDamage = ((ModItem)this).Item.damage;
			}
		}
		return false;
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleMastersLibram, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(531, 1);
		donatorRecipe.AddIngredient(1332, 10);
		donatorRecipe.AddIngredient(502, 12);
		donatorRecipe.AddIngredient(267, 1);
		donatorRecipe.AddIngredient(154, 10);
		donatorRecipe.AddIngredient(148, 1);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
		Recipe donatorRecipe2 = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleMastersLibram, ((ModItem)this).Type);
		donatorRecipe2.AddIngredient(531, 1);
		donatorRecipe2.AddIngredient(522, 10);
		donatorRecipe2.AddIngredient(502, 12);
		donatorRecipe2.AddIngredient(267, 1);
		donatorRecipe2.AddIngredient(154, 10);
		donatorRecipe2.AddIngredient(148, 1);
		donatorRecipe2.AddTile(134);
		donatorRecipe2.Register();
	}
}
