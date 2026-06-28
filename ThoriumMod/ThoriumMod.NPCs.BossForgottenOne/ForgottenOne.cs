using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossForgottenOne;

[LegacyName(new string[] { "Abyssion" })]
[AutoloadBossHead]
public class ForgottenOne : ModNPC
{
	public bool broadcasted;

	public int enrageBoost;

	public bool enraged;

	public int enrageTimer;

	public bool shielding;

	public bool noise;

	public bool spawnling;

	public int angry;

	public int counting;

	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 6;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(34f, -40f);
		value.PortraitPositionXOverride = 46f;
		value.PortraitPositionYOverride = -40f;
		value.Velocity = 1f;
		value.Rotation = MathHelper.ToRadians(135f);
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider(delegate(bool bag)
		{
			IItemDropRule val = ItemDropRule.Common(ModContent.ItemType<WhisperingHood>(), 1, 1, 1);
			Chains.OnSuccess(val, ItemDropRule.Common(ModContent.ItemType<WhisperingTabard>(), 1, 1, 1), false);
			Chains.OnSuccess(val, ItemDropRule.Common(ModContent.ItemType<WhisperingLeggings>(), 1, 1, 1), false);
			return new List<IItemDropRule>
			{
				ItemDropRule.Common(ModContent.ItemType<ForgottenOneMask>(), 7, 1, 1),
				(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<MantisShrimpPunch>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TrenchSpitter>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<OldGodsVision>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TheIncubator>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<SirensLyre>(), 1, 1, 1), val),
				ItemDropRule.Common(ModContent.ItemType<RlyehLostRod>(), 10, 1, 1)
			};
		});
	}

	public override void SetDefaults()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 60000;
		((ModNPC)this).NPC.damage = 80;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((Entity)((ModNPC)this).NPC).width = 170;
		((Entity)((ModNPC)this).NPC).height = 98;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.scale = 1.1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath8;
		((ModNPC)this).NPC.npcSlots = 40f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 20, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Beneath_the_Depths");
		((ModNPC)this).SpawnModBiomes = new int[1] { ((ModSceneEffect)ModContent.GetInstance<DepthsBiome>()).Type };
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new AnyForgottenOneCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)new SearchAliasInfoElement("fo"),
			(IBestiaryInfoElement)new SearchAliasInfoElement("abyssion")
		});
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void FindFrame(int frameHeight)
	{
		if (shielding)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 2.0)
			{
				counter++;
				if (counter >= 6)
				{
					counter = 4;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		else
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 12.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void AI()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		enraged = !((Entity)player).wet;
		Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		((ModNPC)this).NPC.rotation = Utils.ToRotation(toPlayer);
		float rage = 0f;
		if (enraged)
		{
			rage = 1.25f;
			angry = 90;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
			if (((ModNPC)this).NPC.timeLeft > 30)
			{
				((ModNPC)this).NPC.timeLeft = 30;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		if (!shielding)
		{
			if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.85)
			{
				if (((ModNPC)this).NPC.ai[0] >= 0f)
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 10f, ModContent.ProjectileType<Whirlpool>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[0] = -120 + enrageBoost;
				}
			}
			else if (((ModNPC)this).NPC.ai[0] >= 0f)
			{
				if (!player.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 12f, ModContent.ProjectileType<Whirlpool>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[0] = -90 + enrageBoost;
			}
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			shielding = ((ModNPC)this).NPC.ai[2] >= 0f && ((ModNPC)this).NPC.ai[2] < 600f;
		}
		else
		{
			shielding = false;
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.85)
		{
			((ModNPC)this).NPC.ai[2] += 1f;
			if (shielding)
			{
				((ModNPC)this).NPC.HitSound = SoundID.DD2_WitherBeastHurt;
				((ModNPC)this).NPC.defense = 999;
				if (((ModNPC)this).NPC.ai[1] >= 0f && !enraged)
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 24f, ModContent.ProjectileType<ForgottenOneSpit>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[1] = -5f;
				}
				else if (((ModNPC)this).NPC.ai[1] >= 0f && enraged)
				{
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 24f, ModContent.ProjectileType<ForgottenOneSpit2>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModNPC)this).NPC.ai[1] = -5f;
				}
			}
			else
			{
				((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
				((ModNPC)this).NPC.defense = 50;
			}
			if (((ModNPC)this).NPC.ai[2] >= 0f)
			{
				if (!noise)
				{
					SoundEngine.PlaySound(ref SoundID.NPCHit41, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					for (int k = 0; k < 20; k++)
					{
						Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
					}
					noise = true;
				}
				if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25 && !spawnling)
				{
					if (Main.netMode != 1)
					{
						int spawnCount = 5;
						for (int i = 0; i < spawnCount; i++)
						{
							NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X + Main.rand.Next(-24, 24), (int)((Entity)((ModNPC)this).NPC).Center.Y + Main.rand.Next(-24, 24), ModContent.NPCType<AbyssalSpawn>(), 0, 0f, 0f, 0f, 0f, 255);
						}
					}
					spawnling = true;
				}
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			if (((ModNPC)this).NPC.ai[2] >= 600f)
			{
				SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				noise = false;
				spawnling = false;
				for (int j = 0; j < 15; j++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.5f);
				}
				((ModNPC)this).NPC.ai[2] = -900 + angry;
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
		else
		{
			((ModNPC)this).NPC.defense = 50;
			noise = false;
			spawnling = false;
		}
		if (((ModNPC)this).NPC.ai[2] <= 0f)
		{
			ForgottenOneMovement(((ModNPC)this).NPC, rage);
		}
		if (((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.5 && !Main.expertMode) || ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.66 && Main.expertMode))
		{
			if (Main.expertMode && !broadcasted)
			{
				MiscHelper.ThoriumChatMessage("ExpertForgottenOne1", new Color(175, 75, 255));
				broadcasted = true;
			}
			for (int l = 0; l < 15; l++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 2.5f);
				Main.dust[dust].noGravity = true;
			}
			for (int m = 0; m < 10; m++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
				Main.dust[dust2].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			int currentLife = ((ModNPC)this).NPC.life;
			((ModNPC)this).NPC.Transform(ModContent.NPCType<ForgottenOneCracked>());
			if (Main.netMode == 2)
			{
				((ModNPC)this).NPC.life = currentLife;
				NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	public override void DrawEffects(ref Color drawColor)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (enraged)
		{
			drawColor = NPC.buffColor(drawColor, 1f, 0.35f, 0.15f, 1f);
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 39, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.6f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
			}
		}
	}

	public override bool CheckDead()
	{
		((ModNPC)this).NPC.life = 1;
		return false;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		SetCommonLoot(npcLoot, dummy: true);
	}

	public static void SetCommonLoot(NPCLoot npcLoot, bool dummy = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(ModContent.NPCType<ForgottenOne>(), (IItemDropRule)(object)notExpertRule);
		IItemDropRule[] rules = (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.Common(ModContent.ItemType<ForgottenOneTrophy>(), 10, 1, 1),
			(IItemDropRule)notExpertRule,
			ItemDropRule.BossBag(ModContent.ItemType<ForgottenOneTreasureBag>()),
			ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<ForgottenOneRelic>()),
			ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<WhisperingShell>(), 4)
		};
		((ILoot)(object)npcLoot).AddRulesPotentiallyDummy(rules, dummy);
	}

	public static bool AnyForgottenOneAlive(bool sameTickIgnore = true)
	{
		if (!sameTickIgnore)
		{
			if (!NPC.AnyNPCs(ModContent.NPCType<ForgottenOne>()) && !NPC.AnyNPCs(ModContent.NPCType<ForgottenOneCracked>()))
			{
				return NPC.AnyNPCs(ModContent.NPCType<ForgottenOneReleased>());
			}
			return true;
		}
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<ForgottenOne>()] && !NPC.npcsFoundForCheckActive[ModContent.NPCType<ForgottenOneCracked>()])
		{
			return NPC.npcsFoundForCheckActive[ModContent.NPCType<ForgottenOneReleased>()];
		}
		return true;
	}

	public static void ForgottenOneDefeat()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedForgottenOne)
		{
			MiscHelper.ThoriumChatMessage("ForgottenOneDefeat", new Color(51, 231, 90));
		}
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedForgottenOne, -1);
	}

	public static void ForgottenOneMovement(NPC npc, float rage)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Rectangle aroundPlayer = Utils.CenteredRectangle(((Entity)Main.player[npc.target]).Center, new Vector2(40f));
		((Rectangle)(ref aroundPlayer)).Inflate((int)(2f * rage), (int)(2f * rage));
		if ((float)((Rectangle)(ref aroundPlayer)).Left < ((Entity)npc).Center.X && (float)((Rectangle)(ref aroundPlayer)).Right > ((Entity)npc).Center.X)
		{
			((Entity)npc).velocity.X *= 0.9f;
		}
		else if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
		{
			((Entity)npc).velocity.X += -0.5f - rage;
			if (((Entity)npc).velocity.X > 2f + rage)
			{
				((Entity)npc).velocity.X += -0.6f - rage;
			}
			else if (((Entity)npc).velocity.X > rage)
			{
				((Entity)npc).velocity.X += 0.15f + rage;
			}
			if (((Entity)npc).velocity.X < -3f - rage)
			{
				((Entity)npc).velocity.X = -3f - rage;
			}
		}
		else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
		{
			((Entity)npc).velocity.X += 0.5f + rage;
			if (((Entity)npc).velocity.X < -2f - rage)
			{
				((Entity)npc).velocity.X += 0.6f + rage;
			}
			else if (((Entity)npc).velocity.X < 0f - rage)
			{
				((Entity)npc).velocity.X += -0.15f + rage;
			}
			if (((Entity)npc).velocity.X > 3f + rage)
			{
				((Entity)npc).velocity.X = 3f + rage;
			}
		}
		if ((float)((Rectangle)(ref aroundPlayer)).Top < ((Entity)npc).Center.Y && (float)((Rectangle)(ref aroundPlayer)).Bottom > ((Entity)npc).Center.Y)
		{
			((Entity)npc).velocity.Y *= 0.9f;
		}
		else if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -1.5f - rage)
		{
			((Entity)npc).velocity.Y += -0.08f - rage;
			if (((Entity)npc).velocity.Y < -1.5f - rage)
			{
				((Entity)npc).velocity.Y = -1.5f - rage;
			}
		}
		else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 1.5f + rage)
		{
			((Entity)npc).velocity.Y += 0.08f + rage;
			if (((Entity)npc).velocity.Y > 1.5f + rage)
			{
				((Entity)npc).velocity.Y = 1.5f + rage;
			}
		}
	}
}
