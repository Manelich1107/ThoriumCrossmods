using CalamityMod;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework;

[ExtendsFromMod(new string[] { "CalamityMod" })]
[JITWhenModsEnabled(new string[] { "CalamityMod" })]
public class TreasureBagsWithCalamity : GlobalItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if ((ModContent.GetInstance<CompatConfig>().masterDrops || ModContent.GetInstance<CompatConfig>().extraItems) && ModLoader.HasMod("CalamityMod"))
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
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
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
			ModItem m3 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("ZephyrWingsCosmetic", ref m3))
			{
				type2 = m3.Type;
			}
			break;
		}
		case "QueenJellyfishTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<JellyfishJam>();
			}
			ModItem m4 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("QueenJellyPinCosmetic", ref m4))
			{
				type2 = m4.Type;
			}
			break;
		}
		case "ViscountTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<RedCresent>();
			}
			ModItem m = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("VampireCapeCosmetic", ref m))
			{
				type2 = m.Type;
			}
			break;
		}
		case "StarScouterTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<RepurposedStarCaller>();
			}
			ModItem m5 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("StarScoutReticleCosmetic", ref m5))
			{
				type2 = m5.Type;
			}
			break;
		}
		case "BuriedChampionTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<ChampionWarHorn>();
			}
			ModItem m6 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("BannerofWarCosmetic", ref m6))
			{
				type2 = m6.Type;
			}
			break;
		}
		case "GraniteEnergyStormTreasureBag":
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<PocketEnergyStorm>();
			}
			ModItem m2 = default(ModItem);
			if (((ModType)this).Mod.TryFind<ModItem>("BandofCratonsCosmetic", ref m2))
			{
				type2 = m2.Type;
			}
			break;
		}
		default:
			if (mmdrops)
			{
				switch (name)
				{
				case "BoreanStriderTreasureBag":
					type = ModContent.ItemType<HeadHunter>();
					break;
				case "FallenBeholderTreasureBag":
					type = ModContent.ItemType<BeholderBlade>();
					break;
				case "LichTreasureBag":
					type = ModContent.ItemType<LichWhip>();
					break;
				case "ForgottenOneTreasureBag":
					type = ModContent.ItemType<Shellxophone>();
					break;
				case "ThePrimordialsTreasureBag":
					type = ModContent.ItemType<Oneirophobia>();
					break;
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
			DropHelper.Add(DropHelper.DefineConditionalDropSet((ILoot)(object)itemLoot, DropHelper.RevAndMaster), type, 1, 1, 1, false);
		}
		if (type2 > 0)
		{
			((ItemLoot)(ref itemLoot)).Add(ItemDropRule.Common(type2, 7, 1, 1));
		}
	}
}
