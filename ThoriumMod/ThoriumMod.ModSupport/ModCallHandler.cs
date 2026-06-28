using System;
using System.Collections.Generic;
using System.Linq;
using log4net;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;
using ThoriumMod.Buffs;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Terrarium;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod.ModSupport;

public class ModCallHandler : ModSystem
{
	private class AddToCacheLog
	{
		public string Method { get; init; }

		public ModType ModType { get; init; }

		public AddToCacheLog(string method, ModType modType)
		{
			Method = method;
			ModType = modType;
		}
	}

	private static Dictionary<string, Dictionary<Mod, HashSet<AddToCacheLog>>> addToCacheLog;

	public override void OnModLoad()
	{
		addToCacheLog = new Dictionary<string, Dictionary<Mod, HashSet<AddToCacheLog>>>();
	}

	public override void OnModUnload()
	{
		addToCacheLog = null;
	}

	public override void PostSetupRecipes()
	{
		foreach (KeyValuePair<string, Dictionary<Mod, HashSet<AddToCacheLog>>> pair in addToCacheLog)
		{
			string method = pair.Key;
			Dictionary<Mod, HashSet<AddToCacheLog>> perMod = pair.Value;
			if (!method.StartsWith("Add"))
			{
				continue;
			}
			((ModType)this).Mod.Logger.Info((object)("CALL SUCCESS: Successfully added content from the following mods to the \"" + method + "\" cache:"));
			foreach (KeyValuePair<Mod, HashSet<AddToCacheLog>> logs in perMod)
			{
				string joined = "  " + logs.Key.DisplayNameClean + ": " + string.Join(",", logs.Value.Select((AddToCacheLog l) => "\"" + l.ModType.Name + "\"").ToArray());
				((ModType)this).Mod.Logger.Info((object)joined);
			}
		}
		addToCacheLog = null;
	}

