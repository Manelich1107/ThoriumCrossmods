using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Icy;

[LegacyName(new string[] { "IcyBandana" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class IcyHeadgear : ModItem
{
	public static LocalizedText SetBonusText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
		SetBonusText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "SetBonus", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 22;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 50);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.defense = 2;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<IcyMail>())
		{
			return legs.type == ModContent.ItemType<IcyGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		player.setBonus = ((object)SetBonusText).ToString();
		player.GetThoriumPlayer().setIcy = true;
		int icyArmorEffect1 = ModContent.ProjectileType<IcyArmorEffect1>();
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[icyArmorEffect1] < 1)
		{
			Projectile.NewProjectile(((Entity)player).GetSource_FromThis("setIcy"), ((Entity)player).Center, Vector2.Zero, icyArmorEffect1, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<IcyShard>(), 4);
		obj.AddTile(18);
		obj.Register();
	}
}
