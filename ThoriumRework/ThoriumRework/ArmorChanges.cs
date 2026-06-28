using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace ThoriumRework;

public class ArmorChanges : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (!ModLoader.HasMod("CalamityMod"))
		{
			return ModLoader.HasMod("FargowiltasSouls");
		}
		return true;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && (item.type == thorium.Find<ModItem>("DreamWeaversHelmet").Type || item.type == thorium.Find<ModItem>("DreamWeaversHood").Type || item.type == thorium.Find<ModItem>("DreamWeaversTabard").Type || item.type == thorium.Find<ModItem>("DreamWeaversTreads").Type || item.type == thorium.Find<ModItem>("TideTurnerBreastplate").Type || item.type == thorium.Find<ModItem>("TideTurnerGreaves").Type || item.type == thorium.Find<ModItem>("TideTurnerHelmet").Type || item.type == thorium.Find<ModItem>("TideTurnersGaze").Type || item.type == thorium.Find<ModItem>("AssassinsGuard").Type || item.type == thorium.Find<ModItem>("AssassinsWalkers").Type || item.type == thorium.Find<ModItem>("MasterArbalestHood").Type || item.type == thorium.Find<ModItem>("MasterMarksmansScouter").Type || item.type == thorium.Find<ModItem>("MagmaSeersMask").Type || item.type == thorium.Find<ModItem>("PyromancerCowl").Type || item.type == thorium.Find<ModItem>("PyromancerLeggings").Type || item.type == thorium.Find<ModItem>("PyromancerTabard").Type || item.type == thorium.Find<ModItem>("InspiratorsHelmet").Type || item.type == thorium.Find<ModItem>("RhapsodistBoots").Type || item.type == thorium.Find<ModItem>("RhapsodistChestWoofer").Type || item.type == thorium.Find<ModItem>("SoloistHat").Type))
		{
			return ModContent.GetInstance<CompatConfig>().postDoGRag;
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		item.defense += 15;
	}

	public override void UpdateEquip(Item item, Player player)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Name : null) == "DreamWeaversHelmet")
		{
			player.statLifeMax2 += 60;
			return;
		}
		ModItem modItem2 = item.ModItem;
		if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "DreamWeaversHood")
		{
			player.statLifeMax2 += 100;
			return;
		}
		ModItem modItem3 = item.ModItem;
		if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "DreamWeaversTabard")
		{
			player.endurance += 0.2f;
			return;
		}
		ModItem modItem4 = item.ModItem;
		if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "DreamWeaversTreads")
		{
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.2f;
			player.statLifeMax += 80;
			return;
		}
		ModItem modItem5 = item.ModItem;
		if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "TideTurnerBreastplate")
		{
			player.statDefense += (int)MathHelper.Lerp(100f, 0f, (float)player.statLife / (float)player.statLifeMax2);
			player.endurance += MathHelper.Lerp(0.7f, 0.1f, (float)player.statLife / (float)player.statLifeMax2);
			return;
		}
		ModItem modItem6 = item.ModItem;
		if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "TideTurnerGreaves")
		{
			player.GetAttackSpeed(DamageClass.Melee) += 0.2f;
			player.GetAttackSpeed(DamageClass.Throwing) += 0.2f;
			return;
		}
		ModItem modItem7 = item.ModItem;
		if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "TideTurnerHelmet")
		{
			player.GetAttackSpeed(DamageClass.Melee) += MathHelper.Lerp(2f, 0f, (float)player.statLife / (float)player.statLifeMax2);
			return;
		}
		ModItem modItem8 = item.ModItem;
		if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "TideTurnersGaze")
		{
			player.GetDamage(DamageClass.Throwing).Flat += 50f;
			return;
		}
		ModItem modItem9 = item.ModItem;
		if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "MasterArbalestHood")
		{
			player.GetArmorPenetration(DamageClass.Ranged) += 100f;
			return;
		}
		ModItem modItem10 = item.ModItem;
		if (((modItem10 != null) ? ((ModType)modItem10).Name : null) == "MasterMarksmansScouter")
		{
			player.GetAttackSpeed(DamageClass.Ranged) += 0.12f;
			return;
		}
		ModItem modItem11 = item.ModItem;
		if (((modItem11 != null) ? ((ModType)modItem11).Name : null) == "AssassinsGuard")
		{
			player.GetDamage(DamageClass.Ranged).Flat += 20f;
			return;
		}
		ModItem modItem12 = item.ModItem;
		if (((modItem12 != null) ? ((ModType)modItem12).Name : null) == "AssassinsWalkers")
		{
			player.GetAttackSpeed(DamageClass.Ranged) += 0.2f;
			return;
		}
		ModItem modItem13 = item.ModItem;
		if (((modItem13 != null) ? ((ModType)modItem13).Name : null) == "MagmaSeersMask")
		{
			player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.4f;
			player.GetDamage(DamageClass.Summon).Flat += 30f;
			return;
		}
		ModItem modItem14 = item.ModItem;
		if (((modItem14 != null) ? ((ModType)modItem14).Name : null) == "PyromancerCowl")
		{
			player.manaCost -= 0.4f;
			return;
		}
		ModItem modItem15 = item.ModItem;
		if (((modItem15 != null) ? ((ModType)modItem15).Name : null) == "PyromancerLeggings")
		{
			player.GetAttackSpeed(DamageClass.Magic) += 0.3f;
			player.maxTurrets++;
			return;
		}
		ModItem modItem16 = item.ModItem;
		if (((modItem16 != null) ? ((ModType)modItem16).Name : null) == "PyromancerTabard")
		{
			player.whipRangeMultiplier += 0.75f;
			player.maxMinions += 2;
			return;
		}
		ModItem modItem17 = item.ModItem;
		if (((modItem17 != null) ? ((ModType)modItem17).Name : null) == "InspiratorsHelmet")
		{
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.25f;
			return;
		}
		ModItem modItem18 = item.ModItem;
		if (((modItem18 != null) ? ((ModType)modItem18).Name : null) == "RhapsodistChestWoofer")
		{
			player.GetArmorPenetration((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 250f;
			return;
		}
		ModItem modItem19 = item.ModItem;
		if (((modItem19 != null) ? ((ModType)modItem19).Name : null) == "RhapsodistBoots")
		{
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.bardRangeBoost += 500;
			return;
		}
		ModItem modItem20 = item.ModItem;
		if (((modItem20 != null) ? ((ModType)modItem20).Name : null) == "SoloistHat")
		{
			ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
			modPlayer2.bardResourceMax2 += 8;
		}
	}

	public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
	{
		ModItem modItem = item.ModItem;
		string newTooltip = Language.GetTextValue("Mods.ThoriumRework.ItemDescriptions." + ((modItem != null) ? ((ModType)modItem).Name : null));
		if (string.IsNullOrWhiteSpace(newTooltip) || newTooltip.Contains("Mods.ThoriumRework.ItemDescriptions."))
		{
			return;
		}
		int line = -1;
		foreach (TooltipLine l in tooltips)
		{
			if (l.Mod == "Terraria" && l.Name.Contains("Tooltip"))
			{
				line++;
			}
		}
		foreach (TooltipLine m in tooltips)
		{
			if (m.Mod == "Terraria" && m.Name == "Tooltip" + line)
			{
				m.Text = m.Text + "\n" + newTooltip;
			}
		}
	}
}
