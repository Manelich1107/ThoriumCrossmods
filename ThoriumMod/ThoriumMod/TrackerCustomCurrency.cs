using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod;

public class TrackerCustomCurrency : CustomCurrencySingleCoin
{
	public static readonly Color TrackerCustomCurrencyTextColor = Color.BlueViolet;

	public static readonly string TrackerCustomCurrencyTextKey = "Mods.ThoriumMod.Currencies.VanquisherMedal";

	public static int ID { get; private set; }

	public TrackerCustomCurrency(int coinItemID, long currencyCap)
		: base(coinItemID, currencyCap)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		base.CurrencyTextKey = Language.GetOrRegister(TrackerCustomCurrencyTextKey, (Func<string>)null).Key;
		base.CurrencyTextColor = TrackerCustomCurrencyTextColor;
	}

	public static void Register()
	{
		ID = CustomCurrencyManager.RegisterCurrency((CustomCurrencySystem)(object)new TrackerCustomCurrency(ModContent.ItemType<VanquisherMedal>(), 999L));
	}
}
