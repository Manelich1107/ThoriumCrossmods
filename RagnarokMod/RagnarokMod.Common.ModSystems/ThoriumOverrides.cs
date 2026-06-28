using CalamityMod.Items.Materials;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Flesh;
using ThoriumMod.Items.Geode;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Lodestone;
using ThoriumMod.Items.Valadium;

namespace RagnarokMod.Common.ModSystems;

public class ThoriumOverrides : ModSystem
{
	public override void AddRecipes()
	{
		Recipe recipe_bloodorb = Recipe.Create(ModContent.ItemType<BloodOrb>(), 1);
		recipe_bloodorb.AddIngredient(ModContent.ItemType<UnholyShards>(), 4);
		recipe_bloodorb.Register();
		Recipe recipe_unholyshard = Recipe.Create(ModContent.ItemType<UnholyShards>(), 1);
		recipe_unholyshard.AddIngredient(ModContent.ItemType<BloodOrb>(), 2);
		recipe_unholyshard.AddTile(16);
		recipe_unholyshard.Register();
		GetRecipe finder = new GetRecipe();
		int[] valadiumItems = new int[12]
		{
			ModContent.ItemType<ValadiumAxe>(),
			ModContent.ItemType<ValadiumBattleAxe>(),
			ModContent.ItemType<ValadiumBow>(),
			ModContent.ItemType<ValadiumBreastPlate>(),
			ModContent.ItemType<ValadiumFoeBlaster>(),
			ModContent.ItemType<ValadiumGreaves>(),
			ModContent.ItemType<ValadiumHammer>(),
			ModContent.ItemType<ValadiumHelmet>(),
			ModContent.ItemType<ValadiumPickaxe>(),
			ModContent.ItemType<ValadiumSlicer>(),
			ModContent.ItemType<ValadiumSpear>(),
			ModContent.ItemType<ValadiumStaff>()
		};
		int[] lodestoneItems = new int[13]
		{
			ModContent.ItemType<LodeStonePickaxe>(),
			ModContent.ItemType<LodeStoneGreatAxe>(),
			ModContent.ItemType<LodeStoneHammer>(),
			ModContent.ItemType<LodeStoneClaymore>(),
			ModContent.ItemType<LodeStoneBreaker>(),
			ModContent.ItemType<LodestoneJavelin>(),
			ModContent.ItemType<LodeStoneBow>(),
			ModContent.ItemType<LodeStoneQuickDraw>(),
			ModContent.ItemType<LodeStoneStaff>(),
			ModContent.ItemType<LodestoneRadio>(),
			ModContent.ItemType<LodeStoneFaceGuard>(),
			ModContent.ItemType<LodeStoneChestGuard>(),
			ModContent.ItemType<LodeStoneShinGuards>()
		};
		int[] fleshItems = new int[17]
		{
			ModContent.ItemType<FleshMask>(),
			ModContent.ItemType<FleshBody>(),
			ModContent.ItemType<FleshLegs>(),
			ModContent.ItemType<FleshJackhammer>(),
			ModContent.ItemType<FleshPickAxe>(),
			ModContent.ItemType<FleshDrill>(),
			ModContent.ItemType<FleshAxe>(),
			ModContent.ItemType<FleshChainSaw>(),
			ModContent.ItemType<FleshHammer>(),
			ModContent.ItemType<ToothOfTheConsumer>(),
			ModContent.ItemType<FleshMace>(),
			ModContent.ItemType<FleshSkewer>(),
			ModContent.ItemType<FleshBow>(),
			ModContent.ItemType<BloodBelcher>(),
			ModContent.ItemType<BloodClotStaff>(),
			ModContent.ItemType<FleshHorn>(),
			ModContent.ItemType<FleshWings>()
		};
		int[] geodeItems = new int[13]
		{
			ModContent.ItemType<GeodePickaxe>(),
			ModContent.ItemType<CrystalGeode>(),
			ModContent.ItemType<GeodeSaxophone>(),
			ModContent.ItemType<CrystalArrow>(),
			ModContent.ItemType<SawbladeLight>(),
			ModContent.ItemType<GeodeGatherer>(),
			ModContent.ItemType<GeodeHamaxe>(),
			ModContent.ItemType<GeodeHelmet>(),
			ModContent.ItemType<GeodeGreaves>(),
			ModContent.ItemType<GeodeChestplate>(),
			ModContent.ItemType<Xylophone>(),
			ModContent.ItemType<GlitteringScepter>(),
			ModContent.ItemType<CrystalWish>()
		};
		RecipeTileHelper.SwitchTilesForItems(finder, valadiumItems, 1, 134, 16);
		RecipeTileHelper.SwitchTilesForItems(finder, lodestoneItems, 1, 134, 16);
		RecipeTileHelper.SwitchTilesForItems(finder, fleshItems, 1, 134, 16);
		RecipeTileHelper.SwitchTilesForItems(finder, geodeItems, 1, 134, 16);
		RecipeTileHelper.SwitchTilesForItems(finder, new int[1] { ModContent.ItemType<UnfathomableFlesh>() }, 3, 134, 16);
	}
}
