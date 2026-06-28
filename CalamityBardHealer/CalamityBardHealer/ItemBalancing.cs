using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class ItemBalancing : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		ModItem modItem = item.ModItem;
		if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) != "ThoriumMod")
		{
			return false;
		}
		ModItem m = item.ModItem;
		if (m != null)
		{
			string n = ((ModType)m).Name;
			switch (n)
			{
			case "EclipseFang":
			case "EssenceofFlame":
			case "WhirlpoolSaber":
				return true;
			default:
				if (Sets.Spears[item.type])
				{
					if (!ModLoader.HasMod("ThoriumRework"))
					{
						return true;
					}
					if (n != "EnergyStormPartisan" && n != "IllumiteSpear" && n != "ValadiumSpear" && n != "FleshSkewer" && n != "DragonTalon" && n != "DreadFork" && n != "DemonBloodSpear" && n != "HellishHalberd")
					{
						return n != "PearlPike";
					}
					return false;
				}
				switch (n)
				{
				case "Rapier":
				case "ChampionSwiftBlade":
				case "ValadiumSlicer":
				case "LodeStoneClaymore":
				case "TerrariumSaber":
				case "TitanSword":
				case "IllumiteBlade":
				case "ToothOfTheConsumer":
				case "DragonTooth":
				case "DemonBloodSword":
				case "DreadRazor":
				case "PrimesFury":
				case "SoulRender":
					return !ModLoader.HasMod("ThoriumRework");
				default:
				{
					ModItem modItem2 = item.ModItem;
					if (modItem2 == null || !((ModType)modItem2).Name.EndsWith("Phasesaber"))
					{
						ModItem modItem3 = item.ModItem;
						if ((modItem3 == null || !((ModType)modItem3).Name.EndsWith("Phaseblade")) && item.rare != ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type && item.pick == 0 && item.axe == 0 && item.hammer == 0)
						{
							return item.CountsAsClass(DamageClass.Melee);
						}
					}
					return false;
				}
				}
			}
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		if (item.CountsAsClass(DamageClass.Melee))
		{
			item.damage *= 2;
			if (!Sets.Spears[item.type])
			{
				item.scale *= 1.1f + (float)item.rare * 0.05f;
			}
		}
		if (ModContent.GetInstance<BalanceConfig>().showItemChanges)
		{
			ModItem modItem = item.ModItem;
			if (modItem == null || !((ModType)modItem).Name.EndsWith("Phasesaber"))
			{
				item.StatsModifiedBy.Add(((ModType)this).Mod);
			}
		}
	}
}
