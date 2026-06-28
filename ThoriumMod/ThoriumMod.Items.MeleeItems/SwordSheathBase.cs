using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.MeleeItems;

public abstract class SwordSheathBase : ThoriumItem
{
	public abstract SheathData SheathData { get; }

	public static LocalizedText SheathTooltipText { get; private set; }

	public virtual bool UsesDefaultTooltip => false;

	public override LocalizedText Tooltip
	{
		get
		{
			if (UsesDefaultTooltip)
			{
				return SheathTooltipText.WithFormatArgs(new object[2]
				{
					DamageMultiplierToString(),
					CooldownToString()
				});
			}
			return ((ModItem)this).Tooltip;
		}
	}

	protected int DamageMultiplierToString()
	{
		return (int)(SheathData.DamageMultiplier * 100f);
	}

	protected int CooldownToString()
	{
		return (int)Math.Round((double)SheathData.Cooldown / 60.0, 2);
	}

	public sealed override void SetStaticDefaults()
	{
		if (((ModItem)this).Item.waistSlot > -1)
		{
			Sets.IsABelt[((ModItem)this).Item.waistSlot] = true;
		}
		string category = "Common.Tooltips.";
		if (SheathTooltipText == null)
		{
			SheathTooltipText = ((ModType)this).Mod.GetLocalization(category + "Sheath", (Func<string>)null);
		}
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		accessoryType = AccessoryType.SwordSheath;
		((ModItem)this).Item.accessory = true;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public sealed override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().sheathTracker.SetActive(SheathData);
		SafeUpdateAccessory(player, hideVisual);
	}

	public virtual void SafeUpdateAccessory(Player player, bool hideVisual)
	{
	}
}
