using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "AncientTome" })]
public class Revivify : ThoriumItem
{
	public static readonly int ReviveRatio = 5;

	public static LocalizedText ChannelTimeText { get; private set; }

	public override void SetStaticDefaults()
	{
		ChannelTimeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ChannelTime", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 250;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.UseSound = ThoriumSounds.Pulse;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RevivifyPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-4f, 0f);
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().revivify = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		float alpha = (float)(int)Main.mouseTextColor / 255f;
		string color = Utils.Hex3(new Color(175, 255, 175) * alpha);
		string color2 = Utils.Hex3(new Color(90, 255, 90) * alpha);
		int reviveAmount = ReviveRatio + modPlayer.healBonus;
		double channelValue = Math.Round((double)(300f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)) / 60.0, 1);
		list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", ChannelTimeText.Format(new object[4] { color, channelValue, color2, reviveAmount })));
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(531, 1);
		obj.AddIngredient(ModContent.ItemType<SolarPebble>(), 10);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 10);
		obj.AddIngredient(1225, 10);
		obj.AddTile(134);
		obj.Register();
	}
}
