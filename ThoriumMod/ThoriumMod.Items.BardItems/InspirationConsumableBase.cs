using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public abstract class InspirationConsumableBase : BardItem
{
	public static readonly int InspirationNoteDropChanceIncrease = 1;

	public static readonly float EmpowermentDurationIncrease = 1.25f;

	/// <summary>
	/// If the minimum inspiration requirement tooltip should show 
	/// </summary>
	public virtual bool ShowInspirationRequirementTooltip => true;

	/// <summary>
	/// How much inspiration is required to use this
	/// </summary>
	public virtual int InspirationBase => 10;

	/// <summary>
	/// How much inspiration it provides in total (not counting base or previous tiers)
	/// </summary>
	public virtual int InspirationIncreaseTotal => 10;

	/// <summary>
	/// How much inspiration it provides on one use. Also appears as CombatText
	/// </summary>
	public virtual int InspirationIncreasePerUse => 1;

	/// <summary>
	/// Color for the CombatText that appears on use
	/// </summary>
	public virtual Color CombatTextColor => new Color(165, 255, 185);

	/// <summary>
	/// Total inspiration it gives including base and previous tiers
	/// </summary>
	public int InspirationTotal => InspirationBase + InspirationIncreaseTotal;

	public override bool CanChangePitch => false;

	public override LocalizedText Tooltip => TooltipText.WithFormatArgs(new object[4] { InspirationIncreasePerUse, InspirationTotal, InspirationNoteDropChanceIncrease, EmpowermentDurationIncrease });

	public static LocalizedText InspirationRequirementText { get; private set; }

	public static LocalizedText TooltipText { get; private set; }

	public override void SetStaticDefaults()
	{
		string category = ((ModItem)this).LocalizationCategory + ".InspirationConsumable.";
		if (TooltipText == null)
		{
			TooltipText = ((ModType)this).Mod.GetLocalization(category + "Tooltip", (Func<string>)null);
		}
		if (InspirationRequirementText == null)
		{
			InspirationRequirementText = ((ModType)this).Mod.GetLocalization(category + "InspirationRequirement", (Func<string>)null);
		}
		((ModItem)this).Item.ResearchUnlockCount = 10;
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = false;
	}

	public override void BardModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		if (ShowInspirationRequirementTooltip)
		{
			int index = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("Tooltip0"));
			if (index != -1)
			{
				tooltips.Insert(index, new TooltipLine(((ModType)this).Mod, "InspirationRequirement", InspirationRequirementText.Format(new object[1] { InspirationBase })));
			}
		}
	}

	public override void SetBardDefaults()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.maxStack = InspirationIncreaseTotal;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.UseSound = SoundID.Item9;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 4;
	}

	public static bool CanBeUsed(InspirationConsumableBase modItem, Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.bardResourceMax >= modItem.InspirationBase && thoriumPlayer.bardResourceMax < modItem.InspirationTotal)
		{
			return modItem.InspirationIncreasePerUse > 0;
		}
		return false;
	}

	public static void GetConsumeParameters(InspirationConsumableBase modItem, Player player, out int count, out int total)
	{
		count = 0;
		total = modItem.InspirationIncreaseTotal;
		if (modItem.InspirationIncreasePerUse != 0)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.bardResourceMax >= modItem.InspirationTotal)
			{
				count = total;
			}
			else if (thoriumPlayer.bardResourceMax >= modItem.InspirationBase)
			{
				count = thoriumPlayer.bardResourceMax - modItem.InspirationBase;
			}
		}
	}

	public override bool? BardUseItem(Player player)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (CanBeUsed(this, player))
		{
			CombatText.NewText(((Entity)player).Hitbox, CombatTextColor, InspirationIncreasePerUse, false, false);
			if (base.PlayedSound.HasValue)
			{
				SoundStyle value = base.PlayedSound.Value;
				SoundEngine.PlaySound(ref value, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			}
			thoriumPlayer.bardResourceMax += InspirationIncreasePerUse;
			return true;
		}
		return null;
	}
}
