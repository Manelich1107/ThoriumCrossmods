using FargowiltasSouls;
using FargowiltasSouls.Core.ItemDropRules;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class EternityModeBossDropConversion : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (!ModContent.GetInstance<CompatConfig>().masterDrops)
			{
				return ModContent.GetInstance<CompatConfig>().extraItems;
			}
			return true;
		}
		return false;
	}

	public override bool AppliesToEntity(NPC npc, bool lateInstatiation)
	{
		if (npc.boss)
		{
			ModNPC modNPC = npc.ModNPC;
			return ((modNPC != null) ? ((ModType)modNPC).Mod.Name : null) == "ThoriumMod";
		}
		return false;
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
	{
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected O, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		bool mmdrops = ModContent.GetInstance<CompatConfig>().masterDrops;
		bool exitems = ModContent.GetInstance<CompatConfig>().extraItems;
		int type = -1;
		int type2 = -1;
		ModNPC modNPC = npc.ModNPC;
		if (((modNPC != null) ? ((ModType)modNPC).Name : null) == "TheGrandThunderBird")
		{
			if (mmdrops)
			{
				type = ModContent.ItemType<ZephyrsRuin>();
			}
			if (exitems)
			{
				type2 = ModContent.ItemType<ZephyrWings>();
			}
		}
		else
		{
			ModNPC modNPC2 = npc.ModNPC;
			if (((modNPC2 != null) ? ((ModType)modNPC2).Name : null) == "QueenJellyfish")
			{
				if (mmdrops)
				{
					type = ModContent.ItemType<JellyfishJam>();
				}
				if (exitems)
				{
					type2 = ModContent.ItemType<QueenJellyPin>();
				}
			}
			else
			{
				ModNPC modNPC3 = npc.ModNPC;
				if (((modNPC3 != null) ? ((ModType)modNPC3).Name : null) == "Viscount")
				{
					if (mmdrops)
					{
						type = ModContent.ItemType<RedCresent>();
					}
					if (exitems)
					{
						type2 = ModContent.ItemType<VampireCape>();
					}
				}
				else
				{
					ModNPC modNPC4 = npc.ModNPC;
					if (((modNPC4 != null) ? ((ModType)modNPC4).Name : null) == "StarScouter")
					{
						if (mmdrops)
						{
							type = ModContent.ItemType<RepurposedStarCaller>();
						}
						if (exitems)
						{
							type2 = ModContent.ItemType<StarScoutReticle>();
						}
					}
					else
					{
						ModNPC modNPC5 = npc.ModNPC;
						if (((modNPC5 != null) ? ((ModType)modNPC5).Name : null) == "BuriedChampion")
						{
							if (mmdrops)
							{
								type = ModContent.ItemType<ChampionWarHorn>();
							}
							if (exitems)
							{
								type2 = ModContent.ItemType<BannerofWar>();
							}
						}
						else
						{
							ModNPC modNPC6 = npc.ModNPC;
							if (((modNPC6 != null) ? ((ModType)modNPC6).Name : null) == "GraniteEnergyStorm")
							{
								if (mmdrops)
								{
									type = ModContent.ItemType<PocketEnergyStorm>();
								}
								if (exitems)
								{
									type2 = ModContent.ItemType<BandofCratons>();
								}
							}
							else
							{
								ModNPC modNPC7 = npc.ModNPC;
								if (modNPC7 != null && ((ModType)modNPC7).Name.StartsWith("BoreanStrider"))
								{
									if (mmdrops)
									{
										type = ModContent.ItemType<HeadHunter>();
									}
									if (exitems)
									{
										type2 = ModContent.ItemType<StriderMouthguard>();
									}
								}
								else
								{
									ModNPC modNPC8 = npc.ModNPC;
									if (modNPC8 != null && ((ModType)modNPC8).Name.StartsWith("FallenBeholder"))
									{
										if (mmdrops)
										{
											type = ModContent.ItemType<BeholderBlade>();
										}
										if (exitems)
										{
											type2 = ModContent.ItemType<BeholderTentacles>();
										}
									}
									else
									{
										ModNPC modNPC9 = npc.ModNPC;
										if (modNPC9 != null && ((ModType)modNPC9).Name.StartsWith("Lich"))
										{
											if (mmdrops)
											{
												type = ModContent.ItemType<LichWhip>();
											}
											if (exitems)
											{
												type2 = ModContent.ItemType<UndyingGaze>();
											}
										}
										else
										{
											ModNPC modNPC10 = npc.ModNPC;
											if (((modNPC10 != null) ? ((ModType)modNPC10).Name : null) == "ForgottenOneReleased")
											{
												if (mmdrops)
												{
													type = ModContent.ItemType<Shellxophone>();
												}
												if (exitems)
												{
													type2 = ModContent.ItemType<DeepDarkShellShield>();
												}
											}
											else if (mmdrops)
											{
												ModNPC modNPC11 = npc.ModNPC;
												if (((modNPC11 != null) ? ((ModType)modNPC11).Name : null) == "DreamEater")
												{
													type = ModContent.ItemType<Oneirophobia>();
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		if (mmdrops && type > 0)
		{
			((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnEMode(ItemDropRule.Common(type, 3, 1, 1), ItemDropRule.Common(type, 10, 1, 1)));
		}
		if (exitems && type2 > 0)
		{
			FargoSoulsUtil.EModeDrop(npcLoot, FargoSoulsUtil.BossBagDropCustom(type2, 1));
		}
	}
}
