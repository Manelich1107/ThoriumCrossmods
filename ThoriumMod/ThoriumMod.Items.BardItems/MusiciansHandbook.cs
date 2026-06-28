using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class MusiciansHandbook : ThoriumItem
{
	public static LocalizedText InstrumentPlaySpeedText { get; private set; }

	public override void SetStaticDefaults()
	{
		InstrumentPlaySpeedText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "InstrumentPlaySpeed", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accPitchHelper = true;
		int z = 3;
		for (int k = 3; k < 8 + player.extraAccessorySlots; k++)
		{
			if (player.armor[k].type == ModContent.ItemType<MusiciansHandbook>())
			{
				z = k;
			}
		}
		thoriumPlayer.musiciansHandbook += (float)(z - 3) * 0.25f;
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (!thoriumPlayer.accPitchHelper)
		{
			return;
		}
		int index3 = -1;
		for (int m = 0; m < list.Count; m++)
		{
			if (list[m].Name.Equals("Tooltip0"))
			{
				index3 = m;
				break;
			}
		}
		if (index3 != -1)
		{
			list.Insert(index3 + 3, new TooltipLine(((ModType)this).Mod, "InstrumentPlaySpeedText", InstrumentPlaySpeedText.Format(new object[1] { thoriumPlayer.musiciansHandbook * 100f })));
		}
	}
}
