using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using SOTS.Void;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Core.Handlers.WhisperingSetQuotesHandler;

namespace SOTSBardHealer;

public class ItemChanges : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "SOTS")
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "HarvestersScythe"))
			{
				ModItem modItem3 = item.ModItem;
				if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "SafetySwitch"))
				{
					ModItem modItem4 = item.ModItem;
					if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "FoggyClairvoyance"))
					{
						ModItem modItem5 = item.ModItem;
						if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "SoulCharm"))
						{
							ModItem modItem6 = item.ModItem;
							if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "BagOfCharms"))
							{
								goto IL_00c2;
							}
						}
					}
				}
			}
			return true;
		}
		goto IL_00c2;
		IL_00c2:
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem8 = item.ModItem;
			return ((modItem8 != null) ? ((ModType)modItem8).Name : null) == "DemonTongue";
		}
		return false;
	}

	public override void UpdateInventory(Item item, Player player)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "SafetySwitch")
		{
			VoidPlayer.ModPlayer(player).safetySwitch = true;
		}
	}

	public override void SetStaticDefaults()
	{
		try
		{
			Mod sots = ModLoader.GetMod("SOTS");
			MethodInfo a = typeof(WhisperingSetQuotesGlobalNPC).GetMethod("RegisterQuote", BindingFlags.Static | BindingFlags.NonPublic);
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("PutridPinkyPhase2").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.PutridPinky"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("Glowmoth").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.Glowmoth"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("PharaohsCurse").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.PharaohsCurse"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("TheAdvisorHead").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.TheAdvisor"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("Excavator").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.Excavator"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("Polaris").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.Polaris"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("NewPolaris").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.Polaris"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("Lux").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.Lux"),
				false
			});
			a.Invoke(null, new object[3]
			{
				(Func<NPC, bool>)((NPC npc) => npc.type == sots.Find<ModNPC>("SubspaceSerpentHead").Type),
				Language.GetText("Mods.SOTSBardHealer.WhisperingHood.SubspaceSerpent"),
				false
			});
		}
		catch
		{
		}
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		ModItem modItem = item.ModItem;
		switch ((modItem != null) ? ((ModType)modItem).Name : null)
		{
		case "FoggyClairvoyance":
			player.buffImmune[ModContent.BuffType<FlawlessChrysalisStartBuff>()] = false;
			player.buffImmune[ModContent.BuffType<FlawlessChrysalisDebuff>()] = false;
			player.buffImmune[ModContent.BuffType<DreamWeaversMaskDebuff>()] = false;
			player.buffImmune[ModContent.BuffType<DreamWeaversHoodDebuff>()] = false;
			player.buffImmune[ModContent.BuffType<LifeQuartzShieldDebuff>()] = false;
			player.buffImmune[ModContent.BuffType<OceansBufferExhaust>()] = false;
			player.buffImmune[ModContent.BuffType<RevivalExhaustion>()] = false;
			player.buffImmune[ModContent.BuffType<MaestroSetDebuff>()] = false;
			player.buffImmune[ModContent.BuffType<TrueStrikeTired>()] = false;
			player.buffImmune[ModContent.BuffType<CreativeBlock>()] = false;
			player.buffImmune[ModContent.BuffType<Mortality>()] = false;
			break;
		case "SoulCharm":
			player.GetModPlayer<SecretsOfThoriumPlayer>().CritInspirationsteal += Main.rand.Next(3) + 2;
			break;
		case "BagOfCharms":
			player.GetModPlayer<SecretsOfThoriumPlayer>().CritInspirationsteal += Main.rand.Next(3) + 1;
			break;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		ModItem modItem = item.ModItem;
		string newTooltip = Language.GetTextValue("Mods.SOTSBardHealer.ItemDescriptions." + ((modItem != null) ? ((ModType)modItem).Name : null));
		if (string.IsNullOrWhiteSpace(newTooltip) || newTooltip.Contains("Mods.SOTSBardHealer.ItemDescriptions."))
		{
			return;
		}
		int line = -1;
		bool replaceLine = false;
		if (newTooltip.StartsWith("<Replace>"))
		{
			newTooltip = newTooltip.Replace("<Replace>", "");
			line = Convert.ToInt32(newTooltip.Split(" ", 2)[0]);
			newTooltip = newTooltip.Replace(line + " ", "");
			replaceLine = true;
		}
		else
		{
			foreach (TooltipLine l in tooltips)
			{
				if (l.Mod == "Terraria" && l.Name.Contains("Tooltip") && !l.Text.StartsWith("'") && !l.Text.StartsWith("\""))
				{
					line++;
				}
			}
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Tooltip" + MathHelper.Max(0f, (float)line))
			{
				if (string.IsNullOrWhiteSpace(m.Text) || replaceLine)
				{
					m.Text = newTooltip;
				}
				else if (line == -1)
				{
					m.Text = newTooltip + "\n" + m.Text;
				}
				else
				{
					m.Text = m.Text + "\n" + newTooltip;
				}
			}
		}
	}
}
