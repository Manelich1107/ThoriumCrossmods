using SOTSBardHealer.Items;
using Terraria;
using Terraria.ModLoader;

namespace SOTSBardHealer;

public class SOTSDebuffs : ModSystem
{
	public override void PostSetupContent()
	{
		Mod thorium = default(Mod);
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SOTS", ref sots))
		{
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				sots.Find<ModBuff>("AbyssalInferno").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				sots.Find<ModBuff>("SulfurBurn").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				sots.Find<ModBuff>("EmberOiled").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				sots.Find<ModBuff>("Infected").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				sots.Find<ModBuff>("Shattered").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				sots.Find<ModBuff>("SulfurBurn").Type
			});
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SOTS", ref sots))
		{
			Recipe.Create(sots.Find<ModItem>("VibrantBar").Type, 5).AddIngredient(sots.Find<ModItem>("VibrantOre").Type, 4).AddIngredient(thorium.Find<ModItem>("ThoriumBar").Type, 10)
				.AddIngredient(sots.Find<ModItem>("FragmentOfEarth").Type, 2)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type)
				.Register();
			Recipe.Create(sots.Find<ModItem>("FrigidBar").Type, 5).AddIngredient(sots.Find<ModItem>("FrigidIce").Type, 4).AddIngredient(thorium.Find<ModItem>("ThoriumBar").Type, 10)
				.AddIngredient(sots.Find<ModItem>("FragmentOfPermafrost").Type, 2)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("ThoriumAnvil")).Type)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("aDarksteelAlloy").Type, 1).AddIngredient(sots.Find<ModItem>("AncientSteelBar").Type, 2).AddIngredient(thorium.Find<ModItem>("SmoothCoal").Type, 3)
				.AddIngredient(154, 1)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("ArcaneArmorFabricator")).Type)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("Opal").Type, 3).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 3).AddIngredient(sots.Find<ModItem>("FragmentOfChaos").Type, 1)
				.AddTile(16)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("Aquamarine").Type, 3).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 3).AddIngredient(sots.Find<ModItem>("FragmentOfTide").Type, 1)
				.AddTile(16)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("LifeQuartz").Type, 3).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 3).AddIngredient(sots.Find<ModItem>("FragmentOfChaos").Type, 1)
				.AddTile(16)
				.Register();
			Recipe.Create(thorium.Find<ModItem>("SmoothCoal").Type, 3).AddIngredient(sots.Find<ModItem>("RoyalRubyShard").Type, 3).AddIngredient(sots.Find<ModItem>("FragmentOfEarth").Type, 1)
				.AddTile(16)
				.Register();
			Recipe.Create(sots.Find<ModItem>("PhaseBar").Type, 5).AddIngredient(sots.Find<ModItem>("PhaseOre").Type, 4).AddIngredient(thorium.Find<ModItem>("IllumiteIngot").Type, 10)
				.AddIngredient(sots.Find<ModItem>("FragmentOfChaos").Type, 2)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
			Recipe.Create(sots.Find<ModItem>("PhaseBar").Type, 15).AddIngredient(thorium.Find<ModItem>("IllumiteIngot").Type, 30).AddIngredient(sots.Find<ModItem>("DissolvingBrilliance").Type, 1)
				.AddTile((int)((ModBlockType)thorium.Find<ModTile>("SoulForgeNew")).Type)
				.Register();
		}
	}

	public override void PostAddRecipes()
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		bool hasRagnarok = ModLoader.HasMod("RagnarokMod");
		bool hasCalamity = ModLoader.HasMod("CalamityMod");
		bool hasFargoDLC = ModLoader.HasMod("FargowiltasSouls");
		bool hasFargoSSM = ModLoader.HasMod("ssm") && hasFargoDLC;
		Mod thorium = default(Mod);
		Mod sots = default(Mod);
		if (!ModLoader.TryGetMod("ThoriumMod", ref thorium) || !ModLoader.TryGetMod("SOTS", ref sots))
		{
			return;
		}
		Item boots = default(Item);
		Item boots2 = default(Item);
		Item boots3 = default(Item);
		Item boots4 = default(Item);
		Item insignia = default(Item);
		Mod calamity = default(Mod);
		Item boots5 = default(Item);
		Item boots6 = default(Item);
		for (int i = 0; i < Recipe.numRecipes; i++)
		{
			if (!hasRagnarok)
			{
				ModItem modItem = Main.recipe[i].createItem.ModItem;
				if (((modItem != null) ? ((ModType)modItem).Name : null) == "TerrariumParticleSprinters" && Main.recipe[i].TryGetIngredient(5000, ref boots))
				{
					boots.ChangeItemType((hasFargoDLC && !hasFargoSSM) ? ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type : sots.Find<ModItem>("SubspaceBoosters").Type);
					boots.stack = 1;
					boots.Refresh(true);
					if (hasFargoSSM)
					{
						Main.recipe[i].RemoveIngredient(sots.Find<ModItem>("SubspaceBoosters").Type);
					}
					continue;
				}
			}
			ModItem modItem2 = Main.recipe[i].createItem.ModItem;
			if (((modItem2 != null) ? ((ModType)modItem2).Name : null) == "SoulCharm")
			{
				Main.recipe[i].requiredItem.Insert(Main.recipe[i].requiredItem.Count - 1, new Item(ModContent.ItemType<RingofRest>(), 1, 0)
				{
					stack = 1
				});
				continue;
			}
			ModItem modItem3 = Main.recipe[i].createItem.ModItem;
			if (((modItem3 != null) ? ((ModType)modItem3).Name : null) == "GildedBladeWings" && hasCalamity)
			{
				Main.recipe[i].AddIngredient(ModLoader.GetMod("CalamityMod").Find<ModItem>("AscendantInsignia").Type, 1);
				continue;
			}
			ModItem modItem4 = Main.recipe[i].createItem.ModItem;
			if (((modItem4 != null) ? ((ModType)modItem4).Name : null) == "Tesseract")
			{
				if (hasCalamity)
				{
					Main.recipe[i].AddIngredient(ModLoader.GetMod("CalamityMod").Find<ModItem>("AuricBar").Type, 2);
				}
				if (hasFargoDLC)
				{
					Main.recipe[i].AddIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AbomEnergy").Type, 10);
				}
				continue;
			}
			if (hasFargoDLC)
			{
				ModItem modItem5 = Main.recipe[i].createItem.ModItem;
				if (((modItem5 != null) ? ((ModType)modItem5).Name : null) == "AeolusBoots" && Main.recipe[i].TryGetIngredient((hasCalamity && Main.recipe[i].HasIngredient(ModLoader.GetMod("CalamityMod").Find<ModItem>("AngelTreads").Type)) ? ModLoader.GetMod("CalamityMod").Find<ModItem>("AngelTreads").Type : ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("ZephyrBoots").Type, ref boots2))
				{
					boots2.ChangeItemType(sots.Find<ModItem>("SubspaceBoosters").Type);
					boots2.stack = 1;
					boots2.Refresh(true);
					continue;
				}
			}
			if (hasFargoDLC && !hasCalamity && !hasRagnarok)
			{
				ModItem modItem6 = Main.recipe[i].createItem.ModItem;
				if (((modItem6 != null) ? ((ModType)modItem6).Name : null) == "FlashsparkBoots" && Main.recipe[i].TryGetIngredient(5000, ref boots3))
				{
					boots3.ChangeItemType(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("ZephyrBoots").Type);
					boots3.stack = 1;
					boots3.Refresh(true);
					continue;
				}
			}
			if (hasFargoDLC && !hasCalamity && !hasRagnarok)
			{
				ModItem modItem7 = Main.recipe[i].createItem.ModItem;
				if (((modItem7 != null) ? ((ModType)modItem7).Name : null) == "SupersonicSoul" && Main.recipe[i].TryGetIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type, ref boots4))
				{
					boots4.ChangeItemType(thorium.Find<ModItem>("TerrariumParticleSprinters").Type);
					boots4.stack = 1;
					boots4.Refresh(true);
					continue;
				}
			}
			if (hasFargoDLC)
			{
				ModItem modItem8 = Main.recipe[i].createItem.ModItem;
				if (((modItem8 != null) ? ((ModType)modItem8).Name : null) == "FlightMasterySoul" && Main.recipe[i].TryGetIngredient(hasCalamity ? ModLoader.GetMod("CalamityMod").Find<ModItem>("AscendantInsignia").Type : 4989, ref insignia))
				{
					insignia.ChangeItemType(sots.Find<ModItem>("GildedBladeWings").Type);
					insignia.stack = 1;
					insignia.Refresh(true);
					continue;
				}
			}
			if (hasFargoSSM)
			{
				ModItem modItem9 = Main.recipe[i].createItem.ModItem;
				if (((modItem9 != null) ? ((ModType)modItem9).Name : null) == "GuardianAngelsSoul")
				{
					Main.recipe[i].AddIngredient(ModContent.ItemType<SerpentsTongue>(), 1);
					continue;
				}
			}
			if (!hasCalamity || !ModLoader.TryGetMod("CalamityMod", ref calamity))
			{
				continue;
			}
			ModItem modItem10 = Main.recipe[i].createItem.ModItem;
			if (((modItem10 != null) ? ((ModType)modItem10).Name : null) == "TerrariumParticleSprinters" && hasRagnarok)
			{
				Main.recipe[i].AddIngredient((hasFargoDLC && !Main.recipe[i].HasIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type)) ? ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type : sots.Find<ModItem>("SubspaceBoosters").Type, 1);
				continue;
			}
			ModItem modItem11 = Main.recipe[i].createItem.ModItem;
			if (((modItem11 != null) ? ((ModType)modItem11).Name : null) == "FlashsparkBoots" && Main.recipe[i].TryGetIngredient(5000, ref boots5))
			{
				boots5.ChangeItemType(calamity.Find<ModItem>("AngelTreads").Type);
				boots5.stack = 1;
				boots5.Refresh(true);
				continue;
			}
			ModItem modItem12 = Main.recipe[i].createItem.ModItem;
			if (((modItem12 != null) ? ((ModType)modItem12).Name : null) == "TracersCelestial")
			{
				if (!hasRagnarok && Main.recipe[i].TryGetIngredient((hasFargoDLC && Main.recipe[i].HasIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type)) ? ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type : calamity.Find<ModItem>("AngelTreads").Type, ref boots6))
				{
					boots6.ChangeItemType(thorium.Find<ModItem>("TerrariumParticleSprinters").Type);
					boots6.stack = 1;
					boots6.Refresh(true);
				}
				else
				{
					Main.recipe[i].RemoveIngredient((hasFargoDLC && Main.recipe[i].HasIngredient(ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type)) ? ModLoader.GetMod("FargowiltasSouls").Find<ModItem>("AeolusBoots").Type : calamity.Find<ModItem>("AngelTreads").Type);
				}
			}
		}
	}
}
