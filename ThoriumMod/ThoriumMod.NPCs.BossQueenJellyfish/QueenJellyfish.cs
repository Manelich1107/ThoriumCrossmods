using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Dusts;
using ThoriumMod.Items.BossQueenJellyfish;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossQueenJellyfish;

[LegacyName(new string[] { "QueenJelly" })]
[AutoloadBossHead]
public class QueenJellyfish : ModNPC
{
	public float speed;

	public int bubbleTimer;

	public int whirlPoolTimer;

	public int spawnFrequency;

	public int attackFrequency;

	public int spawnType = 1;

	public int diverOffset;

	public int counting;

	public int counter;

	public override void SetStaticDefaults()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 8;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<QueenJellyfishMask>(), 7, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<DeeplightTorch>(), 1, bag ? 75 : 50, bag ? 100 : 75),
			ItemDropRule.Common(3111, 1, bag ? 6 : 5, bag ? 12 : 10),
			(IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<SparkingJellyBall>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<GiantGlowstick>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BuccaneerBlunderBuss>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<JellyPondWand>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ConchShell>(), 1, 1, 1)),
			ItemDropRule.Common(ModContent.ItemType<QueensGlowstick>(), bag ? 4 : 5, 1, 1)
		});
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 4000;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.alpha = 75;
		((Entity)((ModNPC)this).NPC).width = 76;
		((Entity)((ModNPC)this).NPC).height = 76;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/In_Over_Your_Head");
		((ModNPC)this).NPC.value = Item.buyPrice(0, 3, 0, 0);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Ocean,
			(IBestiaryInfoElement)new SearchAliasInfoElement("qj")
		});
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void FindFrame(int frameHeight)
	{
		if (whirlPoolTimer < 60)
		{
			counting++;
			if (counting >= 64)
			{
				counting = 0;
				counter = 0;
				diverOffset = 6;
			}
			if (counting >= 8 && counting < 16)
			{
				counter = 1;
				diverOffset = 6;
			}
			if (counting >= 16 && counting < 24)
			{
				counter = 2;
				diverOffset = 6;
			}
			if (counting >= 24 && counting < 32)
			{
				counter = 3;
				diverOffset = 0;
			}
			if (counting >= 32 && counting < 40)
			{
				counter = 4;
				diverOffset = -10;
			}
			if (counting >= 40 && counting < 48)
			{
				counter = 5;
				diverOffset = -10;
			}
			if (counting >= 48 && counting < 56)
			{
				counter = 6;
				diverOffset = 0;
			}
			if (counting >= 56 && counting < 64)
			{
				counter = 7;
				diverOffset = 6;
			}
		}
		else
		{
			counter = 5;
			diverOffset = -10;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (!ThoriumWorld.downedQueenJellyfish && !((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Diver", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, drawColor, ((ModNPC)this).NPC.rotation, new Vector2(23f, (float)(36 + diverOffset)), 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Vector2 offSetY = ((Entity)((ModNPC)this).NPC).Center;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((Vector2)(ref offSetY))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 14f);
		}
		if (counter <= 2 || counter == 7)
		{
			offSetY.Y -= 58f;
		}
		if (counter == 3 || counter == 6)
		{
			offSetY.Y -= 24f;
		}
		if (counter == 4 || counter == 5)
		{
			offSetY.Y -= 0f;
		}
		SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
		Vector2 drawPosition = offSetY - screenPos;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type] + 46));
		spriteBatch.Draw(texture, drawPosition, (Rectangle?)null, drawColor, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
	}

	public override void ModifyHitByItem(Player player, Item item, ref HitModifiers modifiers)
	{
		IncreaseVulnerability(player, item, ref modifiers);
	}

	public void IncreaseVulnerability(Player player, Item item, ref HitModifiers modifiers, float? mult = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (whirlPoolTimer > 60)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= mult ?? 2f;
		}
	}

	public override void AI()
	{
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			whirlPoolTimer = 0;
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.1f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 225f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 1f : 0.1f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 225f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 1f : 0.1f);
		}
		((Entity)((ModNPC)this).NPC).velocity.Y = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.Y, -14f, 14f);
		if (whirlPoolTimer <= 0)
		{
			if (((ModNPC)this).NPC.rotation <= 0.35f && ((ModNPC)this).NPC.rotation >= -0.35f)
			{
				NPC nPC = ((ModNPC)this).NPC;
				nPC.rotation += 0.01f * (float)((Entity)((ModNPC)this).NPC).direction;
			}
			if (((ModNPC)this).NPC.rotation > 0.35f)
			{
				((ModNPC)this).NPC.rotation = 0.34f;
			}
			if (((ModNPC)this).NPC.rotation < -0.35f)
			{
				((ModNPC)this).NPC.rotation = -0.34f;
			}
		}
		else
		{
			((ModNPC)this).NPC.rotation = 0f;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[1] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		bubbleTimer++;
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if (whirlPoolTimer < 60)
		{
			if (spawnType > 0)
			{
				if (((ModNPC)this).NPC.ai[0] >= 0f)
				{
					int minionCount = 0;
					for (int u = 0; u < Main.maxNPCs; u++)
					{
						NPC target = Main.npc[u];
						if (((Entity)target).active && target.type == ModContent.NPCType<ZealousJellyfish>())
						{
							minionCount++;
						}
					}
					if (minionCount < 3 && Main.netMode != 1)
					{
						int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<ZealousJellyfish>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
						if (index < Main.maxNPCs && Main.netMode == 2)
						{
							NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
						}
					}
					((ModNPC)this).NPC.ai[0] = -300 + spawnFrequency;
				}
				if (spawnType > 1)
				{
					if (((ModNPC)this).NPC.ai[1] >= 0f)
					{
						int minionCount2 = 0;
						for (int i = 0; i < Main.maxNPCs; i++)
						{
							NPC target2 = Main.npc[i];
							if (((Entity)target2).active && target2.type == ModContent.NPCType<SpittingJellyfish>())
							{
								minionCount2++;
							}
						}
						if (minionCount2 < 3 && Main.netMode != 1)
						{
							int index2 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<SpittingJellyfish>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
							if (index2 < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, index2, 0f, 0f, 0f, 0, 0, 0);
							}
							((ModNPC)this).NPC.ai[1] = -600 + spawnFrequency;
							((ModNPC)this).NPC.netUpdate = true;
						}
					}
					if (spawnType > 2 && ((ModNPC)this).NPC.ai[2] >= 0f)
					{
						int minionCount3 = 0;
						for (int j = 0; j < Main.maxNPCs; j++)
						{
							NPC target3 = Main.npc[j];
							if (((Entity)target3).active && target3.type == ModContent.NPCType<DistractingJellyfish>())
							{
								minionCount3++;
							}
						}
						if (minionCount3 < 3 && Main.netMode != 1)
						{
							int index3 = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<DistractingJellyfish>(), 0, (float)((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 255);
							if (index3 < Main.maxNPCs && Main.netMode == 2)
							{
								NetMessage.SendData(23, -1, -1, (NetworkText)null, index3, 0f, 0f, 0f, 0, 0, 0);
							}
							((ModNPC)this).NPC.ai[2] = -180 + spawnFrequency;
							((ModNPC)this).NPC.netUpdate = true;
						}
					}
				}
			}
			if ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.8)
			{
				speed = 6f;
				spawnType = 1;
				attackFrequency = 0;
				spawnFrequency = 0;
			}
			if ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.6 && (double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.8)
			{
				speed = 7f;
				spawnType = 2;
				attackFrequency = 60;
				spawnFrequency = 30;
			}
			if ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.4 && (double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6)
			{
				speed = 8f;
				spawnType = 3;
				attackFrequency = 120;
				spawnFrequency = 45;
			}
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.4)
			{
				speed = 9f;
				spawnType = 3;
				attackFrequency = 180;
				spawnFrequency = 60;
			}
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.6 && !player.dead && bubbleTimer >= 0 && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height) && ((Entity)(object)player).IsOnStandableGround())
			{
				if (Main.netMode != 1)
				{
					Vector2 pos = ((Entity)((ModNPC)this).NPC).Center;
					Vector2 directionToPlayer = ((Entity)player).DirectionFrom(pos);
					Projectile.NewProjectile(source, pos, directionToPlayer * speed, ModContent.ProjectileType<BubbleBomb>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				bubbleTimer = -300 + attackFrequency;
			}
		}
		else
		{
			bubbleTimer = -300 + attackFrequency;
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.4)
		{
			whirlPoolTimer++;
			if (whirlPoolTimer > 0 && whirlPoolTimer < 59)
			{
				for (int l = 0; l < 5; l++)
				{
					int num235 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height + 550, 29, 0f, -8f, 100, default(Color), 3f);
					Main.dust[num235].noGravity = true;
				}
			}
			if (whirlPoolTimer > 60)
			{
				((ModNPC)this).NPC.defense = 5 * ((ModNPC)this).NPC.defDefense;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			}
			else
			{
				((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense;
			}
			if (Main.netMode != 1)
			{
				int whirlPoolTimerStart = 81;
				int count = 12;
				if (whirlPoolTimer <= whirlPoolTimerStart && whirlPoolTimer > whirlPoolTimerStart - 2 * count)
				{
					int type = ModContent.ProjectileType<QueenTorrent>();
					for (int k = 0; k < count; k++)
					{
						if (whirlPoolTimer == whirlPoolTimerStart - 2 * k)
						{
							int offsetY = 100 + 40 * k;
							float ai0 = ((k >= 9) ? 3f : ((k >= 7) ? 2f : ((k < 5) ? 0f : 1f)));
							Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + (float)offsetY, 0f, 0f, type, 25, 0f, Main.myPlayer, ai0, 0f, 0f);
						}
					}
				}
			}
			if (whirlPoolTimer == 540 && Main.netMode != 2)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishWhirlpoolGore1").Type, 1f);
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishWhirlpoolGore2").Type, 1f);
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishWhirlpoolGore3").Type, 1f);
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishWhirlpoolGore4").Type, 1f);
			}
			if (whirlPoolTimer > 600)
			{
				whirlPoolTimer = -600;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.4 && Main.expertMode && whirlPoolTimer > 60)
		{
			if (((ModNPC)this).NPC.localAI[0] == 0f)
			{
				if (Main.netMode != 1)
				{
					for (int m = 0; m < 6; m++)
					{
						if (Projectile.NewProjectile((IEntitySource)(object)new TentacleEntitySource((Entity)(object)((ModNPC)this).NPC, m), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<QueenJellyfishArm>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f) == 1000)
						{
							((Entity)((ModNPC)this).NPC).active = false;
							return;
						}
					}
				}
				((ModNPC)this).NPC.localAI[0] = 1f;
			}
			((ModNPC)this).AI();
		}
		NPC nPC2 = ((ModNPC)this).NPC;
		nPC2.rotation /= 5f;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 22; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ModContent.DustType<JellyDust>(), 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2.5f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 4; i++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishGore1").Type, 1.2f);
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishGore2").Type, 1.2f);
			}
			for (int j = 0; j < 2; j++)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishGore3").Type, 1.2f);
			}
			for (int l = 0; l < 1; l++)
			{
				Vector2 pos3 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos3, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("QueenJellyfishGore4").Type, 1.2f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ModContent.DustType<JellyDust>(), (float)hit.HitDirection, -1f, 0, default(Color), 1.2f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(((ModNPC)this).NPC.type, (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<QueenJellyfishTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<QueenJellyfishTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<QueenJellyfishRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<DiverPlushie>(), 4));
	}

	public override void OnKill()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedQueenJellyfish)
		{
			if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<Diverman>()])
			{
				int num = NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<Diverman>(), 0, 0f, 0f, 0f, 0f, 255);
				Main.npc[num].homeless = true;
				MiscHelper.ThoriumChatMessage("DiverFree", new Color(0, 128, 225));
			}
			MiscHelper.ThoriumChatMessage("QueenJellyfishWarning", new Color(55, 231, 90));
		}
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedQueenJellyfish, -1);
	}
}
