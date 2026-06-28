using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using RagnarokMod.ChatTags;
using RagnarokMod.ILEditing;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace RagnarokMod.Common.GlobalItems;

public class TweakToolTips : GlobalItem
{
	private static Mod calamity = ModLoader.GetMod("CalamityMod");

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		int lastTooltipIndex = -1;
		for (int i = 0; i < tooltips.Count; i++)
		{
			if (tooltips[i].Name.StartsWith("Tooltip"))
			{
				lastTooltipIndex = i;
			}
		}
		HashSet<int> buffIdsInTooltip = new HashSet<int>();
		foreach (TooltipLine tooltip in tooltips)
		{
			List<TextSnippet> snippets = ChatManager.ParseMessage(tooltip.Text, Color.White);
			foreach (TextSnippet snippet in snippets)
			{
				if (snippet is RagnarokBuffTagHandler.Snippet buffSnippet)
				{
					buffIdsInTooltip.Add(buffSnippet.BuffId);
				}
			}
		}
		if (buffIdsInTooltip.Count == 0 || lastTooltipIndex == -1)
		{
			return;
		}
		bool foundDebuff = false;
		bool showHint = false;
		foreach (int buffId in buffIdsInTooltip)
		{
			string tooltipKey = ((buffId < BuffID.Count) ? ("Mods.Terraria.Buffs." + BuffID.Search.GetName(buffId) + ".ItemTooltip") : $"Mods.{((ModType)BuffLoader.GetBuff(buffId)).Mod.Name}.Buffs.{((ModType)BuffLoader.GetBuff(buffId)).Name}.ItemTooltip");
			if (Language.Exists(tooltipKey) && !string.IsNullOrWhiteSpace(Language.GetTextValue(tooltipKey)))
			{
				foundDebuff = true;
				if (!PlayerInput.Triggers.Current.SmartCursor)
				{
					showHint = true;
					break;
				}
				tooltips.Add(new TooltipLine(((ModType)this).Mod, "RagnarokMod:AltExpand" + buffId, $"[rbuff:{buffId}]\n{Language.GetTextValue(tooltipKey)}"));
			}
		}
		if (showHint)
		{
			string key = PlayerInput.CurrentProfile.InputModes[(InputMode)0].KeyStatus["SmartCursor"].First().ToString();
			TooltipLine hint = new TooltipLine(((ModType)this).Mod, "RagnarokMod:AltHint", "Hold " + key + " to see buff information");
			hint.OverrideColor = new Color(170, 170, 170);
			tooltips.Add(hint);
		}
		else if (foundDebuff)
		{
			foreach (TooltipLine t in tooltips)
			{
				if (t.Name.Contains("Tooltip") && !t.Name.Contains("AltExpand"))
				{
					t.Hide();
				}
			}
		}
		if (item.type == calamity.Find<ModItem>("TheCommunity").Type)
		{
			for (int j = 0; j < tooltips.Count; j++)
			{
				if (tooltips[j].Text.Contains("Power"))
				{
					tooltips[j].Text = Regex.Replace(tooltips[j].Text, "\\d+% Power", $"{Math.Round(CalamityEdits.calculateCommunityPower() * 100f)}" + Language.GetTextValue("Mods.RagnarokMod.Compat.Power"));
				}
			}
		}
		if (item.type != calamity.Find<ModItem>("EldritchSoulArtifact").Type)
		{
			return;
		}
		for (int k = 0; k < tooltips.Count; k++)
		{
			if (tooltips[k].Text.Contains("Boosts"))
			{
				TooltipLine obj = tooltips[k];
				obj.Text += "\nIncreases maximum inspiration by 2 and heal bonus by 2";
			}
		}
	}
}
