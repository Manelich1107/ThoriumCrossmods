using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.Granite;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossGraniteEnergyStorm;

[AutoloadBossHead]
public class GraniteEnergyStorm : ModNPC
{
	public const int effectFrameCount = 6;

	public int effectFrameY;

	public int rage;

	public int generate;

	public float scalePulse;

	public bool scaleShift;

	public override void SetStaticDefaults()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 1;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.CustomTexturePath = "ThoriumMod/Textures/GraniteEnergyStorm_Bestiary";
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][ModContent.BuffType<GraniteSurge>()] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<GraniteEnergyStormMask>(), 7, 1, 1),
			ItemDropRule.Common(3086, 1, bag ? 70 : 30, bag ? 100 : 60),
			ItemDropRule.Common(ModContent.ItemType<GraniteEnergyCore>(), 1, bag ? 6 : 4, bag ? 8 : 6),
			(IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<EnergyStormPartisan>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<EnergyStormBolter>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<EnergyProjector>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BoulderProbeStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ShockAbsorber>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 7000;
		((ModNPC)this).NPC.damage = 35;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 64;
		((Entity)((ModNPC)this).NPC).height = 64;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit3;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath37;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 6, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Eye_of_the_Storm");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Granite,
			(IBestiaryInfoElement)new SearchAliasInfoElement("ges")
		});
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 8.0)
		{
			effectFrameY++;
			if (effectFrameY >= 6)
			{
				effectFrameY = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D effectTexture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Rectangle effectFrame = Utils.Frame(effectTexture, 1, 6, 0, effectFrameY, 0, 0);
		Vector2 yOffset = ((Entity)((ModNPC)this).NPC).Center;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((Vector2)(ref yOffset))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 8f);
		}
		Color color = new Color(255, 255, 255, 150) * 1f;
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect2", (AssetRequestMode)2).Value, yOffset - screenPos, (Rectangle?)null, color, ((ModNPC)this).NPC.rotation, new Vector2(32f, 32f), ((ModNPC)this).NPC.scale, effects, 0f);
		spriteBatch.Draw(effectTexture, yOffset - screenPos, (Rectangle?)effectFrame, color, 0f, new Vector2(12f, 10f), ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override void AI()
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		rage = 0;
		rage += ((!NPC.npcsFoundForCheckActive[ModContent.NPCType<CoalescedEnergy>()]) ? 60 : 0);
		rage += (((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5) ? 30 : 0);
		rage += (((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.25) ? 30 : 0);
		scalePulse += ((!scaleShift) ? 0.01f : (-0.01f));
		if (scalePulse > 0.25f && !scaleShift)
		{
			scaleShift = true;
		}
		if (scalePulse <= 0f)
		{
			scaleShift = false;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.ai[3] >= 120f)
		{
			SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 8; k++)
			{
				int eng = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<CoalescedEnergy>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, (float)k, 0f, 0f, 255);
				if (eng < Main.maxNPCs && Main.netMode == 2)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, eng, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			((ModNPC)this).NPC.ai[3] = -1500f;
		}
		if (((ModNPC)this).NPC.ai[3] == 1f)
		{
			SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 8; i++)
			{
				if (Main.netMode != 1)
				{
					int eng2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<EnergyBarrier>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, (float)i, 0f, 255);
					if (eng2 < Main.maxNPCs && Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, eng2, 0f, 0f, 0f, 0, 0, 0);
					}
				}
			}
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (!player.dead && (double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.75)
		{
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[1] >= 180f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				if (Main.netMode != 1)
				{
					Vector2 pos = ((Entity)((ModNPC)this).NPC).Center;
					Vector2 destinationToPlayer = ((Entity)player).DirectionFrom(pos);
					Projectile.NewProjectile(source, pos, destinationToPlayer * 12f, ModContent.ProjectileType<GraniteCharge>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[1] = rage;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5 && Main.expertMode)
		{
			generate++;
			if (generate > 600 && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				int minionType = ModContent.NPCType<EnergyConduit>();
				int minionCount = 0;
				for (int u = 0; u < Main.maxNPCs; u++)
				{
					NPC target = Main.npc[u];
					if (((Entity)target).active && target.type == minionType)
					{
						minionCount++;
					}
				}
				if (minionCount < 5)
				{
					SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, minionType, 0, 0f, 0f, 0f, 0f, 255);
					}
					generate = 0;
				}
			}
		}
		if (!player.dead && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			((ModNPC)this).NPC.ai[0] += 1f;
			if (((ModNPC)this).NPC.ai[0] >= 510f)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				Vector2 offset = default(Vector2);
				for (int j = 0; j < 1; j++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-75, 76), (float)Main.rand.Next(-75, 76));
					Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X - 2f, ((Entity)((ModNPC)this).NPC).Center.Y - 6f) + offset, 20, 20, 15, 0f, 0f, 255, default(Color), 1.5f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.075f;
				}
			}
			if (((ModNPC)this).NPC.ai[0] >= 600f)
			{
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center) * 12f;
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.ai[0] = rage;
			}
		}
		if (((ModNPC)this).NPC.ai[0] < 510f)
		{
			((ModNPC)this).NPC.directionY = ((((Entity)player).position.Y - 150f > ((Entity)((ModNPC)this).NPC).position.Y) ? 1 : (-1));
			if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > -4f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.4f;
				if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.4f;
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.08f;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = -2f;
				}
			}
			else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < 4f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.4f;
				if (((Entity)((ModNPC)this).NPC).velocity.X < -2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.4f;
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.08f;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.X > 2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 2f;
				}
			}
			if (((ModNPC)this).NPC.directionY == -1 && ((Entity)((ModNPC)this).NPC).velocity.Y > -2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - 0.15f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y < -2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = -2f;
				}
			}
			else if (((ModNPC)this).NPC.directionY == 1 && ((Entity)((ModNPC)this).NPC).velocity.Y < 2f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + 0.15f;
				if (((Entity)((ModNPC)this).NPC).velocity.Y > 2f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = 2f;
				}
			}
		}
		NPC nPC = ((ModNPC)this).NPC;
		nPC.rotation -= 0.05f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 255, default(Color), 1.5f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.5f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 37, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
			}
		}
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 188;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(((ModNPC)this).NPC.type, (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GraniteEnergyStormTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<GraniteEnergyStormTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<GraniteEnergyStormRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<EnergizedQuadCube>(), 4));
	}

	public override void OnKill()
	{
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedGraniteEnergyStorm, -1);
	}
}
