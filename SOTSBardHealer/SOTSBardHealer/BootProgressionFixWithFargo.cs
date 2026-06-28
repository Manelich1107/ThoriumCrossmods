using System.Collections.Generic;
using FargowiltasSouls.Content.Items.Accessories.Masomode;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using SOTS.Items;
using SOTSBardHealer.FargoAccessoryEffects;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class BootProgressionFixWithFargo : GlobalItem
{
	private SubspaceBoosters ssb;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("FargowiltasSouls");
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "CalamityMod")
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "SeraphTracers"))
			{
				ModItem modItem3 = item.ModItem;
				if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "MoonWalkers"))
				{
					ModItem modItem4 = item.ModItem;
					if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "VoidStriders"))
					{
						goto IL_0088;
					}
				}
			}
			if (item.accessory)
			{
				goto IL_01d5;
			}
		}
		goto IL_0088;
		IL_0088:
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem6 = item.ModItem;
			if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "TerrariumParticleSprinters")
			{
				goto IL_01d5;
			}
		}
		ModItem modItem7 = item.ModItem;
		if (!(((modItem7 != null) ? ((ModType)modItem7).Mod.Name : null) == "FargowiltasSouls"))
		{
			goto IL_0173;
		}
		ModItem modItem8 = item.ModItem;
		if (!(((modItem8 != null) ? ((ModType)modItem8).Name : null) == "AeolusBoots"))
		{
			ModItem modItem9 = item.ModItem;
			if (!(((modItem9 != null) ? ((ModType)modItem9).Name : null) == "SupersonicSoul"))
			{
				ModItem modItem10 = item.ModItem;
				if (!(((modItem10 != null) ? ((ModType)modItem10).Name : null) == "DimensionSoul"))
				{
					ModItem modItem11 = item.ModItem;
					if (!(((modItem11 != null) ? ((ModType)modItem11).Name : null) == "EternitySoul"))
					{
						goto IL_0173;
					}
				}
			}
		}
		goto IL_01d5;
		IL_01d5:
		return true;
		IL_0173:
		ModItem modItem12 = item.ModItem;
		if (((modItem12 != null) ? ((ModType)modItem12).Mod.Name : null) == "SOTS")
		{
			ModItem modItem13 = item.ModItem;
			if (!(((modItem13 != null) ? ((ModType)modItem13).Name : null) == "FlashsparkBoots"))
			{
				ModItem modItem14 = item.ModItem;
				return ((modItem14 != null) ? ((ModType)modItem14).Name : null) == "SubspaceBoots";
			}
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		ssb = new SubspaceBoosters();
	}

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "SOTS")
		{
			AccessoryEffectLoader.AddEffect<ZephyrJump>(player, item);
			player.jumpBoost = true;
			player.noFallDmg = true;
			return;
		}
		AccessoryEffectLoader.AddEffect<SubspaceBootsDash>(player, item);
		if (!AccessoryEffectLoader.HasEffect<SubspaceBootsDash>(player))
		{
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Mod.Name : null) == "FargowiltasSouls")
		{
			ModItem modItem3 = item.ModItem;
			bool supersonic = ((modItem3 != null) ? ((ModType)modItem3).Name : null) == "SupersonicSoul";
			ModItem modItem4 = item.ModItem;
			int num;
			if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DimensionSoul"))
			{
				ModItem modItem5 = item.ModItem;
				num = ((((modItem5 != null) ? ((ModType)modItem5).Name : null) == "EternitySoul") ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			bool finalTier = (byte)num != 0;
			float ogRunSpeed = player.accRunSpeed;
			player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode = ((!finalTier) ? (supersonic ? 5 : 4) : 0);
			int ogShoes = player.cShoe;
			player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(finalTier ? 2870 : (supersonic ? ModLoader.GetMod("ThoriumMod").Find<ModItem>("ShootingStarDye").Type : 3042));
			((ModItem)ssb).UpdateAccessory(player, hideVisual);
			player.cShoe = ogShoes;
			player.accRunSpeed = ogRunSpeed;
			return;
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "TerrariumParticleSprinters")
		{
			player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode = 0;
			int ogShoes2 = player.cShoe;
			player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(2870);
			((ModItem)ssb).UpdateAccessory(player, hideVisual);
			player.cShoe = ogShoes2;
			player.accRunSpeed = 7.5f;
			return;
		}
		ModItem modItem7 = item.ModItem;
		bool elysian = ((modItem7 != null) ? ((ModType)modItem7).Name : null) == "VoidStriders";
		ModItem modItem8 = item.ModItem;
		bool seraph = ((modItem8 != null) ? ((ModType)modItem8).Name : null) == "SeraphTracers";
		int num2;
		if (!elysian)
		{
			ModItem modItem9 = item.ModItem;
			num2 = ((((modItem9 != null) ? ((ModType)modItem9).Name : null) == "MoonWalkers") ? 1 : 0);
		}
		else
		{
			num2 = 1;
		}
		if (((uint)num2 | (seraph ? 1u : 0u)) != 0)
		{
			float ogRunSpeed2 = player.accRunSpeed;
			player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode = (seraph ? 3 : ((!elysian) ? 1 : 2));
			int ogShoes3 = player.cShoe;
			if (ogShoes3 == 0)
			{
				player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(seraph ? 2885 : (elysian ? 3025 : (Utils.NextBool(Main.rand) ? 2864 : 3040)));
			}
			((ModItem)ssb).UpdateAccessory(player, hideVisual);
			player.cShoe = ogShoes3;
			player.accRunSpeed = ogRunSpeed2;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "EternitySoul")
		{
			return;
		}
		string newTooltip = Language.GetTextValue("Mods.SOTSBardHealer.ItemDescriptions.TerrariumParticleSprinters");
		int line = -1;
		foreach (TooltipLine l in tooltips)
		{
			ModItem modItem2 = item.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "TerrariumParticleSprinters" && l.Mod == "Terraria")
			{
				l.Text = l.Text.Replace("12", "30");
			}
			if (l.Mod == "Terraria" && l.Name.Contains("Tooltip") && !l.Text.StartsWith("'") && !l.Text.StartsWith("\""))
			{
				line++;
			}
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Tooltip" + MathHelper.Max(0f, (float)line))
			{
				if (string.IsNullOrWhiteSpace(m.Text))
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
