using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class RedeemerStaff : ThoriumItem
{
	public static LocalizedText ChannelTimeText { get; private set; }

	public override void SetStaticDefaults()
	{
		ChannelTimeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ChannelTime", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 150;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.value = Item.buyPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = ThoriumSounds.Pulse;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<RedeemerStaffPro>();
		((ModItem)this).Item.shootSpeed = 0f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, -2f);
	}

	public override void UpdateInventory(Player player)
	{
		player.GetThoriumPlayer().redeem = true;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		player.GetThoriumPlayer();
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
		double channelValue = Math.Round((double)(240f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance)) / 60.0, 1);
		list.Insert(index3 + 2, new TooltipLine(((ModType)this).Mod, "HealerAmount", ChannelTimeText.Format(new object[2] { color, channelValue })));
	}
}
