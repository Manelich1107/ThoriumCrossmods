using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Darksteel;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.ThrownItems;

namespace ThoriumMod;

public class ThoriumRecipes : ModSystem
{
	public static int AnyCopperBarGroup { get; private set; }

	public static int AnySilverBarGroup { get; private set; }

	public static int AnyGoldBarGroup { get; private set; }

	public static int AnyDemoniteBarGroup { get; private set; }

	public static int AnyCobaltBarGroup { get; private set; }

	public static int AnyMythrilBarGroup { get; private set; }

	public static int AnyAdamantiteBarGroup { get; private set; }

	public static int AnyShellphoneGroup { get; private set; }

	public static LocalizedText RecipeGroupAnyText { get; private set; }

	private Recipe GetNewRecipe(int result, int amount = 1)
	{
		return Recipe.Create(result, amount);
	}

	public override void OnModLoad()
	{
		string category = "RecipeGroups.";
		if (RecipeGroupAnyText == null)
		{
			RecipeGroupAnyText = ((ModType)this).Mod.GetLocalization(category + "Any", (Func<string>)null);
		}
	}

	public override void AddRecipes()
	{
		Recipe newRecipe = GetNewRecipe(166, 5);
		newRecipe.AddRecipeGroup(RecipeGroupID.IronBar, 1);
		newRecipe.AddIngredient(ModContent.ItemType<SmoothCoal>(), 2);
		newRecipe.AddTile(16);
		newRecipe.Register();
		Recipe newRecipe2 = GetNewRecipe(167, 3);
		newRecipe2.AddRecipeGroup(AnySilverBarGroup, 2);
		newRecipe2.AddIngredient(ModContent.ItemType<SmoothCoal>(), 5);
		newRecipe2.AddTile(16);
		newRecipe2.Register();
		Recipe newRecipe3 = GetNewRecipe(8, 9);
		newRecipe3.AddRecipeGroup(RecipeGroupID.Wood, 3);
		newRecipe3.AddIngredient(ModContent.ItemType<SmoothCoal>(), 1);
		newRecipe3.Register();
		Recipe newRecipe4 = GetNewRecipe(182);
		newRecipe4.AddIngredient(ModContent.ItemType<SmoothCoal>(), 10);
		newRecipe4.AddTile(77);
		newRecipe4.Register();
		Recipe newRecipe5 = GetNewRecipe(29);
		newRecipe5.AddIngredient(ModContent.ItemType<LifeQuartz>(), 10);
		newRecipe5.AddTile(16);
		newRecipe5.Register();
		Recipe newRecipe6 = GetNewRecipe(1291);
		newRecipe6.AddIngredient(ModContent.ItemType<BioMatter>(), 1);
		newRecipe6.AddIngredient(1006, 4);
		newRecipe6.AddTile(134);
		newRecipe6.Register();
		Recipe newRecipe7 = GetNewRecipe(473);
		newRecipe7.AddIngredient(3, 50);
		newRecipe7.AddIngredient(29, 1);
		newRecipe7.AddIngredient(ModContent.ItemType<LifeQuartz>(), 5);
		newRecipe7.AddTile(283);
		newRecipe7.Register();
		Recipe newRecipe8 = GetNewRecipe(4346);
		newRecipe8.AddIngredient(ModContent.ItemType<AnnoyingMud>(), 10);
		newRecipe8.AddTile(18);
		newRecipe8.DisableDecraft();
		newRecipe8.Register();
		Recipe newRecipe9 = GetNewRecipe(438);
		newRecipe9.AddIngredient(3, 50);
		newRecipe9.AddIngredient(109, 1);
		newRecipe9.AddIngredient(117, 5);
		newRecipe9.AddTile(283);
		newRecipe9.Register();
		Recipe newRecipe10 = GetNewRecipe(1513);
		newRecipe10.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 8);
		newRecipe10.AddTile(134);
		newRecipe10.Register();
		Recipe newRecipe11 = GetNewRecipe(938);
		newRecipe11.AddIngredient(ModContent.ItemType<HolyKnightsAlloy>(), 6);
		newRecipe11.AddTile(134);
		newRecipe11.Register();
		Recipe newRecipe12 = GetNewRecipe(935);
		newRecipe12.AddIngredient(ModContent.ItemType<NinjaEmblem>(), 1);
		newRecipe12.AddIngredient(548, 5);
		newRecipe12.AddIngredient(549, 5);
		newRecipe12.AddIngredient(547, 5);
		newRecipe12.AddTile(114);
		newRecipe12.Register();
		Recipe newRecipe13 = GetNewRecipe(935);
		newRecipe13.AddIngredient(ModContent.ItemType<ClericEmblem>(), 1);
		newRecipe13.AddIngredient(548, 5);
		newRecipe13.AddIngredient(549, 5);
		newRecipe13.AddIngredient(547, 5);
		newRecipe13.AddTile(114);
		newRecipe13.Register();
		Recipe newRecipe14 = GetNewRecipe(935);
		newRecipe14.AddIngredient(ModContent.ItemType<BardEmblem>(), 1);
		newRecipe14.AddIngredient(548, 5);
		newRecipe14.AddIngredient(549, 5);
		newRecipe14.AddIngredient(547, 5);
		newRecipe14.AddTile(114);
		newRecipe14.Register();
		Recipe newRecipe15 = GetNewRecipe(602);
		newRecipe15.AddIngredient(170, 10);
		newRecipe15.AddIngredient(593, 25);
		newRecipe15.AddIngredient(520, 2);
		newRecipe15.AddIngredient(521, 2);
		newRecipe15.AddTile(134);
		newRecipe15.Register();
		Recipe newRecipe16 = GetNewRecipe(1149, 2);
		newRecipe16.AddIngredient(1101, 30);
		newRecipe16.AddIngredient(147, 10);
		newRecipe16.AddTile(134);
		newRecipe16.Register();
		Recipe newRecipe17 = GetNewRecipe(1148, 2);
		newRecipe17.AddIngredient(1101, 30);
		newRecipe17.AddIngredient(161, 50);
		newRecipe17.AddTile(134);
		newRecipe17.Register();
		Recipe newRecipe18 = GetNewRecipe(1147, 2);
		newRecipe18.AddIngredient(1101, 30);
		newRecipe18.AddIngredient(207, 1);
		newRecipe18.AddTile(134);
		newRecipe18.Register();
		Recipe newRecipe19 = GetNewRecipe(1146, 2);
		newRecipe19.AddIngredient(1101, 30);
		newRecipe19.AddIngredient(539, 1);
		newRecipe19.AddTile(134);
		newRecipe19.Register();
		Recipe newRecipe20 = GetNewRecipe(259);
		newRecipe20.AddIngredient(1330, 5);
		newRecipe20.AddTile(18);
		newRecipe20.Register();
		Recipe newRecipe21 = GetNewRecipe(680);
		newRecipe21.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		newRecipe21.AddIngredient(331, 6);
		newRecipe21.AddIngredient(210, 2);
		newRecipe21.AddTile(18);
		newRecipe21.Register();
		Recipe newRecipe22 = GetNewRecipe(952);
		newRecipe22.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		newRecipe22.AddIngredient(150, 8);
		newRecipe22.AddTile(18);
		newRecipe22.Register();
		Recipe newRecipe23 = GetNewRecipe(328);
		newRecipe23.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		newRecipe23.AddIngredient(173, 8);
		newRecipe23.AddTile(18);
		newRecipe23.Register();
		Recipe newRecipe24 = GetNewRecipe(1298);
		newRecipe24.AddRecipeGroup(RecipeGroupID.IronBar, 2);
		newRecipe24.AddIngredient(170, 6);
		newRecipe24.AddIngredient(275, 2);
		newRecipe24.AddTile(18);
		newRecipe24.Register();
		Recipe newRecipe25 = GetNewRecipe(1528, 10);
		newRecipe25.AddIngredient(1533, 1);
		newRecipe25.AddIngredient(48, 10);
		newRecipe25.AddTile(16);
		newRecipe25.Register();
		Recipe newRecipe26 = GetNewRecipe(1532, 10);
		newRecipe26.AddIngredient(1537, 1);
		newRecipe26.AddIngredient(48, 10);
		newRecipe26.AddTile(16);
		newRecipe26.Register();
		Recipe newRecipe27 = GetNewRecipe(1529, 10);
		newRecipe27.AddIngredient(1534, 1);
		newRecipe27.AddIngredient(48, 10);
		newRecipe27.AddTile(16);
		newRecipe27.Register();
		Recipe newRecipe28 = GetNewRecipe(1530, 10);
		newRecipe28.AddIngredient(1535, 1);
		newRecipe28.AddIngredient(48, 10);
		newRecipe28.AddTile(16);
		newRecipe28.Register();
		Recipe newRecipe29 = GetNewRecipe(1531, 10);
		newRecipe29.AddIngredient(1536, 1);
		newRecipe29.AddIngredient(48, 10);
		newRecipe29.AddTile(16);
		newRecipe29.Register();
		Recipe newRecipe30 = GetNewRecipe(832);
		newRecipe30.AddIngredient(9, 8);
		newRecipe30.AddIngredient(ModContent.ItemType<LivingLeaf>(), 4);
		newRecipe30.AddTile(18);
		newRecipe30.Register();
		Recipe newRecipe31 = GetNewRecipe(933);
		newRecipe31.AddIngredient(9, 4);
		newRecipe31.AddIngredient(ModContent.ItemType<LivingLeaf>(), 6);
		newRecipe31.AddTile(18);
		newRecipe31.Register();
		Recipe newRecipe32 = GetNewRecipe(2196);
		newRecipe32.AddIngredient(9, 10);
		newRecipe32.AddIngredient(ModContent.ItemType<LivingLeaf>(), 6);
		newRecipe32.AddTile(18);
		newRecipe32.Register();
		Recipe newRecipe33 = GetNewRecipe(3360);
		newRecipe33.AddIngredient(620, 8);
		newRecipe33.AddIngredient(ModContent.ItemType<LivingLeaf>(), 4);
		newRecipe33.AddTile(18);
		newRecipe33.Register();
		Recipe newRecipe34 = GetNewRecipe(3361);
		newRecipe34.AddIngredient(620, 4);
		newRecipe34.AddIngredient(ModContent.ItemType<LivingLeaf>(), 6);
		newRecipe34.AddTile(18);
		newRecipe34.Register();
		Recipe newRecipe35 = GetNewRecipe(620);
		newRecipe35.AddIngredient(ModContent.ItemType<LivingMahoganyWall>(), 4);
		newRecipe35.AddTile(304);
		newRecipe35.Register();
		Recipe newRecipe36 = GetNewRecipe(3347);
		newRecipe36.AddIngredient(ModContent.ItemType<FossilPlatform>(), 2);
		newRecipe36.Register();
		Recipe newRecipe37 = GetNewRecipe(4271);
		newRecipe37.AddIngredient(ModContent.ItemType<Blood>(), 6);
		newRecipe37.AddIngredient(75, 3);
		newRecipe37.AddTile(26);
		newRecipe37.Register();
		Recipe newRecipe38 = GetNewRecipe(3601);
		newRecipe38.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 12);
		newRecipe38.AddIngredient(ModContent.ItemType<CelestialFragment>(), 12);
		newRecipe38.AddIngredient(ModContent.ItemType<WhiteDwarfFragment>(), 12);
		newRecipe38.AddTile(412);
		newRecipe38.Register();
		Recipe newRecipe39 = GetNewRecipe(4022);
		newRecipe39.AddIngredient(ModContent.ItemType<GoldDuck>(), 1);
		newRecipe39.AddTile(96);
		newRecipe39.Register();
		Recipe newRecipe40 = GetNewRecipe(4022);
		newRecipe40.AddIngredient(ModContent.ItemType<GoldDumboOctopus>(), 1);
		newRecipe40.AddTile(96);
		newRecipe40.Register();
		Recipe newRecipe41 = GetNewRecipe(4022);
		newRecipe41.AddIngredient(ModContent.ItemType<GoldLobster>(), 1);
		newRecipe41.AddTile(96);
		newRecipe41.Register();
		Recipe newRecipe42 = GetNewRecipe(4403);
		newRecipe42.AddIngredient(ModContent.ItemType<Lobster>(), 1);
		newRecipe42.AddTile(96);
		newRecipe42.Register();
		Recipe newRecipe43 = GetNewRecipe(4403);
		newRecipe43.AddIngredient(ModContent.ItemType<BlueLobster>(), 1);
		newRecipe43.AddTile(96);
		newRecipe43.Register();
		Recipe newRecipe44 = GetNewRecipe(4034);
		newRecipe44.AddIngredient(ModContent.ItemType<MagmaGill>(), 2);
		newRecipe44.AddTile(96);
		newRecipe44.Register();
		Recipe newRecipe45 = GetNewRecipe(4034);
		newRecipe45.AddIngredient(ModContent.ItemType<FlamingCrackGut>(), 2);
		newRecipe45.AddTile(96);
		newRecipe45.Register();
		Recipe newRecipe46 = GetNewRecipe(9);
		newRecipe46.AddIngredient(ModContent.ItemType<SmoothWood>(), 1);
		newRecipe46.AddTile(106);
		newRecipe46.Register();
		Recipe newRecipe47 = GetNewRecipe(621);
		newRecipe47.AddIngredient(ModContent.ItemType<CratedPearlwoodBlock>(), 1);
		newRecipe47.AddTile(106);
		newRecipe47.Register();
		Recipe newRecipe48 = GetNewRecipe(619);
		newRecipe48.AddIngredient(ModContent.ItemType<ChiseledEbonwoodBlock>(), 1);
		newRecipe48.AddTile(106);
		newRecipe48.Register();
		Recipe newRecipe49 = GetNewRecipe(911);
		newRecipe49.AddIngredient(ModContent.ItemType<PlankedShadewoodBlock>(), 1);
		newRecipe49.AddTile(106);
		newRecipe49.Register();
		Recipe newRecipe50 = GetNewRecipe(2503);
		newRecipe50.AddIngredient(ModContent.ItemType<LeveledBorealwoodBlock>(), 1);
		newRecipe50.AddTile(106);
		newRecipe50.Register();
		Recipe newRecipe51 = GetNewRecipe(2504);
		newRecipe51.AddIngredient(ModContent.ItemType<BoxedPalmwoodBlock>(), 1);
		newRecipe51.AddTile(106);
		newRecipe51.Register();
		Recipe newRecipe52 = GetNewRecipe(5215);
		newRecipe52.AddIngredient(ModContent.ItemType<TwistedAshwoodBlock>(), 1);
		newRecipe52.AddTile(106);
		newRecipe52.Register();
		Recipe newRecipe53 = GetNewRecipe(620);
		newRecipe53.AddIngredient(ModContent.ItemType<ProcessedMahoganyBlock>(), 1);
		newRecipe53.AddTile(106);
		newRecipe53.Register();
		Recipe newRecipe54 = GetNewRecipe(2260);
		newRecipe54.AddIngredient(ModContent.ItemType<DynastyWoodShojiBlock>(), 1);
		newRecipe54.AddTile(106);
		newRecipe54.Register();
		Recipe newRecipe55 = GetNewRecipe(1729);
		newRecipe55.AddIngredient(ModContent.ItemType<HauntedSpookyWoodBlock>(), 1);
		newRecipe55.AddTile(106);
		newRecipe55.Register();
	}

	public override void AddRecipeGroups()
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Expected O, but got Unknown
		if (RecipeGroup.recipeGroups.TryGetValue(RecipeGroupID.Wood, out var woodGroup))
		{
			woodGroup.ValidItems.Add(ModContent.ItemType<YewWood>());
			woodGroup.ValidItems.Add(ModContent.ItemType<Deadwood>());
			woodGroup.ValidItems.Add(ModContent.ItemType<EvergreenBlock>());
		}
		if (RecipeGroup.recipeGroups.TryGetValue(RecipeGroupID.Fruit, out var fruitGroup))
		{
			fruitGroup.ValidItems.Add(ModContent.ItemType<Aril>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Cranberry>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Kumquat>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Lychee>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Mangosteen>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Persimmon>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Raspberry>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Soursop>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Fig>());
			fruitGroup.ValidItems.Add(ModContent.ItemType<Tamarind>());
		}
		string any = Language.GetTextValue("LegacyMisc.37");
		RecipeGroup group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(20)
		})), new int[2] { 20, 703 });
		AnyCopperBarGroup = RecipeGroup.RegisterGroup("CopperBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(21)
		})), new int[2] { 21, 705 });
		AnySilverBarGroup = RecipeGroup.RegisterGroup("SilverBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(19)
		})), new int[2] { 19, 706 });
		AnyGoldBarGroup = RecipeGroup.RegisterGroup("GoldBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(57)
		})), new int[2] { 57, 1257 });
		AnyDemoniteBarGroup = RecipeGroup.RegisterGroup("DemoniteBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(381)
		})), new int[2] { 381, 1184 });
		AnyCobaltBarGroup = RecipeGroup.RegisterGroup("CobaltBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(382)
		})), new int[2] { 382, 1191 });
		AnyMythrilBarGroup = RecipeGroup.RegisterGroup("MythrilBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(391)
		})), new int[2] { 391, 1198 });
		AnyAdamantiteBarGroup = RecipeGroup.RegisterGroup("AdamantiteBar", group);
		group = new RecipeGroup((Func<string>)(() => RecipeGroupAnyText.Format(new object[2]
		{
			any,
			Lang.GetItemNameValue(5437)
		})), new int[5] { 5358, 5437, 5361, 5360, 5359 });
		AnyShellphoneGroup = RecipeGroup.RegisterGroup("ShellphoneDummy", group);
	}
}
