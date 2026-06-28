using Redemption.Globals;
using RedemptionBardHealer.Items;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RedemptionBardHealer;

public class ThoriumElementalWeapons : ModSystem
{
	public override void PostSetupContent()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_1410: Unknown result type (might be due to invalid IL or missing references)
		//IL_1416: Expected O, but got Unknown
		Mod mor = default(Mod);
		if (!ModLoader.TryGetMod("Redemption", ref mor) || !ModContent.GetInstance<BalanceConfig>().elements)
		{
			return;
		}
		Item h = new Item();
		int start = 0;
		int end = 0;
		for (int i = ItemID.Count; i < ItemLoader.ItemCount; i++)
		{
			ModItem m = ItemLoader.GetItem(i);
			if (m == null)
			{
				continue;
			}
			if (((ModType)m).Mod.Name == "ThoriumMod")
			{
				if (start == 0)
				{
					start = i;
				}
				else
				{
					end = i;
				}
				string n = ((object)m).GetType().Namespace + "." + ((ModType)m).Name;
				h.SetDefaults(i);
				if (!n.Contains("ThoriumMod.Items") || ((h.useAmmo > 0 || h.ammo > 0) && h.shoot < ProjectileID.Count) || h.damage <= 0 || h.accessory)
				{
					continue;
				}
				if (((ModType)m).Name == "Bongos" || ((ModType)m).Name == "HotHorn" || ((ModType)m).Name == "RocketFist" || ((ModType)m).Name == "Witchblade")
				{
					ElementID.ItemFire[i] = true;
					continue;
				}
				if (((ModType)m).Name == "BoneReaper" || ((ModType)m).Name == "NaiadShiv" || ((ModType)m).Name == "Brinefang" || ((ModType)m).Name == "DukesRegalCarnyx")
				{
					ElementID.ItemWater[i] = true;
					continue;
				}
				if (((ModType)m).Name == "JingleBells")
				{
					ElementID.ItemIce[i] = true;
					continue;
				}
				if (((ModType)m).Name == "Alphorn")
				{
					ElementID.ItemWind[i] = true;
					continue;
				}
				if (((ModType)m).Name == "Bagpipe")
				{
					ElementID.ItemWind[i] = true;
					ElementID.ItemBlood[i] = true;
					continue;
				}
				if (((ModType)m).Name == "Panflute" || ((ModType)m).Name == "BountifulHarvest")
				{
					ElementID.ItemNature[i] = true;
					continue;
				}
				if (((ModType)m).Name.Contains("FallingTwilight") || ((ModType)m).Name.Contains("LightAnguish"))
				{
					ElementID.ItemShadow[i] = true;
					continue;
				}
				if (((ModType)m).Name.Contains("Embowelment") || ((ModType)m).Name == "SonarAmplifier" || ((ModType)m).Name == "BatScythe")
				{
					ElementID.ItemBlood[i] = true;
					continue;
				}
				if (((ModType)m).Name.Contains("Carnwennan"))
				{
					ElementID.ItemHoly[i] = true;
					continue;
				}
				if (((ModType)m).Name == "LifeAndDeath")
				{
					ElementID.ItemHoly[i] = true;
					ElementID.ItemShadow[i] = true;
					continue;
				}
				if (((ModType)m).Name == "TheMaw")
				{
					ElementID.ItemNature[i] = true;
					continue;
				}
				if (((ModType)m).Name == "BrambleShot")
				{
					ElementID.ItemPoison[i] = true;
					continue;
				}
				if (((ModType)m).Name == "Mjolnir")
				{
					ElementID.ItemThunder[i] = true;
					ElementID.ItemCelestial[i] = true;
					continue;
				}
				if (((ModType)m).Name == "Mjolnir")
				{
					ElementID.ItemThunder[i] = true;
					ElementID.ItemCelestial[i] = true;
					continue;
				}
				if (((ModType)m).Name == "ShootingStarBlastGuitar" || ((ModType)m).Name == "SoundSageLament")
				{
					ElementID.ItemCelestial[i] = true;
					continue;
				}
				if (((ModType)m).Name == "AquamarineStaff" || ((ModType)m).Name == "OpalStaff")
				{
					ElementID.ItemArcane[i] = true;
					continue;
				}
				if (n.Contains("BossThePrimordials.Dream") || n.Contains("BossFallenBeholder"))
				{
					ElementID.ItemPsychic[i] = true;
				}
				if (n.Contains("BossThePrimordials.Slag") || n.Contains("Erupt"))
				{
					ElementID.ItemExplosive[i] = true;
				}
				if (n.Contains("BossThePrimordials.Slag") || n.Contains("BossFallenBeholder") || n.Contains("Dragon") || n.Contains("Flame") || n.Contains("Fire") || n.Contains("Hell") || n.Contains("Meteor") || n.Contains("Infern") || n.Contains("Incen") || n.Contains("Ignit") || n.Contains("Burn") || n.Contains("Sun") || n.Contains("Molten") || n.Contains("Obsidian") || n.Contains("Phaseblade") || n.Contains("Phasesaber"))
				{
					ElementID.ItemFire[i] = true;
				}
				if (n.Contains("BossThePrimordials.Aqua") || n.Contains("BossForgottenOne") || n.Contains("BossQueenJellyfish") || n.Contains("Coral") || n.Contains("Aquaite") || n.Contains("Tide"))
				{
					ElementID.ItemWater[i] = true;
				}
				if (n.Contains("BossThePrimordials.Omni") || n.Contains("Nuclear") || n.Contains("Poison") || ((ModType)m).Name.Contains("Thorium"))
				{
					ElementID.ItemPoison[i] = true;
				}
				if (n.Contains("BossThePrimordials.Aqua") || n.Contains("BossThePrimordials.Rhapsodist") || n.Contains("BossBuriedChampion") || n.Contains("Sky") || n.Contains("Wind"))
				{
					ElementID.ItemWind[i] = true;
				}
				if (n.Contains("Energy") || n.Contains("Thunder") || n.Contains("Electr") || n.Contains("BossStarScouter"))
				{
					ElementID.ItemThunder[i] = true;
				}
				if (n.Contains("BossBoreanStrider") || n.Contains("Blizzard") || n.Contains("Icy") || n.Contains("Ice") || n.Contains("Frost") || n.Contains("Frozen") || n.Contains("Cold") || n.Contains("Snow") || n.Contains("Freez"))
				{
					ElementID.ItemIce[i] = true;
				}
				if (n.Contains("BossThePrimordials.Dream") || n.Contains("BossLich") || n.Contains("Dread") || n.Contains("Valadium") || n.Contains("Night") || n.Contains("Midnight") || n.Contains("Shadow"))
				{
					ElementID.ItemShadow[i] = true;
				}
				if (n.Contains("BossThePrimordials.Omni") || n.Contains("BossViscount") || n.Contains("Flesh") || n.Contains("Blood"))
				{
					ElementID.ItemBlood[i] = true;
				}
				if ((!n.Contains("Terrarium") && n.Contains("Terra")) || n.Contains("Blooming") || n.Contains("Cactus"))
				{
					ElementID.ItemNature[i] = true;
				}
				if (n.Contains("Terrarium") || n.Contains("Illumite") || n.Contains("Hallowed"))
				{
					ElementID.ItemHoly[i] = true;
				}
				if (n.Contains("Terrarium") || n.Contains("Soul") || n.Contains("Items.Titan") || n.Contains("Enchanted") || n.Contains("BossBuriedChampion") || n.Contains("BossLich"))
				{
					ElementID.ItemArcane[i] = true;
				}
				if (n.Contains("BossGraniteEnergyStorm") || n.Contains("Obsidian") || n.Contains("Granite") || n.Contains("Lodestone") || n.Contains("Meteor"))
				{
					ElementID.ItemEarth[i] = true;
				}
			}
			else if (((ModType)m).Mod.Name == "CalamityBardHealer")
			{
				end = i;
				if (((ModType)m).Name.Contains("Songofthe") || ((ModType)m).Name == "MilkyWay" || ((ModType)m).Name == "Singularity" || ((ModType)m).Name == "Supercluster" || ((ModType)m).Name == "Syzygy" || ((ModType)m).Name == "InterstellarGuitar")
				{
					ElementID.ItemCelestial[i] = true;
				}
				else if (((ModType)m).Name.Contains("Wulfrum") || ((ModType)m).Name == "ScrapGuitar" || ((ModType)m).Name == "ScuffedKeytar" || ((ModType)m).Name == "ElectricQuarterstaff" || ((ModType)m).Name == "FaceMelter")
				{
					ElementID.ItemThunder[i] = true;
				}
				else if (((ModType)m).Name == "AquaiusAdvice" || ((ModType)m).Name == "AnahitasArpeggio" || ((ModType)m).Name == "TidalForce" || ((ModType)m).Name == "CrystalHydraulophone")
				{
					ElementID.ItemWater[i] = true;
				}
				else if (((ModType)m).Name == "BloomingSaintessDevotion" || ((ModType)m).Name == "TreeWhisperersHarp")
				{
					ElementID.ItemNature[i] = true;
				}
				else if (((ModType)m).Name == "ChristmasCarol")
				{
					ElementID.ItemIce[i] = true;
					ElementID.ItemHoly[i] = true;
				}
				else if (((ModType)m).Name == "ColdShoulder" || ((ModType)m).Name == "ArcticReinforcement")
				{
					ElementID.ItemIce[i] = true;
				}
				else if (((ModType)m).Name == "CottonMouth" || ((ModType)m).Name == "BelchingSaxophone")
				{
					ElementID.ItemWater[i] = true;
					ElementID.ItemPoison[i] = true;
				}
				else if (((ModType)m).Name == "DeathAdder" || ((ModType)m).Name == "FeralKeytar" || ((ModType)m).Name == "PurgatoriumPandemonium")
				{
					ElementID.ItemArcane[i] = true;
					ElementID.ItemFire[i] = true;
					ElementID.ItemBlood[i] = true;
				}
				else if (((ModType)m).Name == "DoomsdayCatharsis" || ((ModType)m).Name == "PhoenicianBeak" || ((ModType)m).Name == "SlagFurysIntent")
				{
					ElementID.ItemFire[i] = true;
				}
				else if (((ModType)m).Name == "DryMouth")
				{
					ElementID.ItemEarth[i] = true;
				}
				else if (((ModType)m).Name == "FilthyFlute")
				{
					ElementID.ItemShadow[i] = true;
				}
				else if (((ModType)m).Name == "HydrogenSulfide" || ((ModType)m).Name == "TectonicPlates")
				{
					ElementID.ItemFire[i] = true;
					ElementID.ItemEarth[i] = true;
				}
				else if (((ModType)m).Name == "SARS" || ((ModType)m).Name == "OmnicidesLaw" || ((ModType)m).Name == "FlightoftheGoliath")
				{
					ElementID.ItemPoison[i] = true;
				}
				else if (((ModType)m).Name == "SpookyMonth")
				{
					ElementID.ItemFire[i] = true;
					ElementID.ItemShadow[i] = true;
				}
				else if (((ModType)m).Name == "Violince")
				{
					ElementID.ItemBlood[i] = true;
				}
				else if (((ModType)m).Name == "WilloftheRagnarok")
				{
					ElementID.ItemArcane[i] = true;
					ElementID.ItemPsychic[i] = true;
				}
				else if (((ModType)m).Name == "Windward" || ((ModType)m).Name == "HarpY" || ((ModType)m).Name == "TheWindmill")
				{
					ElementID.ItemWind[i] = true;
				}
			}
			else
			{
				if (!(((ModType)m).Mod.Name != "Redemption") || ((ModType)m).Mod.Name.EndsWith("BardHealer") || !(((ModType)m).Mod.Name != "ThoriumRework") || !(((ModType)m).Mod.Name != "PrimeRework") || !(((ModType)m).Mod.Name != "GolemRework"))
				{
					continue;
				}
				if (start == 0)
				{
					start = i;
				}
				else
				{
					end = i;
				}
				string n2 = ((object)m).GetType().Namespace.Replace("m.Mod.Name.", "") + "." + ((ModType)m).Name;
				h.SetDefaults(i);
				if (h.damage > 0 && ((h.useAmmo <= 0 && h.ammo <= 0) || h.shoot >= ProjectileID.Count) && !h.accessory)
				{
					if (n2.Contains("Dragon") || n2.Contains("Flame") || n2.Contains("Fire") || n2.Contains("Hell") || n2.Contains("Meteor") || n2.Contains("Infern") || n2.Contains("Incend") || n2.Contains("Incin") || n2.Contains("Ignit") || n2.Contains("Burn") || n2.Contains("Sun") || n2.Contains("Scorch") || n2.Contains("Molten") || n2.Contains("Obsidian") || n2.Contains("Phaseblade") || n2.Contains("Phasesaber"))
					{
						ElementID.ItemFire[i] = true;
					}
					if (n2.Contains("Hydro") || n2.EndsWith("oftheSea") || n2.EndsWith("OfTheSea") || n2.EndsWith("ofTheSea") || n2.EndsWith("OftheSea") || n2.Contains("Ocean") || n2.Contains("Coral") || n2.Contains("Aqua") || n2.Contains("Whirlpool") || n2.Contains("Pool"))
					{
						ElementID.ItemWater[i] = true;
					}
					if (n2.Contains("Poison") || n2.Contains("Acid") || n2.Contains("Sulfur") || n2.Contains("Sulphur") || n2.Contains("Spore"))
					{
						ElementID.ItemPoison[i] = true;
					}
					if (n2.Contains("Sky") || n2.Contains("Aero") || n2.Contains("Aerial") || n2.Contains("Cloud") || n2.Contains("Wind") || n2.Contains("Whirlwind"))
					{
						ElementID.ItemWind[i] = true;
					}
					if (n2.Contains("Energy") || n2.Contains("Thunder") || n2.Contains("Electr"))
					{
						ElementID.ItemThunder[i] = true;
					}
					if (n2.Contains("Frigid") || n2.Contains("Blizzard") || n2.Contains("Icy") || n2.Contains("Ice") || n2.Contains("Frost") || n2.Contains("Frozen") || n2.Contains("Cold") || n2.Contains("Snow") || n2.Contains("Freez") || n2.Contains("Arctic"))
					{
						ElementID.ItemIce[i] = true;
					}
					if (n2.Contains("Dark") || n2.Contains("Dread") || n2.Contains("Night") || n2.Contains("Midnight") || n2.Contains("Shadow") || n2.Contains("Dusk") || n2.Contains("Death") || n2.Contains("Void"))
					{
						ElementID.ItemShadow[i] = true;
					}
					if (n2.Contains("Flesh") || n2.Contains("Blood") || n2.Contains("Gore") || n2.Contains("Organ"))
					{
						ElementID.ItemBlood[i] = true;
					}
					if (n2.StartsWith("Terra") || n2.Contains("Bloom") || n2.Contains("Blossom") || n2.Contains("Flower") || n2.Contains("Cactus") || n2.Contains("Grass") || n2.Contains("Floral") || n2.Contains("Mush") || n2.Contains("Shroom") || n2.Contains("Spore") || n2.Contains("Tree") || n2.Contains("Briar") || n2.Contains("Flora") || n2.Contains("Bee"))
					{
						ElementID.ItemNature[i] = true;
					}
					if (n2.Contains("Holy") || n2.Contains("Hallowed") || n2.Contains("Prismatic"))
					{
						ElementID.ItemHoly[i] = true;
					}
					if (n2.Contains("Arcane") || n2.Contains("Soul") || n2.Contains("Enchanted") || n2.Contains("Wizard") || n2.Contains("Prismatic") || n2.Contains("Spirit"))
					{
						ElementID.ItemArcane[i] = true;
					}
					if (n2.Contains("Earth") || n2.Contains("Obsidian") || n2.Contains("Granite") || n2.Contains("Marble") || n2.Contains("Stone"))
					{
						ElementID.ItemEarth[i] = true;
					}
					if (n2.Contains("Celest") || n2.Contains("Elements") || n2.Contains("Elemental") || n2.Contains("Cosmic") || n2.Contains("Cosmos") || n2.Contains("Univers") || n2.Contains("Exod"))
					{
						ElementID.ItemCelestial[i] = true;
					}
				}
			}
		}
		h = new Item();
		for (int j = start; j <= end; j++)
		{
			h.SetDefaults(j);
			if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null && !h.accessory)
			{
				ElementID.ProjArcane[h.shoot] = ElementID.ItemArcane[j];
				ElementID.ProjFire[h.shoot] = ElementID.ItemFire[j];
				ElementID.ProjWater[h.shoot] = ElementID.ItemWater[j];
				ElementID.ProjIce[h.shoot] = ElementID.ItemIce[j];
				ElementID.ProjEarth[h.shoot] = ElementID.ItemEarth[j];
				ElementID.ProjWind[h.shoot] = ElementID.ItemWind[j];
				ElementID.ProjThunder[h.shoot] = ElementID.ItemThunder[j];
				ElementID.ProjHoly[h.shoot] = ElementID.ItemHoly[j];
				ElementID.ProjShadow[h.shoot] = ElementID.ItemShadow[j];
				ElementID.ProjNature[h.shoot] = ElementID.ItemNature[j];
				ElementID.ProjPoison[h.shoot] = ElementID.ItemPoison[j];
				ElementID.ProjBlood[h.shoot] = ElementID.ItemBlood[j];
				ElementID.ProjPsychic[h.shoot] = ElementID.ItemPsychic[j];
				ElementID.ProjCelestial[h.shoot] = ElementID.ItemCelestial[j];
				ElementID.ProjExplosive[h.shoot] = ElementID.ItemExplosive[j];
			}
		}
		for (int k = NPCID.Count; k < NPCLoader.NPCCount; k++)
		{
			ModNPC m2 = NPCLoader.GetNPC(k);
			if (m2 == null)
			{
				continue;
			}
			if (((ModType)m2).Mod.Name == "ThoriumMod")
			{
				string n3 = ((object)m2).GetType().Namespace + "." + ((ModType)m2).Name;
				if (n3.Contains("ThoriumMod.NPCs"))
				{
					if (n3.Contains("BossFallenBeholder"))
					{
						mor.Call(new object[3] { "addElementNPC", 3, k });
						mor.Call(new object[3] { "addElementNPC", 9, k });
						mor.Call(new object[3] { "addElementNPC", 13, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Dark", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Demon", k });
					}
					if (n3.Contains("BossBoreanStrider"))
					{
						mor.Call(new object[3] { "addElementNPC", 4, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Cold", k });
					}
					if (n3.Contains("BossLich"))
					{
						mor.Call(new object[3] { "addElementNPC", 2, k });
						mor.Call(new object[3] { "addElementNPC", 9, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Undead", k });
					}
					if (n3.Contains("BossForgottenOne"))
					{
						mor.Call(new object[3] { "addElementNPC", 3, k });
						mor.Call(new object[3] { "addElementNPC", 13, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Wet", k });
					}
					if (n3.Contains("BossStarScouter"))
					{
						mor.Call(new object[3] { "addNPCToElementTypeList", "Inorganic", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Robotic", k });
					}
					if (n3.Contains("BossBuriedChampion"))
					{
						mor.Call(new object[3] { "addElementNPC", 1, k });
						mor.Call(new object[3] { "addElementNPC", 6, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "SkeletonHumanoid", k });
					}
					if (n3.Contains("BossGraniteEnergyStorm"))
					{
						mor.Call(new object[3] { "addElementNPC", 5, k });
						mor.Call(new object[3] { "addElementNPC", 7, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Inorganic", k });
					}
					if (n3.EndsWith("Slime"))
					{
						mor.Call(new object[3] { "addElementNPC", 3, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Slime", k });
					}
					if (n3.Contains("Snow") || n3.Contains("Ice") || n3.Contains("Icy") || n3.Contains("Tundra") || n3.Contains("Frozen") || n3.Contains("Blizzard"))
					{
						mor.Call(new object[3] { "addElementNPC", 2, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Cold", k });
					}
					if (n3.Contains("Hell") || n3.Contains("Fire") || n3.Contains("Lava") || n3.Contains("Magma") || n3.Contains("Molten"))
					{
						mor.Call(new object[3] { "addElementNPC", 4, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Hot", k });
					}
					if (n3.Contains("Granite") || n3.Contains("Earth") || n3.Contains("Marble"))
					{
						mor.Call(new object[3] { "addElementNPC", 5, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Inorganic", k });
					}
					if (n3.Contains("BloodMoon"))
					{
						mor.Call(new object[3] { "addElementNPC", 12, k });
					}
					if (n3.Contains("Skeleton"))
					{
						mor.Call(new object[3] { "addNPCToElementTypeList", "Skeleton", k });
					}
					if (n3.Contains("Zombie") || ((ModType)m2).Name == "Patchwerk")
					{
						mor.Call(new object[3] { "addNPCToElementTypeList", "Undead", k });
					}
					if (((ModType)m2).Name == "SlagFury")
					{
						mor.Call(new object[3] { "addElementNPC", 2, k });
						mor.Call(new object[3] { "addElementNPC", 15, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Hot", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Spirit", k });
					}
					if (((ModType)m2).Name == "Aquaius")
					{
						mor.Call(new object[3] { "addElementNPC", 3, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Wet", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Spirit", k });
					}
					if (((ModType)m2).Name == "Omnicide")
					{
						mor.Call(new object[3] { "addElementNPC", 11, k });
						mor.Call(new object[3] { "addElementNPC", 12, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Dark", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Spirit", k });
					}
					if (((ModType)m2).Name == "DreamEater")
					{
						mor.Call(new object[3] { "addElementNPC", 9, k });
						mor.Call(new object[3] { "addElementNPC", 13, k });
						mor.Call(new object[3] { "addElementNPC", 15, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Dark", k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Spirit", k });
					}
					if (((ModType)m2).Name == "PyroCore")
					{
						mor.Call(new object[3] { "addElementNPC", 2, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Hot", k });
					}
					if (((ModType)m2).Name == "CryoCore")
					{
						mor.Call(new object[3] { "addElementNPC", 4, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Cold", k });
					}
					if (((ModType)m2).Name == "BioCore")
					{
						mor.Call(new object[3] { "addElementNPC", 6, k });
						mor.Call(new object[3] { "addNPCToElementTypeList", "Dark", k });
					}
				}
			}
			else
			{
				if (!(((ModType)m2).Mod.Name != "Redemption"))
				{
					continue;
				}
				string n4 = ((object)m2).GetType().Namespace.Replace(((ModType)m2).Mod.Name + ".", "") + "." + ((ModType)m2).Name;
				if (n4.EndsWith("Slime"))
				{
					mor.Call(new object[3] { "addElementNPC", 3, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Slime", k });
				}
				if (n4.Contains("Snow") || n4.Contains("Ice") || n4.Contains("Icy") || n4.Contains("Tundra") || n4.Contains("Frozen") || n4.Contains("Polar") || n4.Contains("Cold") || n4.Contains("Eskimo") || n4.Contains("Blizzard"))
				{
					mor.Call(new object[3] { "addElementNPC", 2, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Cold", k });
				}
				if (n4.Contains("Hell") || n4.Contains("Fire") || n4.Contains("Fiery") || n4.Contains("Lava") || n4.Contains("Magma") || n4.Contains("Molten") || n4.Contains("Infern") || n4.Contains("Igneous") || n4.Contains("Ignit"))
				{
					mor.Call(new object[3] { "addElementNPC", 4, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Hot", k });
				}
				if (n4.Contains("Granite") || n4.Contains("Earth") || n4.Contains("Marble"))
				{
					mor.Call(new object[3] { "addElementNPC", 5, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Inorganic", k });
				}
				if (n4.Contains("Mecha") || n4.Contains("Construct"))
				{
					if (n4.Contains("Mecha"))
					{
						mor.Call(new object[3] { "addElementNPC", 7, k });
					}
					mor.Call(new object[3] { "addNPCToElementTypeList", "Robotic", k });
				}
				if (n4.Contains("Skele") || n4.Contains("Skull"))
				{
					mor.Call(new object[3] { "addElementNPC", 9, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Skeleton", k });
				}
				if (n4.Contains("Zomb"))
				{
					mor.Call(new object[3] { "addElementNPC", 12, k });
					mor.Call(new object[3] { "addNPCToElementTypeList", "Undead", k });
				}
			}
		}
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				mor.Find<ModBuff>("HolyFireDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				mor.Find<ModBuff>("InfestedDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				mor.Find<ModBuff>("RadiationDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerDoTBuffID",
				mor.Find<ModBuff>("ShockDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("FatigueDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("FeverDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("NauseaDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("NecrosisDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("StunnedDebuff").Type
			});
			thorium.Call(new object[2]
			{
				"AddPlayerStatusBuffID",
				mor.Find<ModBuff>("Stunned2Debuff").Type
			});
		}
	}

	public override void PostAddRecipes()
	{
		bool autoElements = ModContent.GetInstance<BalanceConfig>().elements;
		int synthesizer = ModLoader.GetMod("Redemption").Find<ModItem>("Synthesizer").Type;
		Item result = default(Item);
		Item ingredient = default(Item);
		for (int i = 0; i < Recipe.numRecipes; i++)
		{
			if (Main.recipe[i].TryGetResult(synthesizer, ref result))
			{
				result.ChangeItemType(ModContent.ItemType<Synthesizer>());
			}
			else if (Main.recipe[i].TryGetIngredient(synthesizer, ref ingredient))
			{
				ingredient.ChangeItemType(ModContent.ItemType<Synthesizer>());
			}
			else
			{
				if (!autoElements)
				{
					continue;
				}
				Mod m = Main.recipe[i].Mod;
				if (m == null || !(m.Name != "Redemption"))
				{
					continue;
				}
				Item h = Main.recipe[i].createItem;
				if (h.damage <= 0 || ((h.useAmmo > 0 || h.ammo > 0) && h.shoot < ProjectileID.Count) || h.accessory)
				{
					continue;
				}
				if (Main.recipe[i].requiredItem.Count == 1)
				{
					switch (Main.recipe[i].requiredItem[0].type)
					{
					case 57:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjShadow[h.shoot] = true;
						}
						else
						{
							ElementID.ItemShadow[h.type] = true;
						}
						break;
					case 276:
					case 1006:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjNature[h.shoot] = true;
						}
						else
						{
							ElementID.ItemNature[h.type] = true;
						}
						break;
					case 1225:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjHoly[h.shoot] = true;
						}
						else
						{
							ElementID.ItemHoly[h.type] = true;
						}
						break;
					case 1257:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjBlood[h.shoot] = true;
						}
						else
						{
							ElementID.ItemBlood[h.type] = true;
						}
						break;
					case 3456:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjThunder[h.shoot] = true;
							ElementID.ProjCelestial[h.shoot] = true;
						}
						else
						{
							ElementID.ItemThunder[h.type] = true;
							ElementID.ItemCelestial[h.type] = true;
						}
						break;
					case 3457:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjArcane[h.shoot] = true;
							ElementID.ProjCelestial[h.shoot] = true;
						}
						else
						{
							ElementID.ItemArcane[h.type] = true;
							ElementID.ItemCelestial[h.type] = true;
						}
						break;
					case 3458:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjFire[h.shoot] = true;
							ElementID.ProjCelestial[h.shoot] = true;
						}
						else
						{
							ElementID.ItemFire[h.type] = true;
							ElementID.ItemCelestial[h.type] = true;
						}
						break;
					case 3459:
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjArcane[h.shoot] = true;
							ElementID.ProjCelestial[h.shoot] = true;
						}
						else
						{
							ElementID.ItemArcane[h.type] = true;
							ElementID.ItemCelestial[h.type] = true;
						}
						break;
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 117 || j.type == 175))
				{
					if (h.shoot > 0)
					{
						ElementID.ProjFire[h.shoot] = true;
					}
					else
					{
						ElementID.ItemFire[h.type] = true;
					}
					if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 117))
					{
						ModItem modItem = h.ModItem;
						if (modItem == null || !((ModType)modItem).Name.Contains("Phaseblade"))
						{
							if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
							{
								ElementID.ProjEarth[h.shoot] = true;
							}
							else
							{
								ElementID.ItemEarth[h.type] = true;
							}
						}
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 210 || j.type == 331))
				{
					if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 209))
					{
						if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
						{
							ElementID.ProjPoison[h.shoot] = true;
						}
						else
						{
							ElementID.ItemPoison[h.type] = true;
						}
					}
					if (h.shoot > 0)
					{
						ElementID.ProjNature[h.shoot] = true;
					}
					else
					{
						ElementID.ItemNature[h.type] = true;
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 86))
				{
					if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
					{
						ElementID.ProjShadow[h.shoot] = true;
					}
					else
					{
						ElementID.ItemShadow[h.type] = true;
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 1329))
				{
					if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
					{
						ElementID.ProjBlood[h.shoot] = true;
					}
					else
					{
						ElementID.ItemBlood[h.type] = true;
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type == 3261))
				{
					if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
					{
						ElementID.ProjArcane[h.shoot] = true;
					}
					else
					{
						ElementID.ItemArcane[h.type] = true;
					}
				}
				if (Main.recipe[i].requiredItem.Exists((Item j) => j.type >= 3456 && j.type <= 3459))
				{
					if (h.shoot > 0 && ProjectileLoader.GetProjectile(h.shoot) != null)
					{
						ElementID.ProjCelestial[h.shoot] = true;
					}
					else
					{
						ElementID.ItemCelestial[h.type] = true;
					}
				}
			}
		}
	}
}
