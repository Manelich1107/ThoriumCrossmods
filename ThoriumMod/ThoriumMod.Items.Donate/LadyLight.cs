using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class LadyLight : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 22;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((ModItem)this).Item.mana = 10;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(4);
		((ModItem)this).Item.UseSound = SoundID.Item44;
		((ModItem)this).Item.buffType = ModContent.BuffType<LadyLightBuff>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LadyLightPro>();
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		base.ModifyTooltips(list);
		int index2 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Damage"))
			{
				index2 = m;
				break;
			}
		}
		list.Insert(index2 + 1, new TooltipLine(((ModType)this).Mod, "CritChance", "5% critical strike chance"));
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
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleLadysLight, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(501, 25);
		donatorRecipe.AddIngredient(502, 8);
		donatorRecipe.AddIngredient(520, 4);
		donatorRecipe.AddIngredient(526, 2);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
