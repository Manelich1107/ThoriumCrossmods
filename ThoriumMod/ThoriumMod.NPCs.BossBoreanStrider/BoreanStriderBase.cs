using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBoreanStrider;

public abstract class BoreanStriderBase : ModNPC
{
	public bool crash;

	public const int TeleportDelay = 420;

	public const int TeleportDuration = 60;

	public const int TeleportTotal = 480;

	public const int MaxTeleportDistSQ = 4840000;

	public const int TeleportHeight = 360;

	public ushort teleport;

	public const int bailMax = 480;

	public int bail;

	public bool bailed;

	public const int fangTimerMax = -90;

	public int fangTimer;

	public const int cascadeTimerMax = -720;

	public int cascadeTimer;

	public int crashTimerMax = 20;

	public int crashTimer;

	public Vector2 teleportLocation = Vector2.Zero;

	public const int teleportImmuneTimerMax = 30;

	public int teleportImmuneTimer;

	public float JumpTimer
	{
		get
		{
			return ((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = value;
		}
	}

	public virtual bool CrashVisuals => true;

	public virtual int FangTimerMax => -90;

	public virtual int CascadeTimerMax => -720;

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		bool sendTeleport = teleportLocation != Vector2.Zero;
		BitsByte bits = default(BitsByte);
		((BitsByte)(ref bits))[0] = sendTeleport;
		writer.Write(BitsByte.op_Implicit(bits));
		if (sendTeleport)
		{
			writer.Write((ushort)(teleportLocation.X / 16f));
			writer.Write((ushort)(teleportLocation.Y / 16f));
			writer.Write(teleport);
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		BitsByte bits = BitsByte.op_Implicit(reader.ReadByte());
		if (((BitsByte)(ref bits))[0])
		{
			ushort x = reader.ReadUInt16();
			ushort y = reader.ReadUInt16();
			teleportLocation = new Vector2((float)(int)x, (float)(int)y) * 16f;
			teleport = reader.ReadUInt16();
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[3];
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][44] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<BoreanStriderMask>(), 7, 1, 1),
			(IItemDropRule)(object)new MultipleFromRulesRule((!bag) ? 1 : 2, 1, ItemDropRule.Common(ModContent.ItemType<Glacier>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<GlacialSting>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<FreezeRay>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TheCryoFang>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<BoreanFangStaff>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 12000;
		((ModNPC)this).NPC.damage = 50;
		((ModNPC)this).NPC.defense = 16;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((Entity)((ModNPC)this).NPC).width = 96;
		((Entity)((ModNPC)this).NPC).height = 70;
		((ModNPC)this).NPC.aiStyle = 1;
		((ModNPC)this).NPC.scale = 1.3f;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.coldDamage = true;
		((ModNPC)this).NPC.GravityIgnoresLiquid = true;
		((ModNPC)this).NPC.GravityIgnoresSpace = true;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit13;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 8, 0, 0);
		((ModNPC)this).AIType = 141;
		((ModNPC)this).AnimationType = 3;
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Lost_in_the_Blizzard");
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		if (teleportImmuneTimer > 0)
		{
			return false;
		}
		return ((ModNPC)this).CanHitPlayer(target, ref cooldownSlot);
	}

	public override bool? CanFallThroughPlatforms()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target >= 0 && ((ModNPC)this).NPC.target < 255 && ((Entity)Main.player[((ModNPC)this).NPC.target]).Top.Y > ((Entity)((ModNPC)this).NPC).Bottom.Y)
		{
			return true;
		}
		return null;
	}

	public sealed override bool PreAI()
	{
		((Entity)((ModNPC)this).NPC).wet = false;
		return ((ModNPC)this).PreAI();
	}

