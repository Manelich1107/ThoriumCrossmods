using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class ShadowOrbStaff : ThoriumItem
{
	public static LocalizedText SpecialTooltipText { get; private set; }

	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
		SpecialTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SpecialTooltip", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 90;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 0f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(10);
		((ModItem)this).Item.UseSound = SoundID.Item88;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ShadowOrb>();
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse != 2)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<ShadowOrb>()] < 1 + player.maxMinions;
		}
		return true;
	}

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
		if (Main.HoverItem != ((ModItem)this).Item && player.altFunctionUse == 2)
		{
			mult = 0f;
		}
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse != 2)
		{
			position = Main.MouseWorld;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.altFunctionUse != 2)
		{
			return true;
		}
		int orbType = ModContent.ProjectileType<ShadowOrb>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile projectile = Main.projectile[i];
			if (((Entity)projectile).active && projectile.owner == ((Entity)player).whoAmI && projectile.type == orbType)
			{
				projectile.ai[0] = 1f;
				projectile.NetSync();
			}
		}
		return false;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index = list.Count;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.StartsWith("Tooltip"))
			{
				index = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(200, 125, 255) * alpha);
		int maxOrbs = 1 + player.maxMinions;
		list.Insert(index, new TooltipLine(((ModType)this).Mod, "SpecialTooltip", SpecialTooltipText.Format(new object[2] { color, maxOrbs })));
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleShadowOrbStaff, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<aDarksteelAlloy>(), 8);
		donatorRecipe.AddIngredient(ModContent.ItemType<DarkMatter>(), 6);
		donatorRecipe.AddIngredient(3459, 10);
		donatorRecipe.AddIngredient(3457, 10);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
