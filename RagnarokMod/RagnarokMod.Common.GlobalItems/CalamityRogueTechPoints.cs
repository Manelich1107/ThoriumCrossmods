using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace RagnarokMod.Common.GlobalItems;

public class CalamityRogueTechPoints : GlobalItem
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	private static Mod calamity = ModLoader.GetMod("CalamityMod");

	private static Dictionary<string, int> rogue_armor_add_tech_points = new Dictionary<string, int>
	{
		{ "TitanHeartMask", 1 },
		{ "ForbiddenCirclet", 1 },
		{ "UmbraphileHood", 1 },
		{ "HydrothermicHeadRogue", 2 },
		{ "EmpyreanMask", 2 },
		{ "TarragonHeadRogue", 2 },
		{ "BloodflareHeadRogue", 2 },
		{ "GodSlayerHeadRogue", 2 },
		{ "AuricTeslaPlumedHelm", 2 }
	};

	public override bool AppliesToEntity(Item item, bool lateInstantiation)
	{
		return item.defense > 0;
	}

	public override void UpdateEquip(Item item, Player player)
	{
		if (item.defense > 0)
		{
			foreach (KeyValuePair<string, int> compareditem in rogue_armor_add_tech_points)
			{
				if (item.type == calamity.Find<ModItem>(compareditem.Key).Type)
				{
					ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
					thoriumPlayer.techPointsMax += compareditem.Value;
					break;
				}
			}
			if (item.type == calamity.Find<ModItem>("BloodflareHeadRogue").Type)
			{
				PlayerHelper.GetThoriumPlayer(player).techRechargeBonus = 15;
			}
			else if (item.type == calamity.Find<ModItem>("GodSlayerHeadRogue").Type)
			{
				PlayerHelper.GetThoriumPlayer(player).techRechargeBonus = 20;
			}
			else if (item.type == calamity.Find<ModItem>("AuricTeslaPlumedHelm").Type)
			{
				PlayerHelper.GetThoriumPlayer(player).techRechargeBonus = 30;
			}
		}
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod) && item.type == CatalystMod.Find<ModItem>("IntergelacticHeadRogue").Type)
		{
			PlayerHelper.GetThoriumPlayer(player).techRechargeBonus = 15;
			ThoriumPlayer thoriumPlayer2 = PlayerHelper.GetThoriumPlayer(player);
			thoriumPlayer2.techPointsMax += 2;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		if (item.defense <= 0)
		{
			return;
		}
		string tooltipText = "";
		foreach (KeyValuePair<string, int> compareditem in rogue_armor_add_tech_points)
		{
			if (item.type == calamity.Find<ModItem>(compareditem.Key).Type)
			{
				tooltipText = tooltipText + Language.GetTextValue("Mods.RagnarokMod.Compat.TechPoints") + " " + compareditem.Value;
				break;
			}
		}
		if (item.type == calamity.Find<ModItem>("BloodflareHeadRogue").Type)
		{
			tooltipText = tooltipText + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Recharge") + " 15%";
		}
		else if (item.type == calamity.Find<ModItem>("GodSlayerHeadRogue").Type)
		{
			tooltipText = tooltipText + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Recharge") + " 20%";
		}
		else if (item.type == calamity.Find<ModItem>("AuricTeslaPlumedHelm").Type)
		{
			tooltipText = tooltipText + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.Recharge") + " 30%";
		}
		Mod CatalystMod = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref CatalystMod) && item.type == CatalystMod.Find<ModItem>("IntergelacticHeadRogue").Type)
		{
			tooltipText = Language.GetTextValue("Mods.RagnarokMod.Compat.TechPoints") + " 2 " + Language.GetTextValue("Mods.RagnarokMod.Compat.Recharge") + " 15%";
		}
		if (!string.IsNullOrEmpty(tooltipText))
		{
			int index = tooltips.FindLastIndex((TooltipLine x) => x.Mod == "Terraria" && x.Name.StartsWith("Tooltip"));
			if (index == -1)
			{
				index = tooltips.Count - 1;
			}
			tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "TechPoints", tooltipText));
		}
	}
}
