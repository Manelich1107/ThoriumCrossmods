using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Tiles;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class SpiritReforgedSupport : ModSupportModule
{
	private static Dictionary<int, PotionVatInfo> potionVatInfo;

	private static Dictionary<int, UndeadNPCInfo> undeadNPCInfo;

	public SpiritReforgedSupport()
		: base("SpiritReforged")
	{
	}

	public override void SafeLoad()
	{
		potionVatInfo = new Dictionary<int, PotionVatInfo>();
		undeadNPCInfo = new Dictionary<int, UndeadNPCInfo>();
	}

	public override void Unload()
	{
		potionVatInfo = null;
		undeadNPCInfo = null;
	}

	public override void PostSetupContent()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, PotionVatInfo> item in potionVatInfo)
		{
			PotionVatInfo potion = item.Value;
			AddPotionVat(potion.itemType, potion.potionColor, potion.isDecorative);
		}
		foreach (KeyValuePair<int, UndeadNPCInfo> item2 in undeadNPCInfo)
		{
			UndeadNPCInfo undead = item2.Value;
			AddUndead(undead.npcType, undead.excludeDeathAnim);
		}
		AddPotstiaryRecord(ModContent.TileType<BatPot>(), new int[3] { 0, 1, 2 }, "BatPot", 2, hidden: false, BatPotLootTable);
	}

	public static void RegisterPotionVat(int itemType, PotionVatInfo info)
	{
		if (potionVatInfo != null)
		{
			potionVatInfo[itemType] = info;
		}
	}

	public static void RegisterUndeadNPC(int npcType, UndeadNPCInfo info)
	{
		if (undeadNPCInfo != null)
		{
			undeadNPCInfo[npcType] = info;
		}
	}

	/// <summary>
	/// Attempts to register a potion to be compatible with Potion Vats, allowing them to be placed in decorative vats, and allowing certain potions to spawn in natural vats and provide their buffs when broken.
	/// </summary>
	/// <param name="itemType">Item ID of the potion to be registered.</param>
	/// <param name="potionColor">The color of the liquid when the potion is placed in the vat.</param>
	/// <param name="isDecorative">Whether the potion can be used in naturally-spawning vats or not.</param>
	private bool AddPotionVat(int itemType, Color potionColor, bool isDecorative)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return (bool)base.OtherMod.Call(new object[4] { "AddPotionVat", itemType, potionColor, isDecorative });
	}

	/// <summary>
	/// Attempts to register a NPC to receive bonus damage from players with the Safekeeper's Ring accessory.
	/// </summary>
	/// <param name="npcType">NPC ID to be registered as undead.</param>
	/// <param name="excludeDeathAnim">Whether the NPC should use the custom Safekeeper's Ring death animation or not.</param>
	private bool AddUndead(int npcType, bool excludeDeathAnim)
	{
		return (bool)base.OtherMod.Call(new object[3] { "AddUndead", npcType, excludeDeathAnim });
	}

	/// <summary>
	/// Attempts to register a Pot to be compatible with the Potstiary, adding them to the catalog.
	/// </summary>
	/// <param name="tileType">Tile ID of the Pot to be registered into the Potstiary.</param>
	/// <param name="styles"></param>
	/// <param name="nameKey">Unique identifier for the Pot.</param>
	/// <param name="rating">Defines the rarity of the Pot.</param>
	/// <param name="hidden">If the Pot should be hidden in the Potstiary until discovered.</param>
	/// <param name="lootTable">The custom loot table for the Pot.</param>
	private bool AddPotstiaryRecord(int tileType, int[] styles, string nameKey, byte rating, bool hidden, Action<int, ILoot> lootTable)
	{
		LocalizedText displayName = ((ModType)this).Mod.GetLocalization("SpiritReforgedSupport." + nameKey + ".DisplayName", (Func<string>)null);
		LocalizedText description = ((ModType)this).Mod.GetLocalization("SpiritReforgedSupport." + nameKey + ".Description", (Func<string>)null);
		return (bool)base.OtherMod.Call(new object[9]
		{
			"AddPotstiaryRecord",
			tileType,
			styles,
			"ThoriumMod" + nameKey,
			rating,
			hidden,
			lootTable,
			description,
			displayName
		});
	}

	private void BatPotLootTable(int type, ILoot loot)
	{
		loot.Add(ItemDropRule.NotScalingWithLuck(72, 1, 2, 10));
		IItemDropRule ammoRule = ItemDropRule.NotScalingWithLuck(278, 1, 25, 75);
		Chains.OnSuccess(ammoRule, ItemDropRule.NotScalingWithLuck(41, 1, 25, 75), false);
		IItemDropRule potionRule = ItemDropRule.NotScalingWithLuck(188, 1, 3, 6);
		Chains.OnSuccess(potionRule, ItemDropRule.NotScalingWithLuck(189, 1, 3, 6), false);
		IItemDropRule caveRule = ItemDropRule.NotScalingWithLuck(296, 1, 1, 1);
		Chains.OnSuccess(caveRule, ItemDropRule.NotScalingWithLuck(166, 1, 5, 10), false);
		IItemDropRule torchRule = ItemDropRule.NotScalingWithLuck(8, 1, 10, 15);
		loot.Add((IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ammoRule, potionRule, caveRule, torchRule));
	}
}
