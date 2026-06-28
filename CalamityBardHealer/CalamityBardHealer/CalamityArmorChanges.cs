using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer;

public class CalamityArmorChanges : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "CalamityMod")
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "AstralBreastplate"))
			{
				ModItem modItem3 = item.ModItem;
				if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "AstralHelm"))
				{
					ModItem modItem4 = item.ModItem;
					if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DemonshadeGreaves"))
					{
						ModItem modItem5 = item.ModItem;
						if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "DemonshadeHelm"))
						{
							ModItem modItem6 = item.ModItem;
							if (!(((modItem6 != null) ? ((ModType)modItem6).Name : null) == "WulfrumJacket"))
							{
								goto IL_00c8;
							}
						}
					}
				}
			}
			return true;
		}
		goto IL_00c8;
		IL_00c8:
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Mod.Name : null) == "CalamityEntropy")
		{
			ModItem modItem8 = item.ModItem;
			if (!(((modItem8 != null) ? ((ModType)modItem8).Name : null) == "VoidFaquirBodyArmor"))
			{
				ModItem modItem9 = item.ModItem;
				return ((modItem9 != null) ? ((ModType)modItem9).Name : null) == "VoidFaquirCuises";
			}
			return true;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		item.StatsModifiedBy.Add(((ModType)this).Mod);
	}

	public override void UpdateEquip(Item item, Player player)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "AstralBreastplate")
		{
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.bardResourceMax2 += 6;
			ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer2.healBonus += 4;
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "AstralHelm")
		{
			ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer3.inspirationRegenBonus += 0.12f;
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DemonshadeGreaves")
		{
			ThoriumPlayer modPlayer4 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer4.bardResourceMax2 += 15;
			ThoriumPlayer modPlayer5 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer5.healBonus += 25;
			ThoriumPlayer modPlayer6 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer6.bardRangeBoost += 500;
			ThoriumPlayer modPlayer7 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer7.bardBuffDuration += 360;
			ThoriumPlayer modPlayer8 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer8.bardHomingSpeedBonus += 0.6f;
			ThoriumPlayer modPlayer9 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer9.bardHomingRangeBonus += 0.6f;
			ThoriumPlayer modPlayer10 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer10.bardBounceBonus += 6;
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DemonshadeHelm")
		{
			ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
			damage += 0.3f;
			ref StatModifier damage2 = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage2 += 0.3f;
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.35f;
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.35f;
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.35f;
			ThoriumPlayer modPlayer11 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer11.inspirationRegenBonus += 0.55f;
			ThoriumPlayer modPlayer12 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer12.bardResourceDropBoost += 0.55f;
		}
		else
		{
			ModItem modItem5 = item.ModItem;
			if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "WulfrumJacket")
			{
				ThoriumPlayer modPlayer13 = player.GetModPlayer<ThoriumPlayer>();
				modPlayer13.bardRangeBoost += 125;
			}
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "CalamityEntropy")
		{
			ModItem modItem2 = item.ModItem;
			if (!(((modItem2 != null) ? ((ModType)modItem2).Name : null) == "VoidFaquirBodyArmor"))
			{
				ModItem modItem3 = item.ModItem;
				if (!(((modItem3 != null) ? ((ModType)modItem3).Name : null) == "VoidFaquirCuises"))
				{
					goto IL_0158;
				}
			}
			ModItem modItem4 = Main.LocalPlayer.armor[0].ModItem;
			if (!(((modItem4 != null) ? ((ModType)modItem4).Name : null) == "VoidFaquirBiretta"))
			{
				ModItem modItem5 = Main.LocalPlayer.armor[0].ModItem;
				if (!(((modItem5 != null) ? ((ModType)modItem5).Name : null) == "VoidFaquirChapeau"))
				{
					goto IL_0158;
				}
			}
			ModItem modItem6 = Main.LocalPlayer.armor[1].ModItem;
			if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "VoidFaquirBodyArmor")
			{
				ModItem modItem7 = Main.LocalPlayer.armor[2].ModItem;
				if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "VoidFaquirCuises")
				{
					Mod mod = ((ModType)item.ModItem).Mod;
					ModItem modItem8 = Main.LocalPlayer.armor[0].ModItem;
					tooltips.Add(new TooltipLine(mod, "Armor Bonus", Language.GetTextValue("Mods.CalamityBardHealer.Items." + ((modItem8 != null) ? ((ModType)modItem8).Name : null) + ".SetBonus")));
				}
			}
		}
		goto IL_0158;
		IL_0158:
		ModItem modItem9 = item.ModItem;
		string newTooltip = Language.GetTextValue("Mods.CalamityBardHealer.ItemDescriptions." + ((modItem9 != null) ? ((ModType)modItem9).Name : null));
		if (string.IsNullOrWhiteSpace(newTooltip) || newTooltip.Contains("Mods.CalamityBardHealer.ItemDescriptions."))
		{
			return;
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Tooltip0")
			{
				m.Text = newTooltip + "\n" + m.Text;
			}
		}
	}
}
