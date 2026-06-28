using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Consumable;

public abstract class CookFoodItem : FoodItemBase
{
	public const int DEFAULT_FULLSTOMACH_DURATION = 2700;

	public const int DEFAULT_WELLFED_DURATION = 18000;

	public const int BASIC_WELLFED_DURATION = 7200;

	protected int foodHealLife;

	protected int foodHealMana;

	protected int fullStomachDuration = 2700;

	protected int wellFedType;

	protected int wellFedDuration = 18000;

	private static int[] wellFedTierlist;

	public static LocalizedText OutOfCombatText { get; private set; }

	public static LocalizedText WillMakeFullText { get; private set; }

	public static LocalizedText EatWhileFullText { get; private set; }

	public virtual bool CanBeConsumedOutOfCombat => false;

	public override void Load()
	{
		if (wellFedTierlist == null)
		{
			string category = "Common.Tooltips.CookFood.";
			if (OutOfCombatText == null)
			{
				OutOfCombatText = ((ModType)this).Mod.GetLocalization(category + "OutOfCombat", (Func<string>)null);
			}
			if (WillMakeFullText == null)
			{
				WillMakeFullText = ((ModType)this).Mod.GetLocalization(category + "WillMakeFull", (Func<string>)null);
			}
			if (EatWhileFullText == null)
			{
				EatWhileFullText = ((ModType)this).Mod.GetLocalization(category + "EatWhileFull", (Func<string>)null);
			}
			wellFedTierlist = new int[3] { 26, 206, 207 };
		}
	}

	public override void Unload()
	{
		wellFedTierlist = null;
	}

	public sealed override void SafeSetStaticDefaults()
	{
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 30;
		CookSetStaticDefaults();
	}

	public virtual void CookSetStaticDefaults()
	{
	}

	public sealed override void SafeSetDefaults()
	{
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		CookSetDefaults();
	}

	public virtual void CookSetDefaults()
	{
	}

	public virtual void EatFood(Player player, bool quickEat)
	{
	}

	public virtual void ModifyLifeTooltip(Player player, ref string tooltip)
	{
	}

	public virtual void ModifyManaTooltip(Player player, ref string tooltip)
	{
	}

	public sealed override bool? UseItem(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (thoriumPlayer.fullStomach || (!thoriumPlayer.OutOfCombat && !CanBeConsumedOutOfCombat))
		{
			player.itemAnimation = 0;
			return null;
		}
		return true;
	}

	public override void OnConsumeItem(Player player)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		bool quickEat = thoriumPlayer.quickEating;
		SoundEngine.PlaySound(ref ((ModItem)this).Item.UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		if (foodHealMana > 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 15, (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 255, default(Color), 1.5f).noGravity = true;
			}
		}
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			player.HealLife(FoodHealLife(player, quickEat));
			player.HealMana(FoodHealMana(player, quickEat));
			EatFood(player, quickEat);
			ApplyWellFed(player);
			int duration = fullStomachDuration;
			if (thoriumPlayer.accMetabolicPills)
			{
				float durationDecrease = 1f - (float)MetabolicPills.DurationDecrease / 100f;
				duration = (int)((float)fullStomachDuration * durationDecrease);
			}
			if (quickEat)
			{
				duration *= 2;
			}
			player.AddBuff(ModContent.BuffType<FullStomach>(), duration, true, false);
		}
	}

	/// <summary>
	/// Smartly applies the given "well fed" buff.
	/// <br />If player does not have a "well fed" buff, it applies it.
	/// <br />If player has a higher tier one, it doesn't apply it.
	/// <br />If player has same tier one but it has longer remaining time than the to-be-applied duration, it doesn't apply it.
	/// </summary>
	private void ApplyWellFed(Player player)
	{
		if (wellFedType <= 0 || wellFedDuration <= 0)
		{
			return;
		}
		int highestIndex = -1;
		int buffIndex = -1;
		for (int i = wellFedTierlist.Length - 1; i >= 0; i--)
		{
			buffIndex = player.FindBuffIndex(wellFedTierlist[i]);
			if (buffIndex > -1)
			{
				highestIndex = i;
				break;
			}
		}
		int toBeAppliedIndex = Array.IndexOf(wellFedTierlist, wellFedType);
		if (toBeAppliedIndex < highestIndex)
		{
			return;
		}
		int duration = wellFedDuration;
		if (buffIndex > -1 && toBeAppliedIndex == highestIndex)
		{
			int remainingTime = player.buffTime[buffIndex];
			if (remainingTime > wellFedDuration)
			{
				duration = remainingTime;
			}
		}
		player.AddBuff(wellFedType, duration, true, false);
	}

	public int FoodHealLife(Player player, bool quickEat = false)
	{
		int healValue = foodHealLife;
		ItemLoader.GetHealLife(((ModItem)this).Item, player, quickEat, ref healValue);
		PlayerLoader.GetHealLife(player, ((ModItem)this).Item, quickEat, ref healValue);
		return Math.Max(healValue, 0);
	}

	public int FoodHealMana(Player player, bool quickHeal = false)
	{
		int healValue = foodHealMana;
		ItemLoader.GetHealMana(((ModItem)this).Item, player, quickHeal, ref healValue);
		PlayerLoader.GetHealMana(player, ((ModItem)this).Item, quickHeal, ref healValue);
		return Math.Max(healValue, 0);
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		int oocIndex = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip"));
		if (oocIndex != -1)
		{
			if (!CanBeConsumedOutOfCombat)
			{
				tooltips.Insert(oocIndex + 1, new TooltipLine(((ModType)this).Mod, "OutOfCombat", ((object)OutOfCombatText).ToString()));
			}
			if (foodHealLife > 0)
			{
				string lifeTooltip = Language.GetTextValue("CommonItemTooltip.RestoresLife", (object)FoodHealLife(player));
				ModifyLifeTooltip(player, ref lifeTooltip);
				tooltips.Insert(oocIndex, new TooltipLine(((ModType)this).Mod, "FoodHealLife", lifeTooltip));
			}
			if (foodHealMana > 0)
			{
				string manaTooltip = Language.GetTextValue("CommonItemTooltip.RestoresMana", (object)FoodHealMana(player));
				ModifyManaTooltip(player, ref manaTooltip);
				tooltips.Insert(oocIndex, new TooltipLine(((ModType)this).Mod, "FoodHealMana", manaTooltip));
			}
		}
		int index = tooltips.FindLastIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.StartsWith("Tooltip"));
		if (index != -1)
		{
			tooltips.Insert(++index, new TooltipLine(((ModType)this).Mod, "FoodFullDuration", WillMakeFullText.Format(new object[1] { Lang.LocalizedDuration(new TimeSpan(0, 0, (thoriumPlayer.accMetabolicPills ? ((int)((float)fullStomachDuration * 0.8f)) : fullStomachDuration) / 60), false, false) })));
			if (thoriumPlayer.fullStomach)
			{
				tooltips.Insert(++index, new TooltipLine(((ModType)this).Mod, "FoodFullWarning", ((object)EatWhileFullText).ToString())
				{
					OverrideColor = new Color(190, 120, 120)
				});
			}
		}
	}
}
