using System.Collections.Generic;
using System.IO;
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
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.Bronze;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBuriedChampion;

[LegacyName(new string[] { "TheBuriedWarrior" })]
[AutoloadBossHead]
public class BuriedChampion : ModNPC
{
	public int phaseSwapTimer;

	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public int shifted;

	public int angry;

	public int attackState;

	public bool strike;

	public bool charge;

	public bool charging;

	public override void SetStaticDefaults()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 14;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.PortraitPositionYOverride = 8f;
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<BuriedChampionMask>(), 7, 1, 1),
			ItemDropRule.Common(3081, 1, bag ? 70 : 30, bag ? 100 : 60),
			ItemDropRule.Common(ModContent.ItemType<BronzeAlloyFragments>(), 1, bag ? 6 : 4, bag ? 8 : 6),
			(IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<ChampionSwiftBlade>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ChampionsTrifectaShot>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ChampionBomberStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ChampionsGodHand>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<ChampionsRebuttal>(), 1, 1, 1))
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
		((Entity)((ModNPC)this).NPC).width = 66;
		((Entity)((ModNPC)this).NPC).height = 66;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath39;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 6, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/A_Hero_No_More");
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return Color.Lerp(drawColor, Color.White, 0.35f) * ((ModNPC)this).NPC.Opacity;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Marble,
			(IBestiaryInfoElement)new SearchAliasInfoElement("bc")
		});
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = ((ModNPC)this).NPC.aiStyle == -1;
		((BitsByte)(ref flags))[1] = sideRight;
		((BitsByte)(ref flags))[2] = strike;
		((BitsByte)(ref flags))[3] = charge;
		((BitsByte)(ref flags))[4] = charging;
		writer.Write(BitsByte.op_Implicit(flags));
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		((ModNPC)this).NPC.aiStyle = (((BitsByte)(ref flags))[0] ? (-1) : (-2));
		sideRight = ((BitsByte)(ref flags))[1];
		strike = ((BitsByte)(ref flags))[2];
		charge = ((BitsByte)(ref flags))[3];
		charging = ((BitsByte)(ref flags))[4];
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (phaseSwapTimer > 0)
		{
			Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Effect", (AssetRequestMode)2).Value;
			SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
			Vector2 drawPosition = ((Entity)((ModNPC)this).NPC).Center - screenPos;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)(texture.Width / 2), (float)(texture.Height / 2 / Main.npcFrameCount[((ModNPC)this).NPC.type]));
			spriteBatch.Draw(texture, drawPosition, (Rectangle?)((ModNPC)this).NPC.frame, new Color(255, 255, 255, 50) * ((float)phaseSwapTimer * 0.025f), ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (strike)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 14)
				{
					strike = false;
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		if (charge)
		{
			counter = 13;
		}
		if (attackState == 0 && !strike && !charge)
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		if (attackState == 1)
		{
			NPC nPC3 = ((ModNPC)this).NPC;
			nPC3.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 8)
				{
					counter = 4;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		if (attackState == 2)
		{
			NPC nPC4 = ((ModNPC)this).NPC;
			nPC4.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter >= 12)
				{
					counter = 8;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void AI()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_165b: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1095: Unknown result type (might be due to invalid IL or missing references)
		//IL_109b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_166e: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_122b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1243: Unknown result type (might be due to invalid IL or missing references)
		//IL_1254: Unknown result type (might be due to invalid IL or missing references)
		//IL_1269: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.aiStyle != -2)
		{
			NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		}
		if (phaseSwapTimer > 0)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			phaseSwapTimer--;
			return;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.aiStyle == -1)
		{
			((ModNPC)this).NPC.ai[1] -= 1f;
		}
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 0.5f;
			if (((ModNPC)this).NPC.timeLeft > 10)
			{
				((ModNPC)this).NPC.timeLeft = 10;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		Vector2 directionTowardsPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		if ((double)((ModNPC)this).NPC.life >= (double)((ModNPC)this).NPC.lifeMax * 0.66)
		{
			attackState = 0;
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.82)
			{
				angry = 15;
			}
			else
			{
				angry = 0;
			}
			if (((ModNPC)this).NPC.ai[0] == 80f)
			{
				counter = 12;
				strike = true;
			}
			if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 90f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) * 12f, 0f, ModContent.ProjectileType<BuriedShock>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[0] = angry;
			}
			if (((ModNPC)this).NPC.ai[2] >= 360f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				((ModNPC)this).NPC.ai[0] = 0f;
				charge = true;
				charging = true;
				for (int k = 0; k < 3; k++)
				{
					int num234 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, 0f - (float)((ModNPC)this).NPC.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
					Dust obj = Main.dust[num234];
					obj.velocity *= 0.2f;
					obj.noGravity = true;
				}
			}
			if (((ModNPC)this).NPC.ai[2] >= 420f)
			{
				((ModNPC)this).NPC.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 destination = default(Vector2);
				((Vector2)(ref destination))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(destination) * 14f;
				((ModNPC)this).NPC.netUpdate = true;
				((ModNPC)this).NPC.ai[2] = 0f;
			}
			if (((ModNPC)this).NPC.ai[3] >= 600f)
			{
				if (!player.dead && Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
				{
					Projectile.NewProjectile((IEntitySource)(object)new AttachedEntityEntitySource_Parent((Entity)(object)((ModNPC)this).NPC, (Entity)(object)player), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<BuriedDaggerSpawner>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[3] = 0f;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			strike = false;
			charge = false;
			attackState = 1;
			if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.5)
			{
				angry = 25;
			}
			else
			{
				angry = 15;
			}
			if (shifted != 1)
			{
				counter = 4;
				((ModNPC)this).NPC.ai[0] = -60f;
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.ai[3] = 0f;
				phaseSwapTimer = 120;
				SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				for (int i = 0; i < 20; i++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
				}
				shifted = 1;
			}
			if (!player.dead && ((ModNPC)this).NPC.ai[0] >= 60f)
			{
				SoundEngine.PlaySound(ref SoundID.Item5, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) * 8f, 0f, ModContent.ProjectileType<BuriedArrow>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[0] = angry;
			}
			if (((ModNPC)this).NPC.ai[2] == 580f)
			{
				((ModNPC)this).NPC.ai[3] -= 120f;
			}
			if (((ModNPC)this).NPC.ai[2] >= 580f)
			{
				if (((ModNPC)this).NPC.ai[2] == 580f)
				{
					((ModNPC)this).NPC.netUpdate = true;
				}
				((ModNPC)this).NPC.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 moveTo = default(Vector2);
				((Vector2)(ref moveTo))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(moveTo) * 12f;
			}
			if (!player.dead && ((ModNPC)this).NPC.ai[2] >= 600f)
			{
				SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -3.5f, 0f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0f, -2.5f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, -2f, -2f, ModContent.ProjectileType<BuriedArrow2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (!player.dead && ((ModNPC)this).NPC.ai[3] >= 300f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				if (((ModNPC)this).NPC.ai[3] == 300f)
				{
					SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					for (int j = 0; j < 10; j++)
					{
						Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
					}
				}
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				((ModNPC)this).NPC.ai[0] = 0f;
				if (((ModNPC)this).NPC.ai[3] == 360f || ((ModNPC)this).NPC.ai[3] == 390f || ((ModNPC)this).NPC.ai[3] >= 420f)
				{
					int dustType = 113;
					float dustScale = 1f;
					int arrowType = ModContent.ProjectileType<BuriedArrowC>();
					if (((ModNPC)this).NPC.ai[3] == 390f)
					{
						dustType = 44;
						arrowType = ModContent.ProjectileType<BuriedArrowP>();
					}
					else if (((ModNPC)this).NPC.ai[3] >= 420f)
					{
						dustType = 6;
						dustScale = 1.25f;
						arrowType = ModContent.ProjectileType<BuriedArrowF>();
						((ModNPC)this).NPC.ai[3] = -120f;
					}
					for (int l = 0; l < 8; l++)
					{
						int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, dustType, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 125, default(Color), dustScale);
						Main.dust[dust].noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item102, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X - 10f, ((Entity)((ModNPC)this).NPC).Center.Y, directionTowardsPlayer.X * 14f, directionTowardsPlayer.Y * 14f, arrowType, 30, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
			}
		}
		if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			((ModNPC)this).NPC.defense = 0;
			strike = false;
			charge = false;
			charging = false;
			attackState = 2;
			if (shifted != 2)
			{
				counter = 8;
				SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				((ModNPC)this).NPC.ai[0] = 0f;
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.ai[3] = 0f;
				phaseSwapTimer = 120;
				for (int m = 0; m < 20; m++)
				{
					Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 255, default(Color), 1.5f);
				}
				NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X + 45, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<FallenChampion2>(), 0, 0f, 0f, 0f, 0f, 255);
				if (Main.expertMode)
				{
					NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X - 45, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<FallenChampion1>(), 0, 0f, 0f, 0f, 0f, 255);
				}
				shifted = 2;
			}
			if (((ModNPC)this).NPC.ai[3] >= 90f)
			{
				SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X + (float)(Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) * 10), ((Entity)((ModNPC)this).NPC).Center.Y, (float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) * 7f, 0f, ModContent.ProjectileType<BuriedMagic>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				((ModNPC)this).NPC.ai[3] = 0f;
			}
			if (((ModNPC)this).NPC.ai[0] >= 580f)
			{
				((ModNPC)this).NPC.ai[3] = -60f;
				((ModNPC)this).NPC.aiStyle = -2;
				sideRight = !sideRight;
				Vector2 moveTo2 = default(Vector2);
				((Vector2)(ref moveTo2))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
				((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(moveTo2) * 10f;
			}
			if (((ModNPC)this).NPC.ai[0] >= 600f)
			{
				((ModNPC)this).NPC.ai[0] = 0f;
			}
			if (((ModNPC)this).NPC.ai[2] > 300f)
			{
				((ModNPC)this).NPC.ai[3] = 0f;
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				for (int n = 0; n < 1; n++)
				{
					int num235 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, 0f, 0f, 100, default(Color), 1.25f);
					Main.dust[num235].noGravity = true;
					Dust obj2 = Main.dust[num235];
					obj2.velocity *= 0.75f;
					int num236 = Main.rand.Next(-50, 51);
					int num237 = Main.rand.Next(-50, 51);
					Main.dust[num235].position.X += num236;
					Main.dust[num235].position.Y += num237;
					Main.dust[num235].velocity.X = (0f - (float)num236) * 0.05f;
					Main.dust[num235].velocity.Y = (0f - (float)num237) * 0.05f;
				}
			}
			if (((ModNPC)this).NPC.ai[2] == 360f || ((ModNPC)this).NPC.ai[2] == 420f || ((ModNPC)this).NPC.ai[2] == 480f)
			{
				for (int num238 = 0; num238 < 10; num238++)
				{
					int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
					Main.dust[dust2].noGravity = true;
				}
				SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				int index = NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y + 16, ModContent.NPCType<MagicalBurst>(), 0, ((Entity)player).Center.X, ((Entity)player).Center.Y, 0f, 0f, 255);
				if (index < Main.maxNPCs && Main.netMode == 2)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
				}
				if (((ModNPC)this).NPC.ai[2] == 480f)
				{
					((ModNPC)this).NPC.ai[2] = -300f;
				}
			}
		}
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		if (!shift)
		{
			flux += 2;
		}
		else
		{
			flux -= 2;
		}
		if (flux > 120 && !shift)
		{
			shift = true;
		}
		if (flux <= -60)
		{
			shift = false;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.8f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.8f : 0.07f);
		}
		((Entity)((ModNPC)this).NPC).velocity.Y = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.Y, -14f, 14f);
		if (!charging)
		{
			((ModNPC)this).NPC.aiStyle = -1;
			charge = false;
			if (sideRight)
			{
				if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X + 375f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X + 475f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
				}
			}
			else
			{
				if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X - 375f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X - 475f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
				}
			}
			((Entity)((ModNPC)this).NPC).velocity.X = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.X, -14f, 14f);
		}
		else if (((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).Center.X - 250f || ((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X + 250f)
		{
			charging = false;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.5f);
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int j = 0; j < 2; j++)
			{
				Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BuriedGore1").Type, 1.2f);
			}
			for (int l = 0; l < 1; l++)
			{
				Vector2 pos2 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos2, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BuriedGore2").Type, 1.2f);
			}
			for (int m = 0; m < 2; m++)
			{
				Vector2 pos3 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos3, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BuriedGore3").Type, 1.2f);
			}
			for (int n = 0; n < 2; n++)
			{
				Vector2 pos4 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos4, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BuriedGore4").Type, 1.2f);
			}
			for (int num = 0; num < 2; num++)
			{
				Vector2 pos5 = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos5, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BuriedGore5").Type, 1.2f);
			}
		}
		else
		{
			for (int num2 = 0; (double)num2 < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; num2++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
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
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<BuriedChampionTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<BuriedChampionTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BuriedChampionRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<SwordOfDestiny>(), 4));
	}

	public override void OnKill()
	{
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedBuriedChampion, -1);
	}
}
