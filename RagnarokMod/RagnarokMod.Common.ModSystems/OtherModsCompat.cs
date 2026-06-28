using System.Reflection;
using RagnarokMod.Common.Configs;
using RagnarokMod.Items;
using RagnarokMod.Items.BardItems.Armor;
using RagnarokMod.Items.BardItems.CalamityOverrides;
using RagnarokMod.Items.HealerItems.Armor;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace RagnarokMod.Common.ModSystems;

public class OtherModsCompat : ModSystem
{
	public static bool tbr_loaded;

	public static bool tbr_defense_damage;

	public static bool tbr_configs_edited;

	private static Mod ThoriumRework;

	private int timer = 0;

	public override void PostAddRecipes()
	{
		Mod CalamityBardHealer = default(Mod);
		if (!ModLoader.TryGetMod("CalamityBardHealer", ref CalamityBardHealer))
		{
			return;
		}
		if (ModContent.GetInstance<ModCompatConfig>().item_deduplication_mode == CalamityBardHealer_selection_mode.Off)
		{
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<AerospecBard>(), "AerospecHeadphones");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<AerospecHealer>(), "AerospecBiretta");
			if (!ModLoader.HasMod("InfernalEclipseAPI") && !ModLoader.HasMod("WHummusMultiModBalancing"))
			{
				ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<AuricTeslaFrilledHelmet>(), "AuricTeslaFeatheredHeadwear");
				ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<AuricTeslaHealerHead>(), "AuricTeslaValkyrieVisage");
			}
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<BloodflareHeadHealer>(), "BloodflareRitualistMask");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<BloodflareHeadBard>(), "BloodflareSirenSkull");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<DaedalusHeadHealer>(), "DaedalusCowl");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<DaedalusHeadBard>(), "DaedalusHat");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<GodSlayerHeadBard>(), "GodSlayerDeathsingerCowl");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<SilvaHeadHealer>(), "SilvaGuardianHelmet");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<StatigelHeadBard>(), "StatigelEarrings");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<StatigelHeadHealer>(), "StatigelFoxMask");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<TarragonShroud>(), "TarragonChapeau");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<TarragonCowl>(), "TarragonParagonCrown");
			if (ModLoader.HasMod("CatalystMod"))
			{
				ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<IntergelacticRobohelm>(), "IntergelacticCloche");
				ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<IntergelacticRamhelm>(), "IntergelacticProtectorHelm");
			}
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<AnahitasArpeggioOverride>(), "AnahitasArpeggio");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<BelchingSaxophoneOverride>(), "BelchingSaxophone");
			ExchangeRecipe(CalamityBardHealer, ModContent.ItemType<FaceMelterOverride>(), "FaceMelter");
		}
		else if (ModContent.GetInstance<ModCompatConfig>().item_deduplication_mode == CalamityBardHealer_selection_mode.Ragnarok)
		{
			RemoveOtherModRecipe(CalamityBardHealer, "AerospecHeadphones");
			RemoveOtherModRecipe(CalamityBardHealer, "AerospecBiretta");
			if (!ModLoader.HasMod("InfernalEclipseAPI") && !ModLoader.HasMod("WHummusMultiModBalancing"))
			{
				RemoveOtherModRecipe(CalamityBardHealer, "AuricTeslaFeatheredHeadwear");
				RemoveOtherModRecipe(CalamityBardHealer, "AuricTeslaValkyrieVisage");
			}
			RemoveOtherModRecipe(CalamityBardHealer, "BloodflareRitualistMask");
			RemoveOtherModRecipe(CalamityBardHealer, "BloodflareSirenSkull");
			RemoveOtherModRecipe(CalamityBardHealer, "DaedalusCowl");
			RemoveOtherModRecipe(CalamityBardHealer, "DaedalusHat");
			RemoveOtherModRecipe(CalamityBardHealer, "GodSlayerDeathsingerCowl");
			RemoveOtherModRecipe(CalamityBardHealer, "SilvaGuardianHelmet");
			RemoveOtherModRecipe(CalamityBardHealer, "StatigelEarrings");
			RemoveOtherModRecipe(CalamityBardHealer, "StatigelFoxMask");
			RemoveOtherModRecipe(CalamityBardHealer, "TarragonChapeau");
			RemoveOtherModRecipe(CalamityBardHealer, "TarragonParagonCrown");
			if (ModLoader.HasMod("CatalystMod"))
			{
				if (!ModLoader.HasMod("InfernalEclipseAPI") || !ModLoader.HasMod("WHummusMultiModBalancing"))
				{
				}
				RemoveOtherModRecipe(CalamityBardHealer, "IntergelacticCloche");
				RemoveOtherModRecipe(CalamityBardHealer, "IntergelacticProtectorHelm");
			}
		}
		else
		{
			RemoveOwnRecipe(ModContent.ItemType<AerospecBard>());
			RemoveOwnRecipe(ModContent.ItemType<AerospecHealer>());
			if (!ModLoader.HasMod("InfernalEclipseAPI") && !ModLoader.HasMod("WHummusMultiModBalancing"))
			{
				RemoveOwnRecipe(ModContent.ItemType<AuricTeslaFrilledHelmet>());
				RemoveOwnRecipe(ModContent.ItemType<AuricTeslaHealerHead>());
			}
			RemoveOwnRecipe(ModContent.ItemType<BloodflareHeadHealer>());
			RemoveOwnRecipe(ModContent.ItemType<BloodflareHeadBard>());
			RemoveOwnRecipe(ModContent.ItemType<DaedalusHeadHealer>());
			RemoveOwnRecipe(ModContent.ItemType<DaedalusHeadBard>());
			RemoveOwnRecipe(ModContent.ItemType<GodSlayerHeadBard>());
			RemoveOwnRecipe(ModContent.ItemType<SilvaHeadHealer>());
			RemoveOwnRecipe(ModContent.ItemType<StatigelHeadBard>());
			RemoveOwnRecipe(ModContent.ItemType<StatigelHeadHealer>());
			RemoveOwnRecipe(ModContent.ItemType<TarragonShroud>());
			RemoveOwnRecipe(ModContent.ItemType<TarragonCowl>());
			RemoveOwnRecipe(ModContent.ItemType<IntergelacticRobohelm>());
			RemoveOwnRecipe(ModContent.ItemType<IntergelacticRamhelm>());
		}
	}

	public override void PostUpdateEverything()
	{
		if (timer == 300)
		{
			timer = 0;
			if (tbr_loaded && CalamityGamemodeCheck.isBossrush && tbr_configs_edited)
			{
				Main.NewText("Ragnarok Error: Please enable all Bosses in ThoriumBossRework config and set all BossAIs in RagnarokMod Config to TBR or Auto", byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}
		timer++;
	}

	public static bool shouldRagnarokBossAILoad(ThoriumBossRework_selection_mode selected)
	{
		switch (selected)
		{
		case ThoriumBossRework_selection_mode.Ragnarok:
			return true;
		case ThoriumBossRework_selection_mode.Auto:
			if (tbr_loaded)
			{
				return false;
			}
			return true;
		default:
			return false;
		}
	}

	public override void PostSetupContent()
	{
		ModLoader.TryGetMod("ThoriumRework", ref ThoriumRework);
		if (ThoriumRework != null)
		{
			tbr_loaded = true;
			ApplyRagnarokTBRBossChanges();
		}
	}

	public void ApplyRagnarokTBRBossChanges()
	{
		ModConfig tbr_compat = ThoriumRework.Find<ModConfig>("CompatConfig");
		ModConfig tbr_reworktoggles = ThoriumRework.Find<ModConfig>("ReworkTogglesConfig");
		if (tbr_compat == null || tbr_reworktoggles == null)
		{
			return;
		}
		try
		{
			tbr_defense_damage = (bool)((object)tbr_compat).GetType().GetField("defenseDamage", BindingFlags.Instance | BindingFlags.Public).GetValue(tbr_compat);
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().bossrush))
			{
				((object)tbr_compat).GetType().GetField("thorlamityBR", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_compat, false);
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().bird))
			{
				((object)tbr_reworktoggles).GetType().GetField("bird", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().jelly))
			{
				((object)tbr_reworktoggles).GetType().GetField("jelly", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
			{
				((object)tbr_reworktoggles).GetType().GetField("bat", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
			{
				((object)tbr_reworktoggles).GetType().GetField("ges", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().champion))
			{
				((object)tbr_reworktoggles).GetType().GetField("champ", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().scouter))
			{
				((object)tbr_reworktoggles).GetType().GetField("scout", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
			if (shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().strider))
			{
				((object)tbr_reworktoggles).GetType().GetField("strider", BindingFlags.Instance | BindingFlags.Public).SetValue(tbr_reworktoggles, false);
				tbr_configs_edited = true;
			}
		}
		catch
		{
			Mod ragnarok = (Mod)(object)ModContent.GetInstance<RagnarokMod>();
			ragnarok.Logger.Error((object)"Ragnarok Error: Failed to read and modify TBReworked config. Fallback to Auto config");
			ModContent.GetInstance<BossConfig>().bird = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().jelly = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().viscount = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().granite = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().champion = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().scouter = ThoriumBossRework_selection_mode.Auto;
			ModContent.GetInstance<BossConfig>().strider = ThoriumBossRework_selection_mode.Auto;
		}
	}

	public void ExchangeRecipe(Mod othermod, int ritemtype, string oitemname)
	{
		try
		{
			Recipe recipe_ragnarok_to_othermod = Recipe.Create(othermod.Find<ModItem>(oitemname).Type, 1);
			recipe_ragnarok_to_othermod.AddIngredient(ritemtype, 1).AddTile(26);
			recipe_ragnarok_to_othermod.Register();
			Recipe recipe_othermod_to_ragnarok = Recipe.Create(ritemtype, 1);
			recipe_othermod_to_ragnarok.AddIngredient(othermod.Find<ModItem>(oitemname).Type, 1).AddTile(26);
			recipe_othermod_to_ragnarok.Register();
		}
		catch
		{
			Mod ragnarok = (Mod)(object)ModContent.GetInstance<RagnarokMod>();
			ragnarok.Logger.Error((object)("Ragnarok Error: Failed to create exchange recipe for " + oitemname + " of another mod. Does this item even exist?"));
		}
	}

	public void RemoveOwnRecipe(int ritemtype)
	{
		GetRecipe finder = new GetRecipe();
		try
		{
			finder.LookFor(ritemtype, 1);
			foreach (Recipe item in finder.Search())
			{
				RecipeHelper helper = new RecipeHelper(item);
				helper.Disable();
			}
		}
		catch
		{
			Mod ragnarok = (Mod)(object)ModContent.GetInstance<RagnarokMod>();
			ragnarok.Logger.Error((object)"Ragnarok Error: Failed to remove own recipe.");
		}
	}

	public void RemoveOtherModRecipe(Mod othermod, string oitemname)
	{
		GetRecipe finder = new GetRecipe();
		try
		{
			finder.LookFor(othermod.Find<ModItem>(oitemname).Type, 1);
			foreach (Recipe item in finder.Search())
			{
				RecipeHelper helper = new RecipeHelper(item);
				helper.Disable();
			}
		}
		catch
		{
			Mod ragnarok = (Mod)(object)ModContent.GetInstance<RagnarokMod>();
			ragnarok.Logger.Error((object)("Ragnarok Error: Failed to remove recipe for " + oitemname + " of another mod. Does this item even exist?"));
		}
	}
}
