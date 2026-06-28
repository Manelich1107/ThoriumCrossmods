using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Tiles;
using ThoriumRework.Items;

namespace ThoriumRework;

public class RecipeChanges : ModSystem
{
	public override void AddRecipes()
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks && ModContent.GetInstance<ItemReworksConfig>().ThoriumRevolver)
		{
			Recipe.Create(ModContent.ItemType<ThoriumRevolver>(), 1).AddIngredient(ModContent.ItemType<ThoriumBar>(), 8).AddTile(ModContent.TileType<ThoriumAnvil>())
				.Register();
		}
	}

	public override void PostAddRecipes()
	{
		bool recipeChangesForTerraStuff = !ModLoader.HasMod("CalamityBardHealer") && ModContent.GetInstance<CompatConfig>().terraItemsFix;
		Mod fargo = default(Mod);
		bool hasFargo = ModLoader.TryGetMod("FargowiltasSouls", ref fargo);
		Mod calamity = default(Mod);
		bool hasCalamity = ModLoader.TryGetMod("CalamityMod", ref calamity);
		bool postDoGRag = ModContent.GetInstance<CompatConfig>().postDoGRag;
		bool vanillaBard = ModContent.GetInstance<CompatConfig>().vanillaBard;
		Mod thorium = default(Mod);
		bool num = ModLoader.TryGetMod("ThoriumMod", ref thorium);
		int whiteDwarfFragmentType = thorium.Find<ModItem>("WhiteDwarfFragment").Type;
		int shootingStarFragmentType = thorium.Find<ModItem>("ShootingStarFragment").Type;
		int celestialStarFragmentType = thorium.Find<ModItem>("CelestialFragment").Type;
		int infernoEssenceType = thorium.Find<ModItem>("InfernoEssence").Type;
		int oceanEssenceType = thorium.Find<ModItem>("OceanEssence").Type;
		int deathEssenceType = thorium.Find<ModItem>("DeathEssence").Type;
		int doomSayersCoinType = thorium.Find<ModItem>("DoomSayersCoin").Type;
		if (!num)
		{
			return;
		}
		ModItem h = default(ModItem);
		Item result = default(Item);
		Item ingredient = default(Item);
		for (int i = 0; i < Recipe.numRecipes; i++)
		{
			if (hasFargo && Main.recipe[i].HasResult(fargo.Find<ModItem>("EternitySoul").Type) && ((ModType)this).Mod.TryFind<ModItem>("HelheimSoul", ref h))
			{
				Main.recipe[i].AddIngredient(h.Type, 1);
			}
			else if (hasCalamity)
			{
				if (Main.recipe[i].HasResult(doomSayersCoinType))
				{
					Main.recipe[i].AddIngredient(calamity.Find<ModItem>("MeldBlob").Type, 2);
					if (postDoGRag)
					{
						Main.recipe[i].AddIngredient(calamity.Find<ModItem>("DivineGeode").Type, 1);
					}
				}
				else if (Main.recipe[i].HasResult(3601) && Main.recipe[i].HasIngredient(whiteDwarfFragmentType) && Main.recipe[i].HasIngredient(shootingStarFragmentType) && Main.recipe[i].HasIngredient(celestialStarFragmentType))
				{
					Main.recipe[i].AddIngredient(calamity.Find<ModItem>("MeldBlob").Type, 12);
				}
				else if (postDoGRag)
				{
					if (Main.recipe[i].HasIngredient(infernoEssenceType) || Main.recipe[i].HasIngredient(oceanEssenceType) || Main.recipe[i].HasIngredient(deathEssenceType))
					{
						if (Main.recipe[i].requiredTile.Remove(412))
						{
							Main.recipe[i].requiredTile.Add(((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type);
						}
					}
					else if (Main.recipe[i].HasResult(calamity.Find<ModItem>("AuricBar").Type))
					{
						Main.recipe[i].AddIngredient(infernoEssenceType, 1);
						Main.recipe[i].AddIngredient(oceanEssenceType, 1);
						Main.recipe[i].AddIngredient(deathEssenceType, 1);
						if (Main.recipe[i].requiredTile.Remove(133))
						{
							Main.recipe[i].requiredTile.Add(((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type);
						}
					}
				}
			}
			if (recipeChangesForTerraStuff)
			{
				if ((Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueFallingTwilight").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueBloodHarvest").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueLightAnguish").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueEmbowelment").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueHallowedScythe").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueCarnwennan").Type)) && Main.recipe[i].HasIngredient(thorium.Find<ModItem>("BrokenHeroFragment").Type))
				{
					if (Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueHallowedScythe").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueCarnwennan").Type))
					{
						Main.recipe[i].AddIngredient(1006, 24);
					}
					else
					{
						Main.recipe[i].AddIngredient(547, 20);
						Main.recipe[i].AddIngredient(548, 20);
						Main.recipe[i].AddIngredient(549, 20);
					}
					Main.recipe[i].RemoveIngredient(thorium.Find<ModItem>("BrokenHeroFragment").Type);
				}
				else if (Main.recipe[i].HasResult(thorium.Find<ModItem>("TerraScythe").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TerraKnife").Type))
				{
					Main.recipe[i].AddIngredient(thorium.Find<ModItem>("BrokenHeroFragment").Type, 3);
				}
			}
			if (vanillaBard)
			{
				if (Main.recipe[i].TryGetResult(494, ref result))
				{
					result.ChangeItemType(ModContent.ItemType<MagicalHarp>());
				}
				else if (Main.recipe[i].TryGetResult(4715, ref result))
				{
					result.ChangeItemType(ModContent.ItemType<StellarTune>());
				}
				else if (Main.recipe[i].TryGetIngredient(494, ref ingredient))
				{
					ingredient.ChangeItemType(ModContent.ItemType<MagicalHarp>());
				}
				else if (Main.recipe[i].TryGetIngredient(4715, ref ingredient))
				{
					ingredient.ChangeItemType(ModContent.ItemType<StellarTune>());
				}
			}
		}
	}

	public override void PostSetupContent()
	{
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1387: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_16de: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2183: Unknown result type (might be due to invalid IL or missing references)
		//IL_246e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2759: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a44: Unknown result type (might be due to invalid IL or missing references)
		Mod infernum = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("InfernumMode", ref infernum) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			try
			{
				if (ModContent.GetInstance<ReworkTogglesConfig>().bird)
				{
					string name = "TheGrandThunderBird";
					int type = ThoriumNPC(name);
					object intro = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Yellow, Color.Cyan, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type,
						new List<float> { 1f, 0.25f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().jelly)
				{
					string name2 = "QueenJellyfish";
					int type2 = ThoriumNPC(name2);
					object intro2 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name2),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type2) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Magenta, Color.Pink, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro2,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro2,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro2,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro2,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro2,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro2, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro2 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type2,
						new List<float> { 1f, 0.75f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name2).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().bat)
				{
					string name3 = "Viscount";
					int type3 = ThoriumNPC(name3);
					object intro3 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name3),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type3) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.DarkRed, Color.Red, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro3,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro3,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro3,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro3,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro3,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro3, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro3 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type3,
						new List<float> { 1f, 0.66f, 0.33f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name3).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().champ)
				{
					string name4 = "BuriedChampion";
					int type4 = ThoriumNPC(name4);
					object intro4 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name4),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type4) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Silver, Color.Gold, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro4,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro4,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro4,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro4,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro4,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro4, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro4 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type4,
						new List<float>
						{
							1f,
							2f / 3f,
							1f / 3f
						},
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name4).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().ges)
				{
					string name5 = "GraniteEnergyStorm";
					int type5 = ThoriumNPC(name5);
					object intro5 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name5),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type5) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.DarkBlue, Color.Cyan, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro5,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro5,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro5,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro5,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro5,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro5, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro5 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type5,
						new List<float> { 1f, 0.1f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name5).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().scout)
				{
					string name6 = "StarScouter";
					int type6 = ThoriumNPC(name6);
					object intro6 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name6),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type6) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Violet, Color.Green, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro6,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro6,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro6,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro6,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro6,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro6, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro6 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type6,
						new List<float> { 1f, 0.75f, 0.25f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name6).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				string name7 = "BoreanStrider";
				int type7 = ThoriumNPC(name7);
				object intro7 = infernum.Call(new object[6]
				{
					"InitializeIntroScreen",
					Language.GetText("Mods.ThoriumRework.InfernumIntros." + name7),
					150,
					true,
					(Func<bool>)(() => NPC.AnyNPCs(type7) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
					(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Cyan, Color.Aquamarine, f1) * f2)
				});
				infernum.Call(new object[3]
				{
					"SetupCompletionEffects",
					intro7,
					(Action)delegate
					{
					}
				});
				infernum.Call(new object[3]
				{
					"SetupLetterAdditionSound",
					intro7,
					(Func<SoundStyle>)(() => SoundID.Run)
				});
				infernum.Call(new object[3]
				{
					"SetupLetterDisplayCompletionRatio",
					intro7,
					(Func<int, float>)((int at) => (float)at / 120f)
				});
				infernum.Call(new object[4]
				{
					"SetupMainSound",
					intro7,
					(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
					(Func<SoundStyle>)(() => SoundID.NPCDeath56)
				});
				infernum.Call(new object[3]
				{
					"SetupScreenCovering",
					intro7,
					Color.Transparent
				});
				infernum.Call(new object[3] { "SetupTextScale", intro7, 1.1f });
				infernum.Call(new object[2] { "RegisterIntroScreen", intro7 });
				infernum.Call(new object[4]
				{
					"RegisterBossBarPhaseInfo",
					type7,
					new List<float> { 1f, 0.5f },
					ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name7).BossHeadTexture, (AssetRequestMode)2).Value
				});
				name7 += "Popped";
				infernum.Call(new object[4]
				{
					"RegisterBossBarPhaseInfo",
					ThoriumNPC(name7),
					new List<float> { 1f, 0.5f },
					ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name7).BossHeadTexture, (AssetRequestMode)2).Value
				});
				if (ModContent.GetInstance<ReworkTogglesConfig>().coznix)
				{
					string name8 = "FallenBeholder";
					int type8 = ThoriumNPC(name8);
					object intro8 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name8),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type8) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Violet, Color.Red, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro8,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro8,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro8,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro8,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro8,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro8, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro8 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type8,
						new List<float> { 1f, 0.5f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name8).BossHeadTexture, (AssetRequestMode)2).Value
					});
					name8 += "2";
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						ThoriumNPC(name8),
						new List<float> { 1f, 0.5f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name8).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().lich)
				{
					string name9 = "Lich";
					int type9 = ThoriumNPC(name9);
					object intro9 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name9),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type9) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.DarkRed, Color.Red, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro9,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro9,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro9,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro9,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro9,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro9, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro9 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type9,
						new List<float> { 1f, 0.5f, 0.25f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name9).BossHeadTexture, (AssetRequestMode)2).Value
					});
					name9 += "Headless";
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						ThoriumNPC(name9),
						new List<float> { 1f, 0.5f, 0.25f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name9).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().abyssion)
				{
					string name10 = "ForgottenOne";
					int type10 = ThoriumNPC(name10);
					object intro10 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name10),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type10) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Blue, Color.LightBlue, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro10,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro10,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro10,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro10,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro10,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro10, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro10 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type10,
						new List<float>
						{
							1f,
							2f / 3f,
							1f / 3f
						},
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name10).BossHeadTexture, (AssetRequestMode)2).Value
					});
					name10 = "ForgottenOneCracked";
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						ThoriumNPC(name10),
						new List<float>
						{
							1f,
							2f / 3f,
							1f / 3f
						},
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name10).BossHeadTexture, (AssetRequestMode)2).Value
					});
					name10 = "ForgottenOneReleased";
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						ThoriumNPC(name10),
						new List<float>
						{
							1f,
							2f / 3f,
							1f / 3f
						},
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name10).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().rag)
				{
					string name11 = "SlagFury";
					int type11 = ThoriumNPC(name11);
					object intro11 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name11),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type11) && (Main.npc[NPC.FindFirstNPC(type11)].ai[0] > 1f || Main.npc[NPC.FindFirstNPC(type11)].GetLifePercent() < 1f) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.DarkOrange, Color.Gold, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro11,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro11,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro11,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro11,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro11,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro11, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro11 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type11,
						new List<float> { 1f, 0.66f, 0.33f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name11).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().rag)
				{
					string name12 = "Aquaius";
					int type12 = ThoriumNPC(name12);
					object intro12 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name12),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type12) && (Main.npc[NPC.FindFirstNPC(type12)].ai[0] > 1f || Main.npc[NPC.FindFirstNPC(type12)].GetLifePercent() < 1f) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Cyan, Color.Aquamarine, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro12,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro12,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro12,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro12,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro12,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro12, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro12 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type12,
						new List<float> { 1f, 0.66f, 0.33f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name12).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().rag)
				{
					string name13 = "Omnicide";
					int type13 = ThoriumNPC(name13);
					object intro13 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name13),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type13) && (Main.npc[NPC.FindFirstNPC(type13)].ai[0] > 1f || Main.npc[NPC.FindFirstNPC(type13)].GetLifePercent() < 1f) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Green, Color.Lime, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro13,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro13,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro13,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro13,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro13,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro13, 1.1f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro13 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type13,
						new List<float> { 1f, 0.66f, 0.33f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name13).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
				if (ModContent.GetInstance<ReworkTogglesConfig>().rag)
				{
					string name14 = "DreamEater";
					int type14 = ThoriumNPC(name14);
					object intro14 = infernum.Call(new object[6]
					{
						"InitializeIntroScreen",
						Language.GetText("Mods.ThoriumRework.InfernumIntros." + name14),
						150,
						true,
						(Func<bool>)(() => NPC.AnyNPCs(type14) && (bool)infernum.Call(new object[1] { "GetInfernumActive" })),
						(Func<float, float, Color>)((float f1, float f2) => Color.Lerp(Color.Purple, Color.Violet, f1) * f2)
					});
					infernum.Call(new object[3]
					{
						"SetupCompletionEffects",
						intro14,
						(Action)delegate
						{
						}
					});
					infernum.Call(new object[3]
					{
						"SetupLetterAdditionSound",
						intro14,
						(Func<SoundStyle>)(() => SoundID.Run)
					});
					infernum.Call(new object[3]
					{
						"SetupLetterDisplayCompletionRatio",
						intro14,
						(Func<int, float>)((int at) => (float)at / 120f)
					});
					infernum.Call(new object[4]
					{
						"SetupMainSound",
						intro14,
						(Func<int, int, float, float, bool>)((int atr, int at, float tdi, float ldcr) => false),
						(Func<SoundStyle>)(() => SoundID.NPCDeath56)
					});
					infernum.Call(new object[3]
					{
						"SetupScreenCovering",
						intro14,
						Color.Transparent
					});
					infernum.Call(new object[3] { "SetupTextScale", intro14, 1.45f });
					infernum.Call(new object[2] { "RegisterIntroScreen", intro14 });
					infernum.Call(new object[4]
					{
						"RegisterBossBarPhaseInfo",
						type14,
						new List<float> { 1f, 0.5f, 0.25f },
						ModContent.Request<Texture2D>(thorium.Find<ModNPC>(name14).BossHeadTexture, (AssetRequestMode)2).Value
					});
				}
			}
			catch
			{
			}
		}
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity) || !ModContent.GetInstance<CompatConfig>().thorlamityBR)
		{
			return;
		}
		try
		{
			List<(int, int, Action<int>, int, bool, float, int[], int[])> obj2 = calamity.Call(new object[1] { "GetBossRushEntries" }) as List<(int, int, Action<int>, int, bool, float, int[], int[])>;
			List<(int, int, Action<int>, int, bool, float, int[], int[])> bossRushEntries = new List<(int, int, Action<int>, int, bool, float, int[], int[])>();
			foreach (var entry in obj2)
			{
				if (entry.Item1 == 4)
				{
					bossRushEntries.Add((ThoriumNPC("QueenJellyfish"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("QueenJellyfish"),
						ThoriumNPC("SpittingJellyfish"),
						ThoriumNPC("ZealousJellyfish"),
						ThoriumNPC("DistractingJellyfish")
					}, new int[1] { ThoriumNPC("QueenJellyfish") }));
				}
				else if (entry.Item1 == 50)
				{
					bossRushEntries.Add((ThoriumNPC("TheGrandThunderBird"), 1, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[1] { ThoriumNPC("TheGrandThunderBird") }, new int[2]
					{
						ThoriumNPC("StormHatchling"),
						ThoriumNPC("TheGrandThunderBird")
					}));
				}
				else if (entry.Item1 == 262)
				{
					bossRushEntries.Add((ThoriumNPC("Lich"), -1, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[2]
					{
						ThoriumNPC("Lich"),
						ThoriumNPC("LichHeadless")
					}, new int[2]
					{
						ThoriumNPC("Lich"),
						ThoriumNPC("LichHeadless")
					}));
				}
				bossRushEntries.Add(entry);
				if (entry.Item1 == 4)
				{
					bossRushEntries.Add((ThoriumNPC("Viscount"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, 0, true, 0f, new int[2]
					{
						ThoriumNPC("Viscount"),
						ThoriumNPC("BiteyBaby")
					}, new int[1] { ThoriumNPC("Viscount") }));
				}
				else if (entry.Item1 == 35)
				{
					bossRushEntries.Add((ThoriumNPC("BuriedChampion"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, false, 0f, new int[2]
					{
						ThoriumNPC("BuriedChampion"),
						ThoriumNPC("FallenChampion2")
					}, new int[1] { ThoriumNPC("BuriedChampion") }));
					bossRushEntries.Add((ThoriumNPC("GraniteEnergyStorm"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("GraniteEnergyStorm"),
						ThoriumNPC("CoalescedEnergy"),
						ThoriumNPC("EncroachingEnergy"),
						ThoriumNPC("EnergyConduit")
					}, new int[1] { ThoriumNPC("GraniteEnergyStorm") }));
				}
				else if (entry.Item1 == 113)
				{
					bossRushEntries.Add((ThoriumNPC("FallenBeholder"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[3]
					{
						ThoriumNPC("Beholder"),
						ThoriumNPC("FallenBeholder"),
						ThoriumNPC("FallenBeholder2")
					}, new int[2]
					{
						ThoriumNPC("FallenBeholder"),
						ThoriumNPC("FallenBeholder2")
					}));
				}
				else if (entry.Item1 == 262)
				{
					bossRushEntries.Add((ThoriumNPC("ForgottenOne"), 1, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, false, 0f, new int[4]
					{
						ThoriumNPC("AbyssalSpawn"),
						ThoriumNPC("ForgottenOne"),
						ThoriumNPC("ForgottenOneCracked"),
						ThoriumNPC("ForgottenOneReleased")
					}, new int[3]
					{
						ThoriumNPC("ForgottenOne"),
						ThoriumNPC("ForgottenOneCracked"),
						ThoriumNPC("ForgottenOneReleased")
					}));
				}
				else if (entry.Item1 == 266)
				{
					bossRushEntries.Add((ThoriumNPC("StarScouter"), 0, delegate(int num)
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), num);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("StarScouter"),
						ThoriumNPC("PyroCore"),
						ThoriumNPC("CryoCore"),
						ThoriumNPC("BioCore")
					}, new int[1] { ThoriumNPC("StarScouter") }));
				}
				else if (entry.Item1 == calamity.Find<ModNPC>("DevourerofGodsHead").Type)
				{
					bossRushEntries.Add((ThoriumNPC("DreamEater"), -1, delegate
					{
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Unknown result type (might be due to invalid IL or missing references)
						byte num = Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0);
						NPC.SpawnOnPlayer((int)num, ThoriumNPC("SlagFury"));
						NPC.SpawnOnPlayer((int)num, ThoriumNPC("Aquaius"));
						NPC.SpawnOnPlayer((int)num, ThoriumNPC("Omnicide"));
					}, 0, true, 0f, new int[4]
					{
						ThoriumNPC("DreamEater"),
						ThoriumNPC("SlagFury"),
						ThoriumNPC("Aquaius"),
						ThoriumNPC("Omnicide")
					}, new int[1] { ThoriumNPC("DreamEater") }));
				}
			}
			calamity.Call(new object[2] { "SetBossRushEntries", bossRushEntries });
		}
		catch
		{
		}
	}

	private int ThoriumNPC(string name)
	{
		return ModLoader.GetMod("ThoriumMod").Find<ModNPC>(name).Type;
	}
}
