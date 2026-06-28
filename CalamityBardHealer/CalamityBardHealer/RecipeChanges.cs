using System;
using System.Collections.Generic;
using CalamityBardHealer.Items;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer;

public class RecipeChanges : ModSystem
{
	public static RecipeGroup InstrumentAccessories;

	public override void Unload()
	{
		InstrumentAccessories = null;
	}

	public override void AddRecipeGroups()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			InstrumentAccessories = new RecipeGroup((Func<string>)(() => Language.GetTextValue("LegacyMisc.37") + " tier-2 instrument-specific accessories"), new int[4]
			{
				thorium.Find<ModItem>("EpicMouthpiece").Type,
				thorium.Find<ModItem>("StraightMute").Type,
				thorium.Find<ModItem>("GuitarPickClaw").Type,
				thorium.Find<ModItem>("DigitalTuner").Type
			});
		}
		if (InstrumentAccessories != null)
		{
			RecipeGroup.RegisterGroup("CalamityBardHealer:InstrumentAccessories", InstrumentAccessories);
		}
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			Recipe.Create(thorium.Find<ModItem>("BloomWeave").Type, 20).AddIngredient(thorium.Find<ModItem>("Cloth").Type, 20).AddIngredient(calamity.Find<ModItem>("LivingShard").Type, 1)
				.AddTile(86)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("UnholyShards").Type, 1).AddIngredient(calamity.Find<ModItem>("BloodOrb").Type, 1).Register();
			Recipe.Create(calamity.Find<ModItem>("BloodOrb").Type, 1).AddIngredient(thorium.Find<ModItem>("UnholyShards").Type, 1).Register();
			Recipe.Create(thorium.Find<ModItem>("BoneReaper").Type, 1).AddIngredient(calamity.Find<ModItem>("AerialiteBar").Type, 10).AddIngredient(154, 4)
				.AddTile(16)
				.Register();
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("AbsorberAffliction").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("AstralInfectionDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("BanishingFire").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("BrainRot").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("BrimstoneFlames").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("BurningBlood").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("SnapClamDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("CrushDepth").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Dragonfire").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("ElementalMix").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Eutrophication").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("GalvanicCorrosion").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("GodSlayerInferno").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("HolyFlames").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Irradiated").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("MiracleBlight").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Nightwither").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Plague").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("RiptideDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("SagePoison").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("ShellfishClaps").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Shred").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("SulphuricPoisoning").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("TemporalSadness").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("Vaporfied").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("VulnerabilityHex").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("WeakBrimstoneFlames").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				calamity.Find<ModBuff>("WhisperingDeath").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("ArmorCrunch").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("BrainRot").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("BurningBlood").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("SulphuricPoisoning").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("VulnerabilityHex").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				calamity.Find<ModBuff>("Withered").Type
			});
			calamity.Call(new object[3]
			{
				"MakeItemExhumable",
				thorium.Find<ModItem>("DreamCatcher").Type,
				ModContent.ItemType<OathofSacrifice>()
			});
			calamity.Call(new object[3]
			{
				"MakeItemExhumable",
				thorium.Find<ModItem>("TheGoodBook").Type,
				ModContent.ItemType<PledgeofSelflessness>()
			});
			calamity.Call(new object[3]
			{
				"MakeItemExhumable",
				thorium.Find<ModItem>("HellBell").Type,
				ModContent.ItemType<Gashadokuro>()
			});
			calamity.Call(new object[3]
			{
				"MakeItemExhumable",
				ModContent.ItemType<FireHazard>(),
				ModContent.ItemType<Disaster>()
			});
			int[] countsAsTiles = calamity.Find<ModTile>("DraedonsForge").AdjTiles;
			Array.Resize(ref countsAsTiles, countsAsTiles.Length + 2);
			countsAsTiles[^2] = ((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type;
			countsAsTiles[^1] = ((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type;
			calamity.Find<ModTile>("DraedonsForge").AdjTiles = countsAsTiles;
			int[] countsAsTiles2 = calamity.Find<ModTile>("CosmicAnvil").AdjTiles;
			Array.Resize(ref countsAsTiles2, countsAsTiles2.Length + 1);
			countsAsTiles2[^1] = ((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type;
			calamity.Find<ModTile>("CosmicAnvil").AdjTiles = countsAsTiles2;
		}
	}

	public override void PostAddRecipes()
	{
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054f: Expected O, but got Unknown
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Expected O, but got Unknown
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Expected O, but got Unknown
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Expected O, but got Unknown
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Expected O, but got Unknown
		bool convertItems = ModContent.GetInstance<BalanceConfig>().convertItems;
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity) || !ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			return;
		}
		Item result = default(Item);
		Item ingredient = default(Item);
		Mod ragnarok = default(Mod);
		for (int i = 0; i < Recipe.numRecipes; i++)
		{
			if (convertItems && Main.recipe[i].TryGetResult(calamity.Find<ModItem>("AnahitasArpeggio").Type, ref result))
			{
				result.ChangeItemType(ModContent.ItemType<AnahitasArpeggio>());
			}
			else if (convertItems && Main.recipe[i].TryGetResult(calamity.Find<ModItem>("BelchingSaxophone").Type, ref result))
			{
				result.ChangeItemType(ModContent.ItemType<BelchingSaxophone>());
			}
			else if (convertItems && Main.recipe[i].TryGetResult(calamity.Find<ModItem>("FaceMelter").Type, ref result))
			{
				result.ChangeItemType(ModContent.ItemType<FaceMelter>());
			}
			else if (convertItems && Main.recipe[i].TryGetIngredient(calamity.Find<ModItem>("AnahitasArpeggio").Type, ref ingredient))
			{
				ingredient.ChangeItemType(ModContent.ItemType<AnahitasArpeggio>());
			}
			else if (convertItems && Main.recipe[i].TryGetIngredient(calamity.Find<ModItem>("BelchingSaxophone").Type, ref ingredient))
			{
				ingredient.ChangeItemType(ModContent.ItemType<BelchingSaxophone>());
			}
			else if (convertItems && Main.recipe[i].TryGetIngredient(calamity.Find<ModItem>("FaceMelter").Type, ref ingredient))
			{
				ingredient.ChangeItemType(ModContent.ItemType<FaceMelter>());
			}
			else if (Main.recipe[i].HasResult(thorium.Find<ModItem>("FallingTwilight").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("BloodHarvest").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("LightAnguish").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("Embowelment").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("SongofIceAndFire").Type))
			{
				Main.recipe[i].AddIngredient(calamity.Find<ModItem>("PurifiedGel").Type, 5);
			}
			else if ((Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueFallingTwilight").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueBloodHarvest").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueLightAnguish").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueEmbowelment").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueHallowedScythe").Type) || Main.recipe[i].HasResult(thorium.Find<ModItem>("TrueCarnwennan").Type)) && Main.recipe[i].HasIngredient(thorium.Find<ModItem>("BrokenHeroFragment").Type))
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
				Main.recipe[i].AddIngredient(calamity.Find<ModItem>("LivingShard").Type, 12);
			}
			else if (Main.recipe[i].HasResult(calamity.Find<ModItem>("TerraDisk").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("TerraRay").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("TerraLance").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("TerraFlameburster").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("CosmicBolter").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("PlantationStaff").Type))
			{
				List<Item> r = Main.recipe[i].requiredItem;
				if (r.Count <= 1)
				{
					continue;
				}
				for (int j = 0; j < r.Count; j++)
				{
					if (r[j].type == calamity.Find<ModItem>("LivingShard").Type)
					{
						r.Insert(j, new Item(thorium.Find<ModItem>("BrokenHeroFragment").Type, 1, 0)
						{
							stack = 3
						});
						break;
					}
				}
			}
			else if (Main.recipe[i].HasResult(thorium.Find<ModItem>("LustrousBaton").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("UnfathomableFlesh").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("GreenDragonScale").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("CrystalGeode").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("HallowedCharm").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("ValadiumIngot").Type) || Main.recipe[i].HasIngredient(thorium.Find<ModItem>("LodeStoneIngot").Type))
			{
				if (Main.recipe[i].RemoveTile(134))
				{
					Main.recipe[i].AddTile(16);
				}
			}
			else if (Main.recipe[i].HasResult(calamity.Find<ModItem>("DraedonsForge").Type))
			{
				if (Main.recipe[i].acceptedGroups.Count > 0)
				{
					Main.recipe[i].acceptedGroups.Remove(Main.recipe[i].acceptedGroups[0]);
				}
				List<Item> r2 = Main.recipe[i].requiredItem;
				if (r2.Count > 1 && r2.Remove(r2[1]))
				{
					r2.Insert(1, new Item(thorium.Find<ModItem>("SoulForge").Type, 1, 0)
					{
						stack = 1
					});
				}
				if (ModContent.GetInstance<BalanceConfig>().expensiveDraedonsForge)
				{
					Main.recipe[i].AddIngredient(thorium.Find<ModItem>("TerrariumCore").Type, 3);
				}
			}
			else if (Main.recipe[i].HasResult(calamity.Find<ModItem>("MiracleMatter").Type))
			{
				List<Item> r3 = Main.recipe[i].requiredItem;
				if (r3.Count <= 1)
				{
					continue;
				}
				for (int k = 0; k < r3.Count; k++)
				{
					if (r3[k].type == calamity.Find<ModItem>("MeldBlob").Type)
					{
						r3.Insert(k, new Item(thorium.Find<ModItem>("CelestialFragment").Type, 1, 0)
						{
							stack = r3[k].stack
						});
						r3.Insert(k, new Item(thorium.Find<ModItem>("ShootingStarFragment").Type, 1, 0)
						{
							stack = r3[k].stack
						});
						r3.Insert(k, new Item(thorium.Find<ModItem>("WhiteDwarfFragment").Type, 1, 0)
						{
							stack = r3[k].stack
						});
						break;
					}
				}
			}
			else if (Main.recipe[i].HasResult(calamity.Find<ModItem>("ReaverCuisses").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("ReaverScaleMail").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("ReaverVisage").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("ReaverHelm").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("ReaverHeadgear").Type) || Main.recipe[i].HasResult(calamity.Find<ModItem>("StygianShield").Type))
			{
				Main.recipe[i].AddIngredient(thorium.Find<ModItem>("BloomWeave").Type, 2);
			}
			else if (convertItems && ModLoader.TryGetMod("RagnarokMod", ref ragnarok))
			{
				if (Main.recipe[i].TryGetResult(ragnarok.Find<ModItem>("AnahitasArpeggioOverride").Type, ref result))
				{
					result.ChangeItemType(ModContent.ItemType<AnahitasArpeggio>());
				}
				else if (Main.recipe[i].TryGetResult(ragnarok.Find<ModItem>("BelchingSaxophoneOverride").Type, ref result))
				{
					result.ChangeItemType(ModContent.ItemType<BelchingSaxophone>());
				}
				else if (Main.recipe[i].TryGetResult(ragnarok.Find<ModItem>("FaceMelterOverride").Type, ref result))
				{
					result.ChangeItemType(ModContent.ItemType<FaceMelter>());
				}
				else if (Main.recipe[i].TryGetIngredient(ragnarok.Find<ModItem>("AnahitasArpeggioOverride").Type, ref ingredient))
				{
					ingredient.ChangeItemType(ModContent.ItemType<AnahitasArpeggio>());
				}
				else if (Main.recipe[i].TryGetIngredient(ragnarok.Find<ModItem>("BelchingSaxophoneOverride").Type, ref ingredient))
				{
					ingredient.ChangeItemType(ModContent.ItemType<BelchingSaxophone>());
				}
				else if (Main.recipe[i].TryGetIngredient(ragnarok.Find<ModItem>("FaceMelterOverride").Type, ref ingredient))
				{
					ingredient.ChangeItemType(ModContent.ItemType<FaceMelter>());
				}
			}
		}
	}
}
