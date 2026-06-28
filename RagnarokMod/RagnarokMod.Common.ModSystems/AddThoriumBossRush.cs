using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.ModSystems;

public class AddThoriumBossRush : ModSystem
{
	public override void PostSetupContent()
	{
		Mod calamity = default(Mod);
		if (OtherModsCompat.tbr_loaded || ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok || !ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return;
		}
		try
		{
			List<(int, int, Action<int>, int, bool, float, int[], int[])> list = calamity.Call(new object[1] { "GetBossRushEntries" }) as List<(int, int, Action<int>, int, bool, float, int[], int[])>;
			List<(int, int, Action<int>, int, bool, float, int[], int[])> bossRushEntries = new List<(int, int, Action<int>, int, bool, float, int[], int[])>();
			foreach (var entry in list)
			{
				if (entry.Item1 == 50)
				{
					bossRushEntries.Add((ThoriumNPC("TheGrandThunderBird"), 1, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[1] { ThoriumNPC("TheGrandThunderBird") }, new int[2]
					{
						ThoriumNPC("StormHatchling"),
						ThoriumNPC("TheGrandThunderBird")
					}));
				}
				bossRushEntries.Add(entry);
				if (entry.Item1 == 266)
				{
					bossRushEntries.Add((ThoriumNPC("QueenJellyfish"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("ZealousJelly"),
						ThoriumNPC("DistractJelly"),
						ThoriumNPC("SpittingJelly"),
						ThoriumNPC("QueenJellyfish")
					}, new int[1] { ThoriumNPC("QueenJellyfish") }));
					bossRushEntries.Add((ThoriumNPC("Viscount"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, 0, true, 0f, new int[2]
					{
						ThoriumNPC("Viscount"),
						ThoriumNPC("BiteyBaby")
					}, new int[1] { ThoriumNPC("Viscount") }));
				}
				else if (entry.Item1 == 35)
				{
					bossRushEntries.Add((ThoriumNPC("BuriedChampion"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, false, 0f, new int[4]
					{
						ThoriumNPC("BuriedChampion"),
						ThoriumNPC("FallenChampion1"),
						ThoriumNPC("FallenChampion2"),
						ThoriumNPC("MagicalBurst")
					}, new int[1] { ThoriumNPC("BuriedChampion") }));
					bossRushEntries.Add((ThoriumNPC("GraniteEnergyStorm"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("GraniteEnergyStorm"),
						ThoriumNPC("CoalescedEnergy"),
						ThoriumNPC("EncroachingEnergy"),
						ThoriumNPC("EnergyConduit")
					}, new int[1] { ThoriumNPC("GraniteEnergyStorm") }));
					bossRushEntries.Add((ThoriumNPC("StarScouter"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("StarScouter"),
						ThoriumNPC("BioCore"),
						ThoriumNPC("PyroCore"),
						ThoriumNPC("CryoCore")
					}, new int[1] { ThoriumNPC("StarScouter") }));
				}
				else if (entry.Item1 == 113)
				{
					bossRushEntries.Add((ThoriumNPC("BoreanStrider"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, false, 0f, new int[4]
					{
						ThoriumNPC("BoreanMyte1"),
						ThoriumNPC("BoreanHopper"),
						ThoriumNPC("BoreanStrider"),
						ThoriumNPC("BoreanStriderPopped")
					}, new int[2]
					{
						ThoriumNPC("BoreanStrider"),
						ThoriumNPC("BoreanStriderPopped")
					}));
					bossRushEntries.Add((ThoriumNPC("FallenBeholder"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[4]
					{
						ThoriumNPC("EnemyBeholder"),
						ThoriumNPC("Beholder"),
						ThoriumNPC("FallenBeholder"),
						ThoriumNPC("FallenBeholder2")
					}, new int[2]
					{
						ThoriumNPC("FallenBeholder"),
						ThoriumNPC("FallenBeholder2")
					}));
				}
				else if (entry.Item1 == 127)
				{
					bossRushEntries.Add((ThoriumNPC("Lich"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
					}, -1, true, 0f, new int[3]
					{
						ThoriumNPC("ThousandSoulPhalactry"),
						ThoriumNPC("Lich"),
						ThoriumNPC("LichHeadless")
					}, new int[2]
					{
						ThoriumNPC("Lich"),
						ThoriumNPC("LichHeadless")
					}));
				}
				else if (entry.Item1 == 245)
				{
					bossRushEntries.Add((ThoriumNPC("ForgottenOne"), 0, delegate(int type)
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						NPC.SpawnOnPlayer((int)Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0), type);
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
				else if (entry.Item1 == calamity.Find<ModNPC>("Providence").Type)
				{
					bossRushEntries.Add((ThoriumNPC("DreamEater"), 0, delegate
					{
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0017: Unknown result type (might be due to invalid IL or missing references)
						byte b = Player.FindClosest(new Vector2((float)Main.maxTilesX, (float)Main.maxTilesY) * 8f, 0, 0);
						NPC.SpawnOnPlayer((int)b, ThoriumNPC("SlagFury"));
						NPC.SpawnOnPlayer((int)b, ThoriumNPC("Aquaius"));
						NPC.SpawnOnPlayer((int)b, ThoriumNPC("Omnicide"));
					}, -1, false, 0f, new int[4]
					{
						ThoriumNPC("AquaiusBubble"),
						ThoriumNPC("SlagFury"),
						ThoriumNPC("Aquaius"),
						ThoriumNPC("Omnicide")
					}, new int[3]
					{
						ThoriumNPC("SlagFury"),
						ThoriumNPC("Aquaius"),
						ThoriumNPC("Omnicide")
					}));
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
