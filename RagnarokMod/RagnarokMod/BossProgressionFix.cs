using CalamityMod.Items.Materials;
using CalamityMod.Items.SummonItems;
using RagnarokMod.Common.Configs;
using RagnarokMod.Items.Materials;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.BossStarScouter;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Sandstone;

namespace RagnarokMod;

public class BossProgressionFix : ModSystem
{
	public override void AddRecipes()
	{
		GetRecipe getter = new GetRecipe();
		if (ModContent.GetInstance<BossProgressionConfig>().DesertMedallion)
		{
			getter.LookFor(ModContent.ItemType<DesertMedallion>(), 1);
			foreach (Recipe item in getter.Search())
			{
				RecipeHelper helper = new RecipeHelper(item);
				helper.Add(ModContent.ItemType<SandstoneIngot>(), 5);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().MarbleGranite)
		{
			getter.LookFor(ModContent.ItemType<UnstableCore>(), 1);
			foreach (Recipe item2 in getter.Search())
			{
				RecipeHelper helper2 = new RecipeHelper(item2);
				helper2.Add(ModContent.ItemType<AerialiteBar>(), 5);
			}
			getter.LookFor(ModContent.ItemType<AncientBlade>(), 1);
			foreach (Recipe item3 in getter.Search())
			{
				RecipeHelper helper3 = new RecipeHelper(item3);
				helper3.Add(ModContent.ItemType<AerialiteBar>(), 5);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().OverloadedSludge)
		{
			getter.LookFor(ModContent.ItemType<OverloadedSludge>(), 1);
			foreach (Recipe item4 in getter.Search())
			{
				RecipeHelper helper4 = new RecipeHelper(item4);
				helper4.Add(ModContent.ItemType<EmpoweredGranite>(), 2);
				helper4.Add(ModContent.ItemType<EnchantedMarble>(), 2);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().StarCaller)
		{
			getter.LookFor(ModContent.ItemType<StarCaller>(), 1);
			foreach (Recipe item5 in getter.Search())
			{
				RecipeHelper helper5 = new RecipeHelper(item5);
				helper5.Disable();
			}
			Recipe.Create(ModContent.ItemType<StarCaller>(), 1).AddIngredient(117, 10).AddIngredient<StrangeAlienTech>(1)
				.AddIngredient<AerialiteBar>(5)
				.AddIngredient(1329, 8)
				.AddTile(16)
				.Register();
			Recipe.Create(ModContent.ItemType<StarCaller>(), 1).AddIngredient(117, 10).AddIngredient<StrangeAlienTech>(1)
				.AddIngredient<AerialiteBar>(5)
				.AddIngredient(86, 8)
				.AddTile(16)
				.Register();
		}
		if (ModContent.GetInstance<BossProgressionConfig>().CryoKey)
		{
			getter.LookFor(ModContent.ItemType<CryoKey>(), 1);
			foreach (Recipe item6 in getter.Search())
			{
				RecipeHelper helper6 = new RecipeHelper(item6);
				helper6.Add(ModContent.ItemType<StriderFang>(), 5);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().MechBosses)
		{
			getter.LookFor(544, 1);
			foreach (Recipe item7 in getter.Search())
			{
				RecipeHelper helper7 = new RecipeHelper(item7);
				helper7.Add(ModContent.ItemType<StrangeAlienMotherBoard>(), 1);
			}
			getter.LookFor(557, 1);
			foreach (Recipe item8 in getter.Search())
			{
				RecipeHelper helper8 = new RecipeHelper(item8);
				helper8.Add(ModContent.ItemType<StrangeAlienMotherBoard>(), 1);
			}
			getter.LookFor(556, 1);
			foreach (Recipe item9 in getter.Search())
			{
				RecipeHelper helper9 = new RecipeHelper(item9);
				helper9.Add(ModContent.ItemType<StrangeAlienMotherBoard>(), 1);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().CharredIdol)
		{
			getter.LookFor(ModContent.ItemType<CharredIdol>(), 1);
			foreach (Recipe item10 in getter.Search())
			{
				RecipeHelper helper10 = new RecipeHelper(item10);
				helper10.Add(ModContent.ItemType<VoidHeart>(), 1);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().DeathWhistle)
		{
			getter.LookFor(ModContent.ItemType<DeathWhistle>(), 1);
			foreach (Recipe item11 in getter.Search())
			{
				RecipeHelper helper11 = new RecipeHelper(item11);
				helper11.Add(ModContent.ItemType<CursedCloth>(), 5);
			}
		}
		if (ModContent.GetInstance<BossProgressionConfig>().DoomSayerCoin)
		{
			getter.LookFor(ModContent.ItemType<DoomSayersCoin>(), 1);
			foreach (Recipe item12 in getter.Search())
			{
				RecipeHelper helper12 = new RecipeHelper(item12);
				helper12.Add(ModContent.ItemType<AshesofCalamity>(), 10);
			}
		}
		if (!ModContent.GetInstance<BossProgressionConfig>().RuneOfKos)
		{
			return;
		}
		getter.LookFor(ModContent.ItemType<MarkofProvidence>(), 1);
		foreach (Recipe item13 in getter.Search())
		{
			RecipeHelper helper13 = new RecipeHelper(item13);
			helper13.Disable();
		}
		Recipe.Create(ModContent.ItemType<MarkofProvidence>(), 1).AddIngredient(ModContent.ItemType<DivineGeode>(), 50).AddIngredient(ModContent.ItemType<InfernoEssence>(), 10)
			.AddIngredient(ModContent.ItemType<OceanEssence>(), 10)
			.AddIngredient(ModContent.ItemType<DeathEssence>(), 10)
			.AddTile(412)
			.Register();
	}

	public override void PostAddRecipes()
	{
	}
}
