using System;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules;
using ThoriumRework.Items;

namespace ThoriumRework;

public class TreasureBags : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if ((ModContent.GetInstance<CompatConfig>().masterDrops || ModContent.GetInstance<CompatConfig>().extraItems) && !ModLoader.HasMod("CalamityMod"))
		{
			if (ModContent.GetInstance<CompatConfig>().eternityModeOnly)
			{
				return !ModLoader.HasMod("FargowiltasSouls");
			}
			return true;
		}
		return false;
	}

	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			if (item.type != thorium.Find<ModItem>("TheGrandThunderBirdTreasureBag").Type && item.type != thorium.Find<ModItem>("QueenJellyfishTreasureBag").Type && item.type != thorium.Find<ModItem>("ViscountTreasureBag").Type && item.type != thorium.Find<ModItem>("BuriedChampionTreasureBag").Type && item.type != thorium.Find<ModItem>("GraniteEnergyStormTreasureBag").Type && item.type != thorium.Find<ModItem>("StarScouterTreasureBag").Type && item.type != thorium.Find<ModItem>("BoreanStriderTreasureBag").Type && item.type != thorium.Find<ModItem>("FallenBeholderTreasureBag").Type && item.type != thorium.Find<ModItem>("LichTreasureBag").Type && item.type != thorium.Find<ModItem>("ForgottenOneTreasureBag").Type)
			{
				return item.type == thorium.Find<ModItem>("ThePrimordialsTreasureBag").Type;
			}
			return true;
		}
		return false;
	}

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
	{
		int type = -1;
		int type2 = -1;
		bool mmdrops = ModContent.GetInstance<CompatConfig>().masterDrops;
		ModItem modItem = item.ModItem;
		string name = ((modItem != null) ? ((ModType)modItem).Name : null) ?? "";
		switch (name)
		{
		case "TheGrandThunderBirdTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<ZephyrsRuin>();
			}
			ModItem m9 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("ZephyrWingsCosmetic", ref m9))
			{
				type2 = m9.Type;
			}
			break;
		}
		case "QueenJellyfishTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<JellyfishJam>();
			}
			ModItem m8 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("QueenJellyPinCosmetic", ref m8))
			{
				type2 = m8.Type;
			}
			break;
		}
		case "ViscountTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<RedCresent>();
			}
			ModItem m3 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("VampireCapeCosmetic", ref m3))
			{
				type2 = m3.Type;
			}
			break;
		}
		case "StarScouterTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<RepurposedStarCaller>();
			}
			ModItem m = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("StarScoutReticleCosmetic", ref m))
			{
				type2 = m.Type;
			}
			break;
		}
		case "BuriedChampionTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<ChampionWarHorn>();
			}
			ModItem m2 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("BannerofWarCosmetic", ref m2))
			{
				type2 = m2.Type;
			}
			break;
		}
		case "GraniteEnergyStormTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<PocketEnergyStorm>();
			}
			ModItem m6 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("BandofCratonsCosmetic", ref m6))
			{
				type2 = m6.Type;
			}
			break;
		}
		case "FallenBeholderTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<BeholderBlade>();
			}
			ModItem m7 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("BeholderTentaclesCosmetic", ref m7))
			{
				type2 = m7.Type;
			}
			break;
		}
		case "BoreanStriderTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<HeadHunter>();
			}
			ModItem m4 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("StriderMouthguardCosmetic", ref m4))
			{
				type2 = m4.Type;
			}
			break;
		}
		case "LichTreasureBag":
		{
			if (ModContent.GetInstance<CompatConfig>().extraItems)
			{
				((ItemLoot)(ref itemLoot)).RemoveWhere((Predicate<IItemDropRule>)delegate(IItemDropRule rule)
				{
					MultipleFromRulesRule val = (MultipleFromRulesRule)(object)((rule is MultipleFromRulesRule) ? rule : null);
					if (val != null)
					{
						int num = val.options.Length + 1;
						Array.Resize(ref val.options, num);
						val.options[num - 1] = ItemDropRule.Common(ModContent.ItemType<SoulSnatcher>(), 1, 1, 1);
					}
					return false;
				}, false);
			}
			if (mmdrops)
			{
				type = ModContent.ItemType<LichWhip>();
			}
			ModItem m5 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("UndyingGazeCosmetic", ref m5))
			{
				type2 = m5.Type;
			}
			break;
		}
		default:
			if (mmdrops)
			{
				if (name == "ForgottenOneTreasureBag")
				{
					type = ModContent.ItemType<Shellxophone>();
				}
				else if (name == "ThePrimordialsTreasureBag")
				{
					type = ModContent.ItemType<Oneirophobia>();
				}
			}
			break;
		}
		if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(type, 1, 1, 1));
		}
		else
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.MasterModeCommonDrop(type));
		}
		if (type2 > 0)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(type2, 7, 1, 1));
		}
	}
}