	public sealed override void AI()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		bool canHit = Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height);
		if (teleportImmuneTimer > 0)
		{
			teleportImmuneTimer--;
		}
		else
		{
			fangTimer++;
			cascadeTimer++;
		}
		((ModNPC)this).NPC.alpha = (int)((float)teleportImmuneTimer / 30f * 255f);
		bool notTooFar = HandleTeleporting(player, canHit);
		HandleBail(player, notTooFar);
		HandleCrash(source);
		HandleCascade(source, canHit);
		HandleFang(source, player, canHit);
		SafeAI(player, canHit);
	}

	public virtual void SafeAI(Player player, bool canHit)
	{
	}

	private void HandleFang(IEntitySource source, Player player, bool canHit)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (fangTimer > 0 && canHit)
		{
			if (Main.netMode != 1)
			{
				Vector2 toPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, toPlayer * 10f, ModContent.ProjectileType<BlizzardFang>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			fangTimer = FangTimerMax;
		}
	}

	private void HandleCascade(IEntitySource source, bool canHit)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (cascadeTimer >= 0 && canHit)
		{
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.UnitY * 5f, ModContent.ProjectileType<BlizzardStart>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			cascadeTimer = CascadeTimerMax;
		}
	}

	private void HandleCrash(IEntitySource source)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		if (crashTimer > 0)
		{
			crashTimer--;
			return;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
		{
			crash = true;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
		{
			crash = false;
		}
		if (((Entity)((ModNPC)this).NPC).velocity.Y != 0f || !crash)
		{
			return;
		}
		crash = false;
		crashTimer = crashTimerMax;
		if (Main.netMode != 1)
		{
			int surgeType = ModContent.ProjectileType<FrostSurge>();
			Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X + 10f, ((Entity)((ModNPC)this).NPC).Bottom.Y - 10f, 7f, 0f, surgeType, 20, 0f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X - 10f, ((Entity)((ModNPC)this).NPC).Bottom.Y - 10f, -7f, 0f, surgeType, 20, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (CrashVisuals)
		{
			float num102 = 30f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 10f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity), default(Vector2));
				int num104 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 0, 0, 176, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.5f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = ((Entity)((ModNPC)this).NPC).Center + vector12;
				Main.dust[num104].position.X += 2f;
				Main.dust[num104].position.Y += 48f;
				Main.dust[num104].velocity = ((Entity)((ModNPC)this).NPC).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
		}
	}

	private void HandleBail(Player player, bool notTooFar)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		if (player.dead || !notTooFar)
		{
			bail++;
		}
		else
		{
			bail = 0;
		}
		if (bail >= 480 && !bailed)
		{
			bailed = true;
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 50; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-7, 7), (float)Main.rand.Next(-7, 7), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 172, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1f);
			}
			if (Main.netMode != 1)
			{
				((ModNPC)this).NPC.Despawn();
			}
		}
	}

	private bool HandleTeleporting(Player player, bool canHit)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) > 4840000f)
		{
			return false;
		}
		HandleTeleporting_DuringTeleport();
		HandleTeleport_DoTeleport();
		short timerIncrement = 1;
		if (!canHit)
		{
			timerIncrement++;
		}
		else
		{
			Rectangle hitbox = ((Entity)player).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModNPC)this).NPC).Hitbox))
			{
				timerIncrement -= 2;
			}
		}
		int temp = teleport + timerIncrement;
		if (temp < 0)
		{
			temp = 0;
		}
		teleport = (ushort)temp;
		HandleTeleporting_DecideTeleport(player);
		return true;
	}

	private void HandleTeleporting_DecideTeleport(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (!(teleportLocation == Vector2.Zero) || teleport < 420 || Main.netMode == 1)
		{
			return;
		}
		float gravity = ((ModNPC)this).NPC.gravity;
		int heightY = 22;
		int num = (int)(((Entity)player).Bottom.Y - (float)((Entity)((ModNPC)this).NPC).height) / 16;
		int endY = num - heightY;
		float time = (float)Math.Sqrt(720f / gravity);
		if (player.CanDrown())
		{
			time /= 2f;
		}
		float xOffset = time * ((Entity)player).velocity.X;
		float postTeleportAdjust = 2.15f;
		int widthX = ((Entity)((ModNPC)this).NPC).width / 16 + 1;
		int startX = (int)(((Entity)player).Top.X + postTeleportAdjust * xOffset) / 16 - widthX / 2;
		int endX = startX + widthX;
		teleportLocation = Vector2.Zero;
		for (int y = num; y > endY; y--)
		{
			for (int x = startX; x < endX; x++)
			{
				bool obstructed = false;
				if (!WorldGen.InWorld(x, y, 0))
				{
					obstructed = true;
				}
				else
				{
					Tile tile = Framing.GetTileSafely(x, y);
					if (((Tile)(ref tile)).HasUnactuatedTile && Main.tileSolid[((Tile)(ref tile)).TileType])
					{
						obstructed = true;
					}
				}
				if (obstructed || player.CanDrown())
				{
					teleportLocation = new Vector2((float)startX, (float)y) * 16f;
					break;
				}
			}
			if (teleportLocation != Vector2.Zero)
			{
				break;
			}
		}
		if (teleportLocation == Vector2.Zero)
		{
			teleportLocation = new Vector2((float)startX, (float)endY) * 16f;
		}
		teleport = 420;
		NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
	}

	private void HandleTeleport_DoTeleport()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		if (teleportLocation != Vector2.Zero && teleport >= 480)
		{
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-7, 7), (float)Main.rand.Next(-7, 7), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
			}
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.netOffset *= 0f;
			((Entity)((ModNPC)this).NPC).position = teleportLocation;
			SoundEngine.PlaySound(ref SoundID.Item45, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 50; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-7, 7), (float)Main.rand.Next(-7, 7), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.2f);
			}
			teleport = 0;
			teleportImmuneTimer = 30;
			teleportLocation = Vector2.Zero;
		}
	}

	private void HandleTeleporting_DuringTeleport()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (!(teleportLocation != Vector2.Zero) || teleport < 420 || teleport > 480)
		{
			return;
		}
		float teleportProgress = (float)(teleport - 420) / 60f;
		if (teleportProgress > 0f && teleportProgress < 1f)
		{
			Vector2 offset = default(Vector2);
			for (int k = 0; k < 2; k++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
				Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X - 2f, ((Entity)((ModNPC)this).NPC).Center.Y - 6f) + offset, 20, 20, 15, 0f, 0f, 255, default(Color), 1.5f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.075f;
			}
		}
	}

	public static void SetCommonLoot(NPCLoot npcLoot, bool dummy = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(ModContent.NPCType<BoreanStrider>(), (IItemDropRule)(object)notExpertRule);
		IItemDropRule[] rules = (IItemDropRule[])(object)new IItemDropRule[5]
		{
			ItemDropRule.Common(ModContent.ItemType<BoreanStriderTrophy>(), 10, 1, 1),
			(IItemDropRule)notExpertRule,
			ItemDropRule.BossBag(ModContent.ItemType<BoreanStriderTreasureBag>()),
			ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BoreanStriderRelic>()),
			ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<FrozenBalloon>(), 4)
		};
		((ILoot)(object)npcLoot).AddRulesPotentiallyDummy(rules, dummy);
	}

	public static bool AnyStriderAlive(bool sameTickIgnore = true)
	{
		if (!sameTickIgnore)
		{
			if (!NPC.AnyNPCs(ModContent.NPCType<BoreanStrider>()))
			{
				return NPC.AnyNPCs(ModContent.NPCType<BoreanStriderPopped>());
			}
			return true;
		}
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BoreanStrider>()])
		{
			return NPC.npcsFoundForCheckActive[ModContent.NPCType<BoreanStriderPopped>()];
		}
		return true;
	}
}
