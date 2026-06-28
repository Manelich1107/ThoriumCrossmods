using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "PheonixStaff" })]
public class PhoenixStaff : ShoulderGuardianItemBase
{
	public override int GuardianBuff => ModContent.BuffType<PhoenixStaffBuff>();

	public override int GuardianProj => ModContent.ProjectileType<PhoenixStaffPro>();

	public static LocalizedText RespawnTimeText { get; private set; }

	public static LocalizedText RespawnLifeText { get; private set; }

	public static int GetValue(int bonus)
	{
		return (int)(6f + (float)bonus * 1.5f);
	}

	public override void SafeSetStaticDefaults()
	{
		RespawnTimeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "RespawnTime", (Func<string>)null);
		RespawnLifeText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "RespawnLife", (Func<string>)null);
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.mana = 75;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = 8;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		base.ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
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
		string color = Utils.Hex3(new Color(90, 255, 90) * alpha);
		int value = GetValue(modPlayer.healBonus);
		list.Insert(index3, new TooltipLine(((ModType)this).Mod, "HealerAmount", RespawnLifeText.Format(new object[2] { color, value })));
		list.Insert(index3, new TooltipLine(((ModType)this).Mod, "HealerAmount2", RespawnTimeText.Format(new object[2] { color, value })));
	}
}
