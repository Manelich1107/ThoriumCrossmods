using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.Misc;

[LegacyName(new string[] { "Guppy" })]
public class LilGuppy : ModItem
{
	public static LocalizedText QuestDescriptionText { get; private set; }

	public static LocalizedText QuestCatchLocationText { get; private set; }

	public override void SetStaticDefaults()
	{
		Sets.CanBePlacedOnWeaponRacks[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 2;
		QuestDescriptionText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "QuestDescription", (Func<string>)null);
		QuestCatchLocationText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "QuestCatchLocation", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.questItem = true;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.uniqueStack = true;
		((ModItem)this).Item.rare = -11;
	}

	public override bool IsQuestFish()
	{
		return true;
	}

	public override bool IsAnglerQuestAvailable()
	{
		return true;
	}

	public override void AnglerQuestChat(ref string description, ref string catchLocation)
	{
		description = ((object)QuestDescriptionText).ToString();
		catchLocation = ((object)QuestCatchLocationText).ToString();
	}
}
