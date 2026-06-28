using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SlainBossHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Pets;

public class SuspiciousMoisturizerBottlePro : ModProjectile
{
	public enum AIMode : byte
	{
		Idle,
		Pointing,
		SurferSign,
		Patting,
		SlainBoss,
		PlayerDead
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CustomAnimationCode _003C0_003E__Float;
	}

	private Vector2 pointTowards = Vector2.Zero;

	private bool setToDead;

	private bool lastOutOfCombat = true;

	private const int pattingCycles = 5;

	private const int pattingDuration = 180;

	private int bobTimer;

	private const int bobTimerMax = 150;

	private const float bobRotOffset = 0.3f;

	public AIMode AIState
	{
		get
		{
			return (AIMode)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (int)value;
		}
	}

	public int StayOnStateTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public float BobFactorPos => (float)bobTimer / 150f;

	public float BobFactorRot => (BobFactorPos + 0.3f) % 1f;

	public float BobPosSin => (float)Math.Sin(BobFactorPos * ((float)Math.PI * 2f));

	public Vector2 BobPosOffset => new Vector2(0f, BobPosSin * 6f);

	public float BobRotationSin => (float)Math.Sin(BobFactorRot * ((float)Math.PI * 2f));

	public override void SetStaticDefaults()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.DontAttachHideToAlpha[((ModProjectile)this).Projectile.type] = true;
		SettingsForCharacterPreview[] characterPreviewAnimations = Sets.CharacterPreviewAnimations;
		int type = ((ModProjectile)this).Projectile.type;
		SettingsForCharacterPreview obj = Sets.SimpleLoop(0, 5, 8, false).WithOffset(-2f, -18f).WithSpriteDirection(-1);
		object obj2 = _003C_003EO._003C0_003E__Float;
		if (obj2 == null)
		{
			CustomAnimationCode val = CharacterPreview.Float;
			_003C_003EO._003C0_003E__Float = val;
			obj2 = (object)val;
		}
		characterPreviewAnimations[type] = obj.WithCode((CustomAnimationCode)obj2);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(380);
		((ModProjectile)this).Projectile.tileCollide = false;
		((Entity)((ModProjectile)this).Projectile).width = 38;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overPlayers.Add(index);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)frame.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		if (AIState == AIMode.Patting)
		{
			drawOrigin.X += ((ModProjectile)this).Projectile.spriteDirection * ((Entity)((ModProjectile)this).Projectile).width / 2;
		}
		Vector2 offset = BobPosOffset + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + offset;
		float rotation = ((ModProjectile)this).Projectile.rotation;
		float scale = ((ModProjectile)this).Projectile.scale;
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0);
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, lightColor, rotation, drawOrigin, scale, effects, 0f);
		return false;
	}

	public override void AI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead && setToDead && AIState != AIMode.PlayerDead)
		{
			modPlayer.petSuspiciousMoisturizerBottle = false;
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!player.dead)
		{
			setToDead = false;
		}
		if (modPlayer.petSuspiciousMoisturizerBottle)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		bobTimer++;
		if (bobTimer >= 150)
		{
			bobTimer = 0;
		}
		HandleStateCooldown();
		StateAI();
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		lastOutOfCombat = modPlayer.OutOfCombat;
	}

	private void StateAI()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.hide = false;
		bool commonRotationHandle = true;
		bool commonDirectionhandle = true;
		bool commonPositionHandle = true;
		switch (AIState)
		{
		case AIMode.Pointing:
		{
			((ModProjectile)this).Projectile.frame = 7;
			if (pointTowards == Vector2.Zero)
			{
				return;
			}
			Vector2 towards = pointTowards - ((Entity)((ModProjectile)this).Projectile).Center;
			float desiredRotation = Utils.ToRotation(towards) - (float)Math.PI;
			((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(towards.X < 0f);
			if (((ModProjectile)this).Projectile.spriteDirection == -1)
			{
				desiredRotation += (float)Math.PI;
			}
			((ModProjectile)this).Projectile.rotation = Utils.AngleLerp(((ModProjectile)this).Projectile.rotation, desiredRotation, 0.1f);
			commonRotationHandle = false;
			commonDirectionhandle = false;
			break;
		}
		case AIMode.SurferSign:
			((ModProjectile)this).Projectile.frame = 9;
			break;
		case AIMode.Patting:
		{
			((ModProjectile)this).Projectile.frame = 8;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2((float)((10 + ((Entity)((ModProjectile)this).Projectile).width / 2) * -((Entity)player).direction), -32f);
			float duration = 36f;
			float cos = (float)Math.Cos((1f - (float)StayOnStateTimer / duration % 1f) * ((float)Math.PI * 2f));
			((ModProjectile)this).Projectile.rotation = 0.15f * (float)((ModProjectile)this).Projectile.spriteDirection + cos * 0.15f;
			((ModProjectile)this).Projectile.hide = true;
			commonRotationHandle = false;
			commonPositionHandle = false;
			bobTimer = 0;
			break;
		}
		case AIMode.SlainBoss:
			((ModProjectile)this).Projectile.frame = 5;
			break;
		case AIMode.PlayerDead:
			((ModProjectile)this).Projectile.frame = 6;
			break;
		default:
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter >= 8)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((ModProjectile)this).Projectile.frame > 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
			break;
		}
		}
		if (commonRotationHandle)
		{
			((ModProjectile)this).Projectile.rotation = BobRotationSin * 0.08f;
		}
		if (commonDirectionhandle)
		{
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -((Entity)player).direction);
		}
		if (commonPositionHandle)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(0f, -64f);
		}
	}

	private void HandleStateCooldown()
	{
		if (StayOnStateTimer > 0)
		{
			StayOnStateTimer--;
			if (StayOnStateTimer == 0)
			{
				AIState = AIMode.Idle;
				((ModProjectile)this).Projectile.NetSync();
			}
		}
		else
		{
			HandleStateTriggers();
		}
	}

	private void HandleStateTriggers()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (!setToDead || AIState != AIMode.PlayerDead)
		{
			Vector2 pointTowardsLocal;
			if (player.dead && !setToDead)
			{
				setToDead = true;
				StayOnStateTimer = 240;
				AIState = AIMode.PlayerDead;
			}
			else if (player.GetModPlayer<SlainBossPlayer>().HasSlainBossSecondsAgo(9))
			{
				StayOnStateTimer = 600;
				AIState = AIMode.SlainBoss;
			}
			else if (!lastOutOfCombat && player.GetThoriumPlayer().OutOfCombat && (float)player.statLife < (float)player.statLifeMax2 * 0.2f)
			{
				StayOnStateTimer = 180;
				AIState = AIMode.Patting;
			}
			else if (FindNearestInterestingEntityPosition(out pointTowardsLocal))
			{
				AIState = AIMode.Pointing;
				pointTowards = pointTowardsLocal;
			}
			else if (((Entity)player).wet)
			{
				AIState = AIMode.SurferSign;
			}
			else
			{
				AIState = AIMode.Idle;
			}
		}
	}

	private bool FindNearestInterestingEntityPosition(out Vector2 pointTowards)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		pointTowards = Vector2.Zero;
		NPC nearestNPC = null;
		float nearestNPCDistSQ = float.MaxValue;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)npc).active && (npc.rarity > 0 || npc.IsBossOrRelated()))
			{
				float distSQ = ((Entity)npc).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center);
				if (distSQ < 1440000f && distSQ < nearestNPCDistSQ)
				{
					nearestNPCDistSQ = distSQ;
					nearestNPC = npc;
				}
			}
		}
		if (nearestNPC != null)
		{
			pointTowards = ((Entity)nearestNPC).Center;
			return true;
		}
		Item nearestItem = null;
		float nearestItemDistSQ = float.MaxValue;
		int rareThreshold = (NPC.downedPlantBoss ? 8 : (Main.hardMode ? 5 : 2));
		for (int j = 0; j < Main.maxItems; j++)
		{
			Item item = Main.item[j];
			if (((Entity)item).active && item.rare != -1 && Math.Abs(item.rare) >= rareThreshold)
			{
				float distSQ2 = ((Entity)item).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center);
				if (distSQ2 < 1440000f && distSQ2 < nearestItemDistSQ)
				{
					nearestItemDistSQ = distSQ2;
					nearestItem = item;
				}
			}
		}
		if (nearestItem != null)
		{
			pointTowards = ((Entity)nearestItem).Center;
			return true;
		}
		return false;
	}
}
