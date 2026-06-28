using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Consumable;

public class ManaDelight : CookFoodItem
{
	public static readonly int RestoredMana = 75;

	public override bool CanBeConsumedOutOfCombat => true;

	public static LocalizedText ManaTooltipText { get; private set; }

	public override void CookSetStaticDefaults()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SetParticleColors((Color[])(object)new Color[3]
		{
			new Color(255, 241, 89),
			new Color(232, 151, 19),
			new Color(157, 89, 201)
		});
		ManaTooltipText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "ManaTooltip", (Func<string>)null).WithFormatArgs(new object[1] { RestoredMana });
	}

	public override void CookSetDefaults()
	{
		fullStomachDuration = 1800;
		foodHealMana = 100;
		EatStyle = FoodEatStyle.Food;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 4, 0);
		((ModItem)this).Item.rare = 3;
	}

	public override void GetHealMana(Player player, bool quickHeal, ref int healValue)
	{
		healValue = Math.Max(20, (int)((float)(player.statManaMax2 * RestoredMana) / 100f));
	}

	public override void ModifyManaTooltip(Player player, ref string tooltip)
	{
		tooltip = ((object)ManaTooltipText).ToString();
	}
}
