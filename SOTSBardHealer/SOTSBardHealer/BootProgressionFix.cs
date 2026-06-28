using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SOTS.Items;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SOTSBardHealer;

public class BootProgressionFix : GlobalItem
{
	private SubspaceBoosters ssb;

	public override bool InstancePerEntity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return !ModLoader.HasMod("FargowiltasSouls");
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
						goto IL_0085;
					}
				}
			}
			if (item.accessory)
			{
				return true;
			}
		}
		goto IL_0085;
		IL_0085:
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Mod.Name : null) == "ThoriumMod")
		{
			ModItem modItem6 = item.ModItem;
			return ((modItem6 != null) ? ((ModType)modItem6).Name : null) == "TerrariumParticleSprinters";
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
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "TerrariumParticleSprinters")
		{
			player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode = 0;
			int ogShoes = player.cShoe;
			player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(2870);
			((ModItem)ssb).UpdateAccessory(player, hideVisual);
			player.cShoe = ogShoes;
			player.accRunSpeed = 7.5f;
			return;
		}
		ModItem modItem2 = item.ModItem;
		bool elysian = ((modItem2 != null) ? ((ModType)modItem2).Name : null) == "VoidStriders";
		ModItem modItem3 = item.ModItem;
		bool seraph = ((modItem3 != null) ? ((ModType)modItem3).Name : null) == "SeraphTracers";
		int num;
		if (!elysian)
		{
			ModItem modItem4 = item.ModItem;
			num = ((((modItem4 != null) ? ((ModType)modItem4).Name : null) == "MoonWalkers") ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		if (((uint)num | (seraph ? 1u : 0u)) != 0)
		{
			float ogRunSpeed = player.accRunSpeed;
			player.GetModPlayer<SecretsOfThoriumPlayer>().SubspaceBoostersMode = (seraph ? 3 : ((!elysian) ? 1 : 2));
			int ogShoes2 = player.cShoe;
			if (ogShoes2 == 0)
			{
				player.cShoe = GameShaders.Armor.GetShaderIdFromItemId(seraph ? 2885 : (elysian ? 3025 : (Utils.NextBool(Main.rand) ? 2864 : 3040)));
			}
			((ModItem)ssb).UpdateAccessory(player, hideVisual);
			player.cShoe = ogShoes2;
			player.accRunSpeed = ogRunSpeed;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		string newTooltip = Language.GetTextValue("Mods.SOTSBardHealer.ItemDescriptions.TerrariumParticleSprinters");
		int line = -1;
		foreach (TooltipLine l in tooltips)
		{
			ModItem modItem = item.ModItem;
			if (((modItem != null) ? ((ModType)modItem).Name : null) == "TerrariumParticleSprinters" && l.Mod == "Terraria")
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