	public static object HandleCall(params object[] args)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_16be: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16da: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		ThoriumMod mod = ThoriumMod.mod;
		ILog logger = ((Mod)mod).Logger;
		if (args.Length == 0 || !(args[0] is string method))
		{
			logger.Error((object)"CALL ERROR: NO METHOD NAME! First param MUST be a method name!");
			return null;
		}
		DamageClass damageClass;
		string commonPrefix;
		LocalizedText name2;
		LocalizedText description;
		switch (method)
		{
		case "GetBloodAltarPosition":
			return WorldGenerationSystem.AltarPosition;
		case "GetBloodChamberBounds":
			return WorldGenerationSystem.BloodChamberBounds;
		case "GetAquaticDepthsBounds":
			return WorldGenerationSystem.AquaticDepthsBounds;
		case "GetDownedBoss":
		{
			if (args.Length <= 1 || !(args[1] is string bossName))
			{
				logger.Error((object)("CALL ERROR on " + method + ": NOT A STRING! Second param MUST be a valid boss name!"));
				return false;
			}
			bool downed;
			switch (bossName)
			{
			case "TheGrandThunderBird":
				downed = ThoriumWorld.downedTheGrandThunderBird;
				break;
			case "QueenJellyfish":
				downed = ThoriumWorld.downedQueenJellyfish;
				break;
			case "Viscount":
				downed = ThoriumWorld.downedViscount;
				break;
			case "GraniteEnergyStorm":
				downed = ThoriumWorld.downedGraniteEnergyStorm;
				break;
			case "BuriedChampion":
				downed = ThoriumWorld.downedBuriedChampion;
				break;
			case "StarScouter":
				downed = ThoriumWorld.downedStarScouter;
				break;
			case "BoreanStrider":
				downed = ThoriumWorld.downedBoreanStrider;
				break;
			case "FallenBeholder":
				downed = ThoriumWorld.downedFallenBeholder;
				break;
			case "Lich":
				downed = ThoriumWorld.downedLich;
				break;
			case "ForgottenOne":
				downed = ThoriumWorld.downedForgottenOne;
				break;
			case "ThePrimordials":
				downed = ThoriumWorld.downedThePrimordials;
				break;
			case "PatchWerk":
				downed = ThoriumWorld.downedPatchWerk;
				break;
			case "CorpseBloom":
				downed = ThoriumWorld.downedBloom;
				break;
			case "Illusionist":
				downed = ThoriumWorld.downedIllusionist;
				break;
			default:
				logger.Error((object)("CALL ERROR on " + method + ": NOT A MATCHING STRING! Second param MUST be a valid boss name! Possible names found on the wiki."));
				return false;
			}
			return downed;
		}
		case "TerrariumArmorAddClassFocus":
			if (!TerrariumHelmet.Initialized)
			{
				logger.Error((object)("CALL ERROR on " + method + ": CALLED TOO EARLY! Call this in PostSetupContent"));
				return false;
			}
			if (args.Length > 1)
			{
				object obj9 = args[1];
				damageClass = (DamageClass)((obj9 is DamageClass) ? obj9 : null);
				if (damageClass != null && ((ModType)damageClass).Mod != null)
				{
					if (args.Length <= 2 || !(args[2] is Action<Player> effect))
					{
						logger.Error((object)("CALL ERROR on " + method + ": NOT AN Action<Player>! Third param MUST be an Action<Player>"));
						return false;
					}
					if (args.Length <= 3 || !(args[3] is Color color))
					{
						logger.Error((object)("CALL ERROR on " + method + ": NOT A Color! Third param MUST be a Color"));
						return false;
					}
					commonPrefix = "ThoriumMod_" + method;
					name2 = null;
					description = null;
					if (args.Length > 4)
					{
						object obj10 = args[4];
						LocalizedText argName = (LocalizedText)((obj10 is LocalizedText) ? obj10 : null);
						if (argName != null)
						{
							name2 = argName;
							goto IL_0451;
						}
					}
					name2 = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)damageClass, commonPrefix + ".Name", (Func<string>)null);
					goto IL_0451;
				}
			}
			logger.Error((object)("CALL ERROR on " + method + ": NOT A MODDED DamageClass! Second param MUST be a modded DamageClass"));
			return false;
		default:
			{
				if (method.StartsWith("BirdFeeder"))
				{
					if (args.Length <= 1 || args[1] == null || !Enum.TryParse<BirdFeederBiome>(args[1].ToString(), out var biome))
					{
						string biomes = string.Join(",", Enum.GetValues<BirdFeederBiome>());
						logger.Error((object)("CALL ERROR on " + method + ": NOT A BIOME! Second param MUST be a valid biome! Possible biomes: " + biomes));
						return false;
					}
					if (!(method == "BirdFeederAddFruitsToBiome"))
					{
						if (!(method == "BirdFeederAddPotionsToBiome"))
						{
							logger.Error((object)("CALL ERROR: A method with the name \"" + method + "\" could not be found"));
							return false;
						}
						if (args.Length <= 2 || args[2] == null || (!(args[2] is Condition) && !(args[2] is int[])))
						{
							logger.Error((object)("CALL ERROR on " + method + ": NOT A Condition OR int[]! Third param MUST be a Condition or array of item types!"));
							return false;
						}
						List<string> itemNames = new List<string>();
						object obj = args[2];
						Condition condition = (Condition)((obj is Condition) ? obj : null);
						if (condition != null)
						{
							if (args.Length <= 3 || !(args[3] is int[] items))
							{
								logger.Error((object)("CALL ERROR on " + method + ": NOT AN int[]! Fourth param MUST be an array of item types!"));
								return false;
							}
							if (!VerifyBirdFeederIDs(method, (Mod)(object)mod, itemNames, items))
							{
								return false;
							}
							BirdFeederTileEntity.AddPotionsToBiome(biome, condition, items);
						}
						else if (args[2] is int[] items2)
						{
							if (!VerifyBirdFeederIDs(method, (Mod)(object)mod, itemNames, items2))
							{
								return false;
							}
							BirdFeederTileEntity.AddPotionsToBiome(biome, items2);
						}
						if (itemNames.Count > 0)
						{
							string names = string.Join(",", itemNames);
							logger.Info((object)("CALL SUCCESS: Successfully added the following potions to the Bird Feeder: " + names));
						}
					}
					else
					{
						if (args.Length <= 2 || args[2] == null || (!(args[2] is Condition) && !(args[2] is int[])))
						{
							logger.Error((object)("CALL ERROR on " + method + ": NOT A Condition OR int[]! Third param MUST be a Condition or array of item types!"));
							return false;
						}
						List<string> itemNames2 = new List<string>();
						object obj2 = args[2];
						Condition condition2 = (Condition)((obj2 is Condition) ? obj2 : null);
						if (condition2 != null)
						{
							if (args.Length <= 3 || !(args[3] is int[] items3))
							{
								logger.Error((object)("CALL ERROR on " + method + ": NOT AN int[]! Fourth param MUST be an array of item types!"));
								return false;
							}
							if (!VerifyBirdFeederIDs(method, (Mod)(object)mod, itemNames2, items3))
							{
								return false;
							}
							BirdFeederTileEntity.AddFruitsToBiome(biome, condition2, items3);
						}
						else if (args[2] is int[] items4)
						{
							if (!VerifyBirdFeederIDs(method, (Mod)(object)mod, itemNames2, items4))
							{
								return false;
							}
							BirdFeederTileEntity.AddFruitsToBiome(biome, items4);
						}
						if (itemNames2.Count > 0)
						{
							string names2 = string.Join(",", itemNames2);
							logger.Info((object)("CALL SUCCESS: Successfully added the following fruits to the Bird Feeder: " + names2));
						}
					}
					return true;
				}
				if (method.StartsWith("Add"))
				{
					if (args.Length <= 1 || args[1] == null || !int.TryParse(args[1].ToString(), out var newID))
					{
						logger.Error((object)("CALL ERROR on " + method + ": NOT AN INTEGER! Second param MUST be a valid content ID!"));
						return false;
					}
					if (newID < 1)
					{
						logger.Error((object)"CALL ERROR: Cannot add IDs below 1 to the cache.");
						return false;
					}
					HashSet<int> cache;
					string name;
					switch (method)
					{
					case "AddMartianItemID":
						cache = ThoriumCacheHandler.MartianItemIDCache;
						name = ((newID < ItemID.Count) ? Lang.GetItemNameValue(newID) : ((ModType)ItemLoader.GetItem(newID)).Name);
						break;
					case "AddFlailProjectileID":
						cache = ThoriumCacheHandler.FlailProjectileIDCache;
						name = ((newID < ProjectileID.Count) ? Lang.GetProjectileName(newID).Value : ((ModType)ProjectileLoader.GetProjectile(newID)).Name);
						break;
					case "AddPlayerDoTBuffID":
						cache = ThoriumCacheHandler.PlayerDoTBuff;
						name = ((newID < BuffID.Count) ? Lang.GetBuffName(newID) : ((ModType)BuffLoader.GetBuff(newID)).Name);
						break;
					case "AddPlayerStatusBuffID":
						cache = ThoriumCacheHandler.PlayerStatusBuff;
						name = ((newID < BuffID.Count) ? Lang.GetBuffName(newID) : ((ModType)BuffLoader.GetBuff(newID)).Name);
						break;
					case "AddGemStoneTileID":
						cache = ThoriumCacheHandler.GemStoneTiles;
						name = ((newID < TileID.Count) ? TileID.Search.GetName(newID) : ((ModType)TileLoader.GetTile(newID)).Name);
						break;
					case "AddBatRepellentNPCID":
						cache = ThoriumCacheHandler.BatRepellentNPCs;
						name = ((newID < TileID.Count) ? Lang.GetNPCNameValue(newID) : ((ModType)NPCLoader.GetNPC(newID)).Name);
						break;
					case "AddInsectRepellentNPCID":
						cache = ThoriumCacheHandler.InsectRepellentNPCs;
						name = ((newID < TileID.Count) ? Lang.GetNPCNameValue(newID) : ((ModType)NPCLoader.GetNPC(newID)).Name);
						break;
					case "AddFishRepellentNPCID":
						cache = ThoriumCacheHandler.FishRepellentNPCs;
						name = ((newID < TileID.Count) ? Lang.GetNPCNameValue(newID) : ((ModType)NPCLoader.GetNPC(newID)).Name);
						break;
					case "AddSkeletonRepellentNPCID":
						cache = ThoriumCacheHandler.SkeletonRepellentNPCs;
						name = ((newID < TileID.Count) ? Lang.GetNPCNameValue(newID) : ((ModType)NPCLoader.GetNPC(newID)).Name);
						break;
					case "AddZombieRepellentNPCID":
						cache = ThoriumCacheHandler.ZombieRepellentNPCs;
						name = ((newID < TileID.Count) ? Lang.GetNPCNameValue(newID) : ((ModType)NPCLoader.GetNPC(newID)).Name);
						break;
					default:
						logger.Error((object)("CALL ERROR: A method with the name \"" + method + "\" could not be found"));
						return false;
					}
					if (cache.Contains(newID))
					{
						logger.Error((object)$"CALL ERROR: The ID {newID}: \"{name}\" already exists in the \"{method}\" cache.");
						return false;
					}
					switch (method)
					{
					case "AddMartianItemID":
						if (!VerifyCacheNewID((ModType)(object)ItemLoader.GetItem(newID), (Mod)(object)mod, method))
						{
							return false;
						}
						break;
					case "AddFlailProjectileID":
						if (!VerifyCacheNewID((ModType)(object)ProjectileLoader.GetProjectile(newID), (Mod)(object)mod, method))
						{
							return false;
						}
						break;
					case "AddPlayerStatusBuffID":
					case "AddPlayerDoTBuffID":
						if (!VerifyCacheNewID((ModType)(object)BuffLoader.GetBuff(newID), (Mod)(object)mod, method))
						{
							return false;
						}
						break;
					case "AddGemStoneTileID":
						if (!VerifyCacheNewID((ModType)(object)TileLoader.GetTile(newID), (Mod)(object)mod, method))
						{
							return false;
						}
						break;
					case "AddBatRepellentNPCID":
					case "AddFishRepellentNPCID":
					case "AddInsectRepellentNPCID":
					case "AddZombieRepellentNPCID":
					case "AddSkeletonRepellentNPCID":
						if (!VerifyCacheNewID((ModType)(object)NPCLoader.GetNPC(newID), (Mod)(object)mod, method))
						{
							return false;
						}
						break;
					}
					cache.Add(newID);
					return true;
				}
				if (method.StartsWith("Is"))
				{
					switch (method)
					{
					case "IsSymphonicItem":
					case "IsBardItem":
						if (args.Length > 1)
						{
							object obj5 = args[1];
							Item item2 = (Item)((obj5 is Item) ? obj5 : null);
							if (item2 != null)
							{
								return item2.ModItem is BardItem;
							}
						}
						logger.Error((object)("CALL ERROR on " + method + ": NOT AN ITEM! Second param MUST be an Item object!"));
						return null;
					case "IsSymphonicWeapon":
					case "IsBardWeapon":
						if (args.Length > 1)
						{
							object obj3 = args[1];
							Item item = (Item)((obj3 is Item) ? obj3 : null);
							if (item != null)
							{
								return ((bool, byte))((item.ModItem is BardItem bardItem && ((ModItem)bardItem).Item.damage > 0) ? (true, (int)(byte)bardItem.InstrumentType) : (false, 0));
							}
						}
						logger.Error((object)("CALL ERROR on " + method + ": NOT AN ITEM! Second param MUST be an Item object!"));
						return null;
					case "IsBardProjectile":
					case "IsSymphonicProjectile":
						if (args.Length > 1)
						{
							object obj4 = args[1];
							Projectile projectile = (Projectile)((obj4 is Projectile) ? obj4 : null);
							if (projectile != null)
							{
								return ((bool, byte))((projectile.ModProjectile is BardProjectile bardProjectile) ? (true, (int)(byte)bardProjectile.InstrumentType) : (false, 0));
							}
						}
						logger.Error((object)("CALL ERROR on " + method + ": NOT A PROJECTILE! Second param MUST be a Projectile object!"));
						return null;
					case "IsMartianItemID":
					case "IsPlayerDoTBuffID":
					case "IsGemStoneTileID":
					case "IsBatRepellentNPCID":
					case "IsFlailProjectileID":
					case "IsFishRepellentNPCID":
					case "IsPlayerStatusBuffID":
					case "IsInsectRepellentNPCID":
					case "IsZombieRepellentNPCID":
					case "IsSkeletonRepellentNPCID":
					{
						if (args.Length <= 1 || args[1] == null || !int.TryParse(args[1].ToString(), out var id))
						{
							logger.Error((object)("CALL ERROR on " + method + ": NOT AN INTEGER! Second param MUST be a valid content ID!"));
							return false;
						}
						HashSet<int> cache2;
						switch (method)
						{
						case "IsMartianItemID":
							cache2 = ThoriumCacheHandler.MartianItemIDCache;
							break;
						case "IsFlailProjectileID":
							cache2 = ThoriumCacheHandler.FlailProjectileIDCache;
							break;
						case "IsPlayerDoTBuffID":
							cache2 = ThoriumCacheHandler.PlayerDoTBuff;
							break;
						case "IsPlayerStatusBuffID":
							cache2 = ThoriumCacheHandler.PlayerStatusBuff;
							break;
						case "IsGemStoneTileID":
							cache2 = ThoriumCacheHandler.GemStoneTiles;
							break;
						case "IsBatRepellentNPCID":
							cache2 = ThoriumCacheHandler.BatRepellentNPCs;
							break;
						case "IsInsectRepellentNPCID":
							cache2 = ThoriumCacheHandler.InsectRepellentNPCs;
							break;
						case "IsFishRepellentNPCID":
							cache2 = ThoriumCacheHandler.FishRepellentNPCs;
							break;
						case "IsSkeletonRepellentNPCID":
							cache2 = ThoriumCacheHandler.SkeletonRepellentNPCs;
							break;
						case "IsZombieRepellentNPCID":
							cache2 = ThoriumCacheHandler.ZombieRepellentNPCs;
							break;
						default:
							return false;
						}
						return cache2.Contains(id);
					}
					}
				}
				else if (method.StartsWith("Set") || method.StartsWith("Get") || method.StartsWith("Bonus"))
				{
					if (args.Length > 1)
					{
						object obj6 = args[1];
						Player player = (Player)((obj6 is Player) ? obj6 : null);
						if (player != null)
						{
							ThoriumPlayer modPlayer = player.GetThoriumPlayer();
							try
							{
								switch (method)
								{
								case "BonusBardEmpowermentRange":
									modPlayer.bardRangeBoost += (int)args[2];
									break;
								case "BonusBardEmpowermentDuration":
									modPlayer.bardBuffDuration += (short)args[2];
									break;
								case "BonusBardInspirationMax":
									modPlayer.bardResourceMax2 += (int)args[2];
									break;
								case "GetBardInspiration":
									return modPlayer.bardResource;
								case "GetBardInspirationMax":
									return modPlayer.bardResourceMax2;
								case "BonusHealerHealBonus":
									modPlayer.healBonus += (int)args[2];
									break;
								case "GetHealerHealBonus":
								case "GetHealBonus":
									return modPlayer.healBonus;
								case "GetDarkAura":
									return modPlayer.darkAura;
								case "SetDarkAura":
									modPlayer.darkAura = (bool)args[2];
									break;
								case "BonusLifeRecovery":
									modPlayer.lifeRecovery += (int)args[2];
									break;
								case "BonusLifeRecoveryIntervalReduction":
									modPlayer.lifeRecoveryIntervalReduction += (int)args[2];
									break;
								case "GetLifeRecovery":
									return modPlayer.lifeRecovery;
								case "GetLifeRecoveryInterval":
									return modPlayer.LifeRecoveryInterval;
								case "BonusDartDamage":
									modPlayer.dartDamage += (float)args[2];
									break;
								case "BonusMartianDamage":
									modPlayer.martianDamage += (float)args[2];
									break;
								default:
									logger.Error((object)("CALL ERROR on " + method + ": NOT A VALID PLAYER CALL NAME! Second param MUST be a player call name!"));
									return null;
								}
								return true;
							}
							catch
							{
								logger.Error((object)("CALL ERROR on " + method + ": Exception above. Likely a missing or wrong parameter type."));
							}
							return null;
						}
					}
					logger.Error((object)("CALL ERROR on " + method + ": NOT A PLAYER! Second param MUST be a Player object!"));
					return null;
				}
				return null;
			}
			IL_0451:
			if (args.Length > 5)
			{
				object obj8 = args[5];
				LocalizedText argDescription = (LocalizedText)((obj8 is LocalizedText) ? obj8 : null);
				if (argDescription != null)
				{
					description = argDescription;
					goto IL_0481;
				}
			}
			description = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)damageClass, commonPrefix + ".Description", (Func<string>)null);
			goto IL_0481;
			IL_0481:
			if (!TerrariumHelmet.TryAddFocus(new TerrariumSetClassFocus(damageClass, name2, description, effect, color)))
			{
				logger.Error((object)("CALL ERROR: FOCUS FOR DamageClass " + ((ModType)damageClass).FullName + " ALREADY ADDED!"));
				return false;
			}
			logger.Error((object)("CALL SUCCESS: Terrarium Armor focus for DamageClass " + ((ModType)damageClass).FullName + " successfully added!"));
			return true;
		}
	}

	private static bool VerifyBirdFeederIDs(string method, Mod ourMod, List<string> itemNames, int[] items)
	{
		ILog logger = ourMod.Logger;
		for (int i = 0; i < items.Length; i++)
		{
			ModItem modItem = ItemLoader.GetItem(items[i]);
			if (modItem != null && (object)((ModType)modItem).Mod != ThoriumMod.mod)
			{
				itemNames.Add(((ModType)modItem).FullName);
				continue;
			}
			logger.Error((object)("CALL ERROR on " + method + ": Vanilla and Thorium items cannot be added to Bird Feeder."));
			return false;
		}
		return true;
	}

	private static bool VerifyCacheNewID(ModType modType, Mod ourMod, string method)
	{
		ILog logger = ourMod.Logger;
		if (modType != null)
		{
			Mod otherMod = modType.Mod;
			if (otherMod != null && otherMod != ourMod)
			{
				if (!addToCacheLog.ContainsKey(method))
				{
					addToCacheLog[method] = new Dictionary<Mod, HashSet<AddToCacheLog>>();
				}
				if (!addToCacheLog[method].ContainsKey(otherMod))
				{
					addToCacheLog[method][otherMod] = new HashSet<AddToCacheLog>();
				}
				addToCacheLog[method][otherMod].Add(new AddToCacheLog(method, modType));
				return true;
			}
		}
		logger.Error((object)("CALL ERROR on " + method + ": Vanilla and Thorium IDs cannot be added to caches."));
		return false;
	}

	internal static void TestModCalls_PostSetupContent()
	{
		Mod thoriumMod = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thoriumMod))
		{
			MiscHelper.Log("Testing invalid first parameters...");
			if ((thoriumMod.Call(Array.Empty<object>()) == null) | (thoriumMod.Call(new object[1] { "Invalid method 12354asdfg" }) == null))
			{
				MiscHelper.Log("...success!");
			}
			else
			{
				MiscHelper.Log("Invalid first parameter has not returned null!");
				MiscHelper.Log("...failure!");
			}
			MiscHelper.Log("##Testing caches START##");
			TestCaches(thoriumMod);
			MiscHelper.Log("##Testing caches DONE##");
			MiscHelper.Log("##Testing BirdFeeder START##");
			TestBirdFeeder(thoriumMod);
			MiscHelper.Log("##Testing BirdFeeder DONE##");
			MiscHelper.Log("##Testing TerrariumArmor START##");
			TestTerrariumArmor(thoriumMod);
			MiscHelper.Log("##Testing TerrariumArmor DONE##");
			MiscHelper.Log("##Testing classes START##");
			TestClasses(thoriumMod);
			MiscHelper.Log("##Testing classes DONE##");
		}
	}

	private static bool ResultNull(object result, bool successIfNull = false)
	{
		if (result == null)
		{
			MiscHelper.Log("Result was null!");
			MiscHelper.Log(successIfNull ? "...success!" : "...failure!");
			return true;
		}
		return false;
	}

	private static void TestBirdFeeder(Mod thoriumMod)
	{
		string call = "BirdFeederAddFruitsToBiome";
		object noArray = 42;
		string biome = "Forest";
		Condition condition = Condition.TimeDay;
		int[] badItem = new int[1] { 990 };
		int[] goodItem = new int[1] { ModContent.ItemType<UnloadedItem>() };
		MiscHelper.Log("Testing '" + call + "'...");
		bool? result = thoriumMod.Call(new object[1] { call }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[2] { call, "Moon" }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[2] { call, biome }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[3] { call, biome, condition }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[4] { call, biome, condition, noArray }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[4] { call, biome, condition, badItem }) as bool?;
		if (!ResultNull(!result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[4] { call, biome, condition, goodItem }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[3] { call, biome, noArray }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[3] { call, biome, badItem }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[3] { call, biome, goodItem }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
		call = "BirdFeederAddPotionsToBiome";
		MiscHelper.Log("Testing '" + call + "'...");
		result = thoriumMod.Call(new object[3] { call, biome, goodItem }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
	}

	private static void TestTerrariumArmor(Mod thoriumMod)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		string call = "TerrariumArmorAddClassFocus";
		DamageClass damageClass = DamageClass.Default;
		DamageClass damageClassThoriumInvalid = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		DamageClass damageClassThorium = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		DamageClass damageClassThoriumWithCustomLang = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		DamageClass damageClassThoriumWithCustomLangBoth = (DamageClass)(object)ThoriumDamageBase<HealerToolDamageHybrid>.Instance;
		Action<Player> effect = delegate
		{
		};
		Color color = Color.White;
		LocalizedText name = ((ModItem)ModContent.GetInstance<TerrariumHelmet>()).DisplayName;
		LocalizedText description = ((ModItem)ModContent.GetInstance<TerrariumHelmet>()).Tooltip;
		MiscHelper.Log("Testing '" + call + "'...");
		bool? result = thoriumMod.Call(new object[1] { call }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[2] { call, damageClass }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[2] { call, damageClassThoriumInvalid }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[3] { call, damageClassThorium, 1234 }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[4] { call, damageClassThorium, effect, color }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[5] { call, damageClassThoriumWithCustomLang, effect, color, name }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[6] { call, damageClassThoriumWithCustomLangBoth, effect, color, name, description }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log(result.Value ? "...success!" : "...failure!");
		}
		result = thoriumMod.Call(new object[6] { call, damageClassThoriumWithCustomLangBoth, effect, color, name, description }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
	}

	private static void TestCaches(Mod thoriumMod)
	{
		int invalidCacheIndex = 2;
		string[] caches = new string[3] { "AddPlayerDoTBuffID", "AddPlayerStatusBuffID", "" };
		caches[invalidCacheIndex] = "AddInvalidCache";
		MiscHelper.Log("Testing 'add' cache with no object...");
		bool? result = thoriumMod.Call(new object[1] { caches[0] }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		int vanillaIndex = 0;
		int thoriumIndex = 1;
		int[] objects = new int[2];
		objects[vanillaIndex] = 20;
		objects[thoriumIndex] = ModContent.BuffType<Destabilized>();
		for (int i = 0; i < caches.Length; i++)
		{
			string cache = caches[i];
			bool invalidCache = i == invalidCacheIndex;
			for (int j = 0; j < objects.Length; j++)
			{
				int obj = objects[j];
				string type = ((j == vanillaIndex) ? "vanilla object" : "thorium object");
				MiscHelper.Log($"Testing cache '{cache}' with a {type}...");
				result = thoriumMod.Call(new object[2] { cache, obj }) as bool?;
				if (!ResultNull(result))
				{
					bool value = result.Value;
					MiscHelper.Log((invalidCache || !value) ? "...success!" : "...failure!");
				}
			}
		}
		MiscHelper.Log("No duplicate addition testing yet");
		caches = new string[3] { "IsPlayerDoTBuffID", "IsPlayerStatusBuffID", "" };
		caches[invalidCacheIndex] = "IsInvalidCache";
		MiscHelper.Log("Testing 'is' cache with no object...");
		result = thoriumMod.Call(new object[1] { caches[0] }) as bool?;
		if (!ResultNull(result))
		{
			MiscHelper.Log((!result.Value) ? "...success!" : "...failure!");
		}
		for (int k = 0; k < caches.Length; k++)
		{
			string cache2 = caches[k];
			bool validCache = cache2 == "IsPlayerDoTBuffID";
			bool invalidCache2 = k == invalidCacheIndex;
			for (int l = 0; l < objects.Length; l++)
			{
				int obj2 = objects[l];
				string type2 = ((l == vanillaIndex) ? "vanilla object" : "thorium object");
				MiscHelper.Log($"Testing cache '{cache2}' with a {type2}...");
				result = thoriumMod.Call(new object[2] { cache2, obj2 }) as bool?;
				if (!ResultNull(result, invalidCache2))
				{
					bool value2 = result.Value;
					MiscHelper.Log((!validCache || value2) ? "...success!" : "...failure!");
				}
			}
		}
	}

	private static void TestClasses(Mod thoriumMod)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		int bardWeaponIndex = 0;
		int bardProjectileIndex = 1;
		string[] calls = new string[2];
		calls[bardWeaponIndex] = "IsSymphonicWeapon";
		calls[bardProjectileIndex] = "IsSymphonicProjectile";
		Item nonBardItem = new Item();
		nonBardItem.SetDefaults(75);
		Item bardItem = new Item();
		bardItem.SetDefaults(ModContent.ItemType<Harmonica>());
		Projectile nonBardProjectile = new Projectile();
		nonBardProjectile.SetDefaults(12);
		Projectile bardProjectile = new Projectile();
		bardProjectile.SetDefaults(ModContent.ProjectileType<HarmonicaPro>());
		for (int i = 0; i < calls.Length; i++)
		{
			string call = calls[i];
			MiscHelper.Log("Testing '" + call + "' without argument...");
			object result = thoriumMod.Call(new object[1] { call });
			if (!ResultNull(result, successIfNull: true))
			{
				MiscHelper.Log("Result was something else!");
				MiscHelper.Log("...failure!");
			}
			MiscHelper.Log("Testing '" + call + "' with non-bard entity...");
			Entity entity = (Entity)((i != bardWeaponIndex) ? ((object)nonBardProjectile) : ((object)nonBardItem));
			result = thoriumMod.Call(new object[2] { call, entity });
			if (!ResultNull(result))
			{
				if (result is (bool, byte) tuple)
				{
					MiscHelper.Log((!tuple.Item1) ? "...success!" : "...failure!");
				}
				else
				{
					MiscHelper.Log("Result was an invalid type!");
					MiscHelper.Log("...failure!");
				}
			}
			MiscHelper.Log("Testing '" + call + "' with bard entity...");
			entity = (Entity)((i != bardWeaponIndex) ? ((object)bardProjectile) : ((object)bardItem));
			result = thoriumMod.Call(new object[2] { call, entity });
			if (!ResultNull(result))
			{
				if (result is (bool, byte) tuple2)
				{
					MiscHelper.Log(tuple2.Item1 ? "...success!" : "...failure!");
					continue;
				}
				MiscHelper.Log("Result was an invalid type!");
				MiscHelper.Log("...failure!");
			}
		}
	}

	internal static void TestModCalls_Player(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		Mod thoriumMod = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thoriumMod))
		{
			MiscHelper.Log("##Testing player calls START##", chat: true);
			string call = "BonusHealerHealBonus";
			MiscHelper.Log("Testing '" + call + "' without enough arguments...", chat: true);
			if ((thoriumMod.Call(new object[1] { call }) == null) | (thoriumMod.Call(new object[2] { call, player }) == null))
			{
				MiscHelper.Log("Result was null!", chat: true);
				MiscHelper.Log("...success!", chat: true);
			}
			else
			{
				MiscHelper.Log("...failure!", chat: true);
			}
			call = "BonusHealerHealBonus";
			MiscHelper.Log("Testing '" + call + "' changes...", chat: true);
			int prev = thoriumPlayer.healBonus;
			int add = 2;
			if (thoriumMod.Call(new object[3] { call, player, add }) != null)
			{
				MiscHelper.Log("...'" + call + "' applied...", chat: true);
			}
			else
			{
				MiscHelper.Log("...'" + call + "' not applied...", chat: true);
			}
			int after = thoriumPlayer.healBonus;
			MiscHelper.Log((prev + add == after) ? "...success!" : "...failure!", chat: true);
			MiscHelper.Log("##Testing player calls DONE##", chat: true);
			MiscHelper.Log("##Testing player TML START##", chat: true);
			TestModCalls_Player_TML(thoriumMod, player);
			MiscHelper.Log("##Testing player TML DONE##", chat: true);
		}
	}

	internal static void TestModCalls_Player_TML(Mod thoriumMod, Player player)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		DamageClass damageClass = default(DamageClass);
		foreach (KeyValuePair<DamageClass, string> pair in new Dictionary<DamageClass, string>
		{
			{
				(DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance,
				"BardDamage"
			},
			{
				(DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance,
				"HealerDamage"
			}
		})
		{
			MiscHelper.Log("Testing '" + pair.Value + "' class reference...", chat: true);
			ref StatModifier statModifierBefore = ref player.GetDamage(pair.Key);
			if (thoriumMod.TryFind<DamageClass>(pair.Value, ref damageClass))
			{
				ref StatModifier statModifier = ref player.GetDamage(damageClass);
				player.GetAttackSpeed(damageClass);
				player.GetCritChance(damageClass);
				statModifier += 0.5f;
				MiscHelper.Log((statModifierBefore == statModifier) ? "...success!" : "...failure!", chat: true);
			}
			else
			{
				MiscHelper.Log("'" + pair.Value + "' class reference not found...", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
		}
		string biomeName = "DepthsBiome";
		ModBiome depthsBiome = default(ModBiome);
		if (thoriumMod.TryFind<ModBiome>(biomeName, ref depthsBiome))
		{
			player.InModBiome(depthsBiome);
			MiscHelper.Log("'" + biomeName + "' biome found...", chat: true);
			MiscHelper.Log("...success!", chat: true);
		}
		else
		{
			MiscHelper.Log("'" + biomeName + "' biome not found...", chat: true);
			MiscHelper.Log("...failure!", chat: true);
		}
	}

	internal unsafe static void TestModCalls_World()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		MiscHelper.Log("##Testing world START##", chat: true);
		Mod thoriumMod = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thoriumMod))
		{
			string call = "GetBloodAltarPosition";
			MiscHelper.Log("Testing '" + call + "' return...", chat: true);
			if (!(thoriumMod.Call(new object[1] { call }) is Vector2 vector))
			{
				MiscHelper.Log("'" + call + "' returned null!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			else if (WorldGenerationSystem.AltarPosition == vector)
			{
				Vector2 val = vector;
				MiscHelper.Log("Altar position: " + ((object)(*(Vector2*)(&val))/*cast due to .constrained prefix*/).ToString(), chat: true);
				MiscHelper.Log("...success!", chat: true);
			}
			else
			{
				MiscHelper.Log("'" + call + "' returned wrong!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			call = "GetBloodChamberBounds";
			MiscHelper.Log("Testing '" + call + "' return...", chat: true);
			if (!(thoriumMod.Call(new object[1] { call }) is Rectangle rectangle))
			{
				MiscHelper.Log("'" + call + "' returned null!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			else if (WorldGenerationSystem.BloodChamberBounds == rectangle)
			{
				Rectangle val2 = rectangle;
				MiscHelper.Log("Chamber bounds: " + ((object)(*(Rectangle*)(&val2))/*cast due to .constrained prefix*/).ToString(), chat: true);
				MiscHelper.Log("...success!", chat: true);
			}
			else
			{
				MiscHelper.Log("'" + call + "' returned wrong!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			call = "GetAquaticDepthsBounds";
			MiscHelper.Log("Testing '" + call + "' return...", chat: true);
			if (!(thoriumMod.Call(new object[1] { call }) is Rectangle rectangle2))
			{
				MiscHelper.Log("'" + call + "' returned null!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			else if (WorldGenerationSystem.AquaticDepthsBounds == rectangle2)
			{
				Rectangle val2 = rectangle2;
				MiscHelper.Log("Aquatic Depths bounds: " + ((object)(*(Rectangle*)(&val2))/*cast due to .constrained prefix*/).ToString(), chat: true);
				MiscHelper.Log("...success!", chat: true);
			}
			else
			{
				MiscHelper.Log("'" + call + "' returned wrong!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			call = "GetDownedBoss";
			string bossName = "BallsOfCthulhu";
			MiscHelper.Log("Testing '" + call + "' wrong boss name return...", chat: true);
			object result = thoriumMod.Call(new object[2] { call, bossName });
			if (result is bool)
			{
				if (!(bool)result)
				{
					MiscHelper.Log("Boss " + bossName + " doesn't exist", chat: true);
					MiscHelper.Log("...success!", chat: true);
				}
				else
				{
					MiscHelper.Log("'" + call + "' returned wrong!", chat: true);
					MiscHelper.Log("...failure!", chat: true);
				}
			}
			else
			{
				MiscHelper.Log("'" + call + "' returned null!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			bossName = "Lich";
			MiscHelper.Log("Testing '" + call + "' correct boss name return...", chat: true);
			if (!(thoriumMod.Call(new object[2] { call, bossName }) is bool downedExisting))
			{
				MiscHelper.Log("'" + call + "' returned null!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
			else if (downedExisting == ThoriumWorld.downedLich)
			{
				MiscHelper.Log("Boss " + bossName + " matches downed bool", chat: true);
				MiscHelper.Log("...success!", chat: true);
			}
			else
			{
				MiscHelper.Log("'" + call + "' returned wrong!", chat: true);
				MiscHelper.Log("...failure!", chat: true);
			}
		}
		MiscHelper.Log("##Testing world DONE##", chat: true);
	}
}
