using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossStarScouter;

/// <summary>
/// Base class for all scounter cores
/// </summary>
public abstract class ScouterCoreBase : ModNPC
{
	public Vector3 lightColor;

	public int dustShader = -1;

	public float speed = 6f;

	public float inertia = 30f;

	public const int timeBetweenAttacks = 10;

	/// <summary>
	/// The time in ticks to start the vaporize attack. It will end after 2 x timeBetweenAttacks ticks, and then be ready 60 + timerOffset ticks later
	/// </summary>
	public int timerOffset;

	public float beamCooldownTimerIncrement = 1f;

	/// <summary>
	/// How much the beam should prefire. 0 = no prefire, 1 = full prefire
	/// </summary>
	public float prefireIntensity;

	public int beamType = -1;

	public int vaporizeType = -1;

	public int counter;

	public const sbyte fluxMax = 75;

	public sbyte flux;

	public bool shift;

	public bool letLooseStop;

	public bool spawned;

	public const float TimerReset = -60f;

	public const float BeamChargeTimerReset = 0f;

	public const float BeamChargeTimerThreshold = 30f;

	public const float BeamCooldownTimerReset = -180f;

	public bool LetLoose => BeamCooldownTimer >= 0f;

	/// <summary>
	/// Timer incremented every tick. Reset to TimerReset at timerOffset + 2 x timeBetweenAttacks ticks
	/// </summary>
	public float Timer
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

	public float BeamChargeTimer
	{
		get
		{
			return ((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	/// <summary>
	/// Controls cooldown of entering the "stop" state, and the "catching up" to a suitable beam shoot position
	/// </summary>
	public float BeamCooldownTimer
	{
		get
		{
			return ((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 5;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.PortraitScale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<StarScouter>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 500;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.scale = 1.25f;
		((Entity)((ModNPC)this).NPC).width = 54;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit4;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath14;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 0, 0);
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.netAlways = true;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<StarScouter>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Sky });
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = letLooseStop;
		writer.Write(BitsByte.op_Implicit(flags));
		writer.Write(flux);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		letLooseStop = ((BitsByte)(ref flags))[0];
		flux = reader.ReadSByte();
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		balance = 1f + Math.Max(0f, (float)(numPlayers - 1) * (2f / 3f));
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		float npcScale = ((ModNPC)this).NPC.scale;
		Vector2 yOffset = ((Entity)((ModNPC)this).NPC).Center;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			npcScale = 1f;
			((Vector2)(ref yOffset))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 7f);
		}
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, yOffset - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.75f, ((ModNPC)this).NPC.rotation, new Vector2(37f, 20f), npcScale, (SpriteEffects)0, 0f);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.frameCounter > 4.0)
		{
			counter++;
			if (counter >= Main.npcFrameCount[((ModNPC)this).NPC.type])
			{
				counter = 0;
			}
			((ModNPC)this).NPC.frameCounter = 0.0;
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool CheckActive()
	{
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<StarScouter>()])
		{
			return ((ModNPC)this).CheckActive();
		}
		NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
		return false;
	}

	public sealed override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, lightColor);
		((ModNPC)this).NPC.TargetClosest(false);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.3f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		if (!spawned)
		{
			flux += (sbyte)(18 * ((Entity)((ModNPC)this).NPC).whoAmI % 75);
			spawned = true;
		}
		Timer++;
		BeamCooldownTimer += beamCooldownTimerIncrement;
		SafeAI();
		bool canHit = Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height);
		float prefireDistance = ((Entity)player).velocity.X * 30f * prefireIntensity;
		bool withinAcceptableX = ((Entity)player).Left.X + prefireDistance < ((Entity)((ModNPC)this).NPC).Center.X && ((Entity)((ModNPC)this).NPC).Center.X < ((Entity)player).Right.X + prefireDistance;
		bool withinAcceptableY = ((Entity)((ModNPC)this).NPC).Bottom.Y < ((Entity)player).Top.Y && ((Entity)player).Top.Y - ((Entity)((ModNPC)this).NPC).Bottom.Y < 800f;
		if (!letLooseStop && LetLoose && withinAcceptableX && withinAcceptableY && canHit)
		{
			letLooseStop = true;
			((ModNPC)this).NPC.netSpam = 0;
			((ModNPC)this).NPC.netUpdate = true;
		}
		if (letLooseStop)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			BeamChargeTimer++;
			for (int i = 0; i < 2; i++)
			{
				int num6 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 92, 0f, 0f, 175, default(Color), 0.8f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				if (dustShader > -1)
				{
					Main.dust[num6].shader = GameShaders.Armor.GetSecondaryShader(dustShader, Main.LocalPlayer);
				}
				int num7 = Main.rand.Next(-25, 26);
				int num8 = Main.rand.Next(-25, 26);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.065f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.065f;
			}
		}
		else
		{
			flux += (sbyte)(Utils.ToDirectionInt(shift) * ((int)Math.Abs(Timer) % 4));
			if (flux > 75 && shift)
			{
				shift = false;
			}
			else if (flux <= -75 && !shift)
			{
				shift = true;
			}
			if (((Entity)((ModNPC)this).NPC).direction == 0)
			{
				((Entity)((ModNPC)this).NPC).direction = -1;
			}
			float realSpeed = speed;
			float offsetX = 120f;
			if (LetLoose)
			{
				realSpeed += BeamCooldownTimer / 30f;
				if (Main.GameUpdateCount % 60 == 0)
				{
					((ModNPC)this).NPC.netUpdate = true;
				}
				if (canHit && prefireIntensity > 0f)
				{
					offsetX += 1000f * prefireIntensity;
				}
			}
			((ModNPC)this).NPC.BasicMoveLeftRight(player, new Vector2(offsetX, (float)(-100 + flux)), realSpeed, inertia, netUpdate: true);
		}
		if (LetLoose && BeamChargeTimer >= 30f)
		{
			if (!player.dead && beamType > -1 && Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Bottom.X, ((Entity)((ModNPC)this).NPC).Bottom.Y + 10f, 0f, 5f, beamType, 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			letLooseStop = false;
			BeamChargeTimer = 0f;
			BeamCooldownTimer = -180f;
			((ModNPC)this).NPC.netUpdate = true;
		}
		Vector2 pos = ((Entity)((ModNPC)this).NPC).Bottom;
		Vector2 directionTowardsPlayer = ((Entity)player).DirectionFrom(pos);
		int vaporizeCount = 3;
		for (int j = 0; j < vaporizeCount; j++)
		{
			if (vaporizeType > -1 && Timer == (float)(timerOffset + j * 10))
			{
				if (!player.dead && Main.netMode != 1)
				{
					Projectile.NewProjectile(source, pos, directionTowardsPlayer * 12f, vaporizeType, 15, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				if (j == vaporizeCount - 1)
				{
					Timer = -60f;
				}
			}
		}
	}

	public virtual void SafeAI()
	{
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 92, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.25f);
				if (dustShader > -1)
				{
					Main.dust[dust].shader = GameShaders.Armor.GetSecondaryShader(dustShader, Main.LocalPlayer);
				}
			}
			for (int i = 0; i < 15; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.25f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ScouterCoreGore1").Type, 1f);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("ScouterCoreGore2").Type, 1f);
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 1, (float)hit.HitDirection, -1f, 125, default(Color), 0.75f);
			}
		}
	}
}
