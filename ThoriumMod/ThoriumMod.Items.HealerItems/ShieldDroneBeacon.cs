using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class ShieldDroneBeacon : ShoulderGuardianItemBase
{
	public static readonly int ShieldMax = 5;

	public static readonly int ShieldTotal = 25;

	public override int GuardianBuff => ModContent.BuffType<ShieldDroneBeaconBuff>();

	public override int GuardianProj => ModContent.ProjectileType<ShieldDroneBeaconPro>();

	public static LocalizedText ShieldAmountNoneText { get; private set; }

	public static LocalizedText ShieldAmountText { get; private set; }

	public static LocalizedText ShieldAmountMaxText { get; private set; }

	public override void SafeSetStaticDefaults()
	{
		ShieldAmountNoneText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ShieldAmountNone", (Func<string>)null);
		ShieldAmountText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ShieldAmount", (Func<string>)null);
		ShieldAmountMaxText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ShieldAmountMax", (Func<string>)null);
	}

	public override void SafeSetDefaults()
	{
		((ModItem)this).Item.mana = 50;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = 8;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		base.ModifyTooltips(list);
		Player player = Main.LocalPlayer;
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.healBonus == 0)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ShieldAmount", ShieldAmountNoneText.Format(new object[1] { ShieldTotal })));
		}
		else if (thoriumPlayer.healBonus > 0 && thoriumPlayer.healBonus < ShieldMax)
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ShieldAmount", ShieldAmountText.Format(new object[2] { thoriumPlayer.healBonus, ShieldTotal })));
		}
		else
		{
			list.Insert(index3 + 1, new TooltipLine(((ModType)this).Mod, "ShieldAmount", ShieldAmountMaxText.Format(new object[2] { ShieldMax, ShieldTotal })));
		}
	}
}
