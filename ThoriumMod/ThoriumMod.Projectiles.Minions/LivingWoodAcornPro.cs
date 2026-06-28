using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class LivingWoodAcornPro : ModProjectile
{
	public bool doSpecialAttack;

	public bool doSpecialAbility;

	public bool playAttackAnimation;

	public bool playAbilityAnimation;

	public bool playAutoAnimation;

	public bool hasRally;

	public bool reachedRally = true;

	public Vector2 oldRally = ThoriumPlayer.familiarRallyDefault;

	public bool InAir
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0] != 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = (value ? 1f : 0f);
		}
	}

	public int AttackTimer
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

	public bool Attacking => AttackTimer > 0;

	public int FoundTargetTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public bool ShowAttackFrames
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] == 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = (value ? 1f : 0f);
		}
	}

	public bool BusyRallying
	{
		get
		{
			if (hasRally)
			{
				return !reachedRally;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 19;
		ThoriumCacheHandler.ProjUnreplaceableMinion.Add(((ModProjectile)this).Projectile.type);
		ThoriumCacheHandler.ProjFamiliar.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 28;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).DrawOffsetX = -17 + ((Entity)((ModProjectile)this).Projectile).width / 2;
		((ModProjectile)this).DrawOriginOffsetY = -14;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = doSpecialAttack;
		((BitsByte)(ref flags))[1] = doSpecialAbility;
		((BitsByte)(ref flags))[2] = (doSpecialAttack || doSpecialAbility) && ((ModProjectile)this).Projectile.spriteDirection == 1;
		writer.Write(BitsByte.op_Implicit(flags));
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		doSpecialAttack = ((BitsByte)(ref flags))[0];
		doSpecialAbility = ((BitsByte)(ref flags))[1];
		if (doSpecialAttack || doSpecialAbility)
		{
			((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((BitsByte)(ref flags))[2]);
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		fallThrough = false;
		((Entity)((ModProjectile)this).Projectile).velocity = Collision.TileCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, fallThrough, fallThrough, 1);
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Vector2 velocity = ((Entity)((ModProjectile)this).Projectile).velocity;
		if (((Entity)((ModProjectile)this).Projectile).honeyWet)
		{
			velocity *= 0.25f;
		}
		else if (((Entity)((ModProjectile)this).Projectile).wet)
		{
			velocity *= 0.5f;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + velocity;
		if (((ModProjectile)this).Projectile.tileCollide)
		{
			Vector4 vector = Collision.SlopeCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 0f, false);
			((Entity)((ModProjectile)this).Projectile).position.X = vector.X;
			((Entity)((ModProjectile)this).Projectile).position.Y = vector.Y;
			((Entity)((ModProjectile)this).Projectile).velocity.X = vector.Z;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = vector.W;
		}
		return false;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return Color.Lerp(lightColor, Color.White, 0.4f) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1271: Unknown result type (might be due to invalid IL or missing references)
		//IL_1287: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1374: Unknown result type (might be due to invalid IL or missing references)
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_1336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d9: Invalid comparison between Unknown and I4
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionLivingWoodAcorn = false;
		}
		if (modPlayer.minionLivingWoodAcorn)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModProjectile)this).Projectile).active = false;
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		hasRally = modPlayer.GetFamiliarRally(out var rally);
		Vector2 restingLocation;
		if (hasRally)
		{
			restingLocation = rally;
			if (oldRally != rally || !reachedRally)
			{
				reachedRally = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(restingLocation) < (float)(((Entity)((ModProjectile)this).Projectile).height * ((Entity)((ModProjectile)this).Projectile).width);
			}
			if (oldRally != rally)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y -= 1f;
				oldRally = rally;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 1000000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
				modPlayer.SetFamiliarRally(ThoriumPlayer.familiarRallyDefault, broadcast: true);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		else
		{
			reachedRally = false;
			restingLocation = ((Entity)player).Center;
			oldRally = ThoriumPlayer.familiarRallyDefault;
			if (((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) > 250000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
		}
		bool toLeft = false;
		bool toRight = false;
		int directionNumber = 1;
		int restingTileX = (int)restingLocation.X / 16;
		int restingTileY = (int)restingLocation.Y / 16;
		int selfTileX = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
		int selfTileY = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16;
		bool below = ((Entity)((ModProjectile)this).Projectile).Top.Y > restingLocation.Y;
		Tile val;
		int num;
		if (WorldGen.InWorld(restingTileX, restingTileY + 1, 0))
		{
			bool[] tileSolidTop = Main.tileSolidTop;
			val = Framing.GetTileSafely(restingTileX, restingTileY + 1);
			num = (tileSolidTop[((Tile)(ref val)).TileType] ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool rallyOnPlatform = (byte)num != 0;
		int num2;
		if (WorldGen.InWorld(selfTileX, selfTileY + 1, 0))
		{
			bool[] tileSolidTop2 = Main.tileSolidTop;
			val = Framing.GetTileSafely(selfTileX, selfTileY + 1);
			num2 = (tileSolidTop2[((Tile)(ref val)).TileType] ? 1 : 0);
		}
		else
		{
			num2 = 0;
		}
		bool selfOnPlatform = (byte)num2 != 0;
		if (((Entity)((ModProjectile)this).Projectile).lavaWet || (BusyRallying && (!WorldGen.InWorld(restingTileX, restingTileY, 0) || !WorldGen.SolidTile(restingTileX, restingTileY, false)) && (!Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, restingLocation, 1, 1) || (below && rallyOnPlatform) || (!below && selfOnPlatform))))
		{
			InAir = true;
			AttackTimer = 0;
		}
		int thresholdX = 10;
		int offsetX = 40 * (((ModProjectile)this).Projectile.minionPos + 1) * ((Entity)player).direction;
		if (hasRally)
		{
			offsetX = 0;
		}
		if (restingLocation.X < ((Entity)((ModProjectile)this).Projectile).Center.X - (float)thresholdX + (float)offsetX)
		{
			toLeft = true;
		}
		else if (restingLocation.X > ((Entity)((ModProjectile)this).Projectile).Center.X + (float)thresholdX + (float)offsetX)
		{
			toRight = true;
		}
		if (!Attacking)
		{
			int distMax = 500;
			if (!hasRally)
			{
				distMax += 50 * ((ModProjectile)this).Projectile.minionPos;
			}
			if (FoundTargetTimer > 0)
			{
				distMax += 500;
			}
			if (player.rocketDelay2 > 0)
			{
				InAir = true;
			}
			Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
			float num3 = restingLocation.X - center.X;
			float distY = restingLocation.Y - center.Y;
			if ((float)Math.Sqrt(num3 * num3 + distY * distY) > (float)distMax || (Math.Abs(distY) > 300f && FoundTargetTimer <= 0))
			{
				if (distY > 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				if (distY < 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				}
				InAir = true;
			}
		}
		if (InAir)
		{
			float velChange = 0.4f;
			int maxDistVel = 100;
			((ModProjectile)this).Projectile.tileCollide = false;
			Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Center;
			float distX = restingLocation.X - center2.X;
			if (!hasRally)
			{
				distX -= (float)(40 * ((Entity)player).direction);
			}
			float maxDist = 800f;
			bool hasTarget = false;
			int targetIndexLOS = -1;
			if (!BusyRallying)
			{
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					NPC target = Main.npc[j];
					if (!target.CanBeChasedBy((object)null, false))
					{
						continue;
					}
					float x = ((Entity)target).Center.X;
					float y = ((Entity)target).Center.Y;
					if (Math.Abs(restingLocation.X - x) + Math.Abs(restingLocation.Y - y) < maxDist)
					{
						if (Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
						{
							targetIndexLOS = j;
						}
						hasTarget = true;
						break;
					}
				}
			}
			if (!hasTarget && !hasRally)
			{
				distX -= (float)(40 * ((ModProjectile)this).Projectile.minionPos * ((Entity)player).direction);
			}
			if (hasTarget && targetIndexLOS >= 0)
			{
				InAir = false;
			}
			float distY2 = restingLocation.Y - center2.Y;
			float distVel = (float)Math.Sqrt(distX * distX + distY2 * distY2);
			float maxVel = 12f;
			float curVel = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
			if (maxVel < curVel)
			{
				maxVel = curVel;
			}
			if (distVel < (float)maxDistVel && ((Entity)player).velocity.Y == 0f && (hasRally ? (((Entity)((ModProjectile)this).Projectile).Center.Y <= restingLocation.Y) : (((Entity)((ModProjectile)this).Projectile).Bottom.Y <= ((Entity)player).Bottom.Y)) && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				InAir = false;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < -6f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -6f;
				}
			}
			if (distVel < 60f)
			{
				distX = ((Entity)((ModProjectile)this).Projectile).velocity.X;
				distY2 = ((Entity)((ModProjectile)this).Projectile).velocity.Y;
			}
			else
			{
				distVel = maxVel / distVel;
				distX *= distVel;
				distY2 *= distVel;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < distX)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + velChange;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + velChange * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > distX)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - velChange;
				if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - velChange * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y < distY2)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + velChange;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + velChange * 1.5f;
				}
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.Y > distY2)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - velChange;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y - velChange * 1.5f;
				}
			}
			if (((ModProjectile)this).Projectile.frame != 1)
			{
				((ModProjectile)this).Projectile.frame = 1;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0.5f)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			else if (((Entity)((ModProjectile)this).Projectile).velocity.X < -0.5f)
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI;
			return;
		}
		if (doSpecialAbility)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Vector2 pos = default(Vector2);
				((Vector2)(ref pos))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f);
				Vector2 vel = Vector2.UnitX * 3f;
				int dmg = (int)((float)((ModProjectile)this).Projectile.damage * 0.25f);
				float kb = ((ModProjectile)this).Projectile.knockBack;
				int type = ModContent.ProjectileType<LivingWoodAcornShotPro2>();
				Projectile.NewProjectile(source, pos, -vel, type, dmg, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source, pos, vel, type, dmg, kb, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			SoundEngine.PlaySound(ref SoundID.Item39, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			doSpecialAbility = false;
			playAbilityAnimation = true;
		}
		if (doSpecialAttack)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				Vector2 pos2 = default(Vector2);
				((Vector2)(ref pos2))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f);
				Vector2 vector = Main.MouseWorld - pos2;
				float speed = 12f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				float numberProjectiles = 3f;
				float rotation = MathHelper.ToRadians(4f);
				int dmg2 = (int)((float)((ModProjectile)this).Projectile.damage * 0.25f);
				float kb2 = ((ModProjectile)this).Projectile.knockBack;
				int type2 = ModContent.ProjectileType<LivingWoodAcornShotPro4>();
				for (int i = 0; (float)i < numberProjectiles; i++)
				{
					Vector2 perturbedSpeed = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation, rotation, (float)i / (numberProjectiles - 1f)), default(Vector2)) * 1f;
					Projectile.NewProjectile(source, pos2, perturbedSpeed, type2, dmg2, kb2, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
			SoundEngine.PlaySound(ref SoundID.Item17, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			doSpecialAttack = false;
			playAttackAnimation = true;
			ShowAttackFrames = true;
		}
		float posOffset = 40 * ((ModProjectile)this).Projectile.minionPos;
		if (hasRally)
		{
			posOffset = 0f;
		}
		int attackTimerMax = 120;
		int foundTargetTimerMax = 120;
		FoundTargetTimer--;
		if (FoundTargetTimer < 0)
		{
			FoundTargetTimer = 0;
		}
		if (Attacking)
		{
			AttackTimer--;
		}
		if (!Attacking || BusyRallying)
		{
			float x2 = ((Entity)((ModProjectile)this).Projectile).Center.X;
			float y2 = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			float maxDistCheck = 100000f;
			float maxDist2 = maxDistCheck;
			int targetIndex = -1;
			Vector2 shootCenter = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, -8f);
			NPC minionTarget = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
			if (minionTarget != null && minionTarget.CanBeChasedBy((object)null, false))
			{
				float npcX = ((Entity)minionTarget).Center.X;
				float npcY = ((Entity)minionTarget).Center.Y;
				float dist = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - npcX) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - npcY);
				if (dist < maxDistCheck)
				{
					if (targetIndex == -1 && dist <= maxDist2)
					{
						maxDist2 = dist;
						x2 = npcX;
						y2 = npcY;
					}
					if (Collision.CanHit(shootCenter, 1, 1, ((Entity)minionTarget).position, ((Entity)minionTarget).width, ((Entity)minionTarget).height))
					{
						maxDistCheck = dist;
						x2 = npcX;
						y2 = npcY;
						targetIndex = ((Entity)minionTarget).whoAmI;
					}
				}
			}
			if (targetIndex == -1)
			{
				for (int l = 0; l < Main.maxNPCs; l++)
				{
					NPC target2 = Main.npc[l];
					if (!target2.CanBeChasedBy((object)null, false))
					{
						continue;
					}
					float npcX2 = ((Entity)target2).Center.X;
					float npcY2 = ((Entity)target2).Center.Y;
					float dist2 = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - npcX2) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - npcY2);
					if (dist2 < maxDistCheck)
					{
						if (targetIndex == -1 && dist2 <= maxDist2)
						{
							maxDist2 = dist2;
							x2 = npcX2;
							y2 = npcY2;
						}
						if (Collision.CanHit(shootCenter, 1, 1, ((Entity)target2).position, ((Entity)target2).width, ((Entity)target2).height))
						{
							maxDistCheck = dist2;
							x2 = npcX2;
							y2 = npcY2;
							targetIndex = l;
						}
					}
				}
			}
			if (targetIndex == -1 && maxDist2 < maxDistCheck)
			{
				maxDistCheck = maxDist2;
			}
			float xDistCheck = 400f;
			if ((double)((Entity)((ModProjectile)this).Projectile).position.Y > Main.worldSurface * 16.0)
			{
				xDistCheck = 200f;
			}
			if (maxDistCheck < xDistCheck + posOffset && targetIndex == -1)
			{
				float distX2 = x2 - ((Entity)((ModProjectile)this).Projectile).Center.X;
				if (distX2 < -5f)
				{
					toLeft = true;
					toRight = false;
				}
				else if (distX2 > 5f)
				{
					toRight = true;
					toLeft = false;
				}
			}
			else if (targetIndex >= 0 && maxDistCheck < 1000f + posOffset)
			{
				FoundTargetTimer = foundTargetTimerMax;
				float distX3 = x2 - ((Entity)((ModProjectile)this).Projectile).Center.X;
				if (distX3 > 300f || distX3 < -300f)
				{
					if (distX3 < -50f)
					{
						toLeft = true;
						toRight = false;
					}
					else if (distX3 > 50f)
					{
						toRight = true;
						toLeft = false;
					}
				}
				else if (!BusyRallying)
				{
					playAutoAnimation = true;
					AttackTimer = attackTimerMax;
					float speed2 = 2f;
					Vector2 between = shootCenter;
					float velX = x2 - between.X;
					float velY = y2 - between.Y;
					float mag2 = (float)Math.Sqrt(velX * velX + velY * velY);
					if (mag2 > 0f)
					{
						mag2 = speed2 / mag2;
					}
					velX *= mag2;
					velY *= mag2;
					if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
					{
						Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, velX, velY, ModContent.ProjectileType<LivingWoodAcornShotPro>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, Main.myPlayer, 0f, 0f, 0f);
					}
					((ModProjectile)this).Projectile.spriteDirection = directionNumber;
					if (velX < 0f)
					{
						((ModProjectile)this).Projectile.spriteDirection = 1;
					}
					if (velX > 0f)
					{
						((ModProjectile)this).Projectile.spriteDirection = -1;
					}
					((ModProjectile)this).Projectile.netUpdate = true;
				}
			}
		}
		if (Attacking && !BusyRallying)
		{
			toLeft = false;
			toRight = false;
		}
		((ModProjectile)this).Projectile.rotation = 0f;
		((ModProjectile)this).Projectile.tileCollide = true;
		float velChange2 = 0.2f;
		float maxVel2 = 6f;
		float playerVel = Math.Abs(((Entity)player).velocity.X) + Math.Abs(((Entity)player).velocity.Y);
		if (maxVel2 < playerVel)
		{
			maxVel2 = playerVel;
			velChange2 = 0.3f;
		}
		if (toLeft)
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X > -3.5f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - velChange2;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X - velChange2 * 0.25f;
			}
		}
		else if (toRight)
		{
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 3.5f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + velChange2;
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + velChange2 * 0.25f;
			}
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.9f;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f - velChange2 && ((Entity)((ModProjectile)this).Projectile).velocity.X <= velChange2)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			}
		}
		bool solidWhereLeading = false;
		if (toLeft || toRight)
		{
			int i2 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
			int j2 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16;
			if (toLeft)
			{
				i2--;
			}
			if (toRight)
			{
				i2++;
			}
			i2 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
			if (WorldGen.SolidTile(i2, j2, false))
			{
				solidWhereLeading = true;
			}
		}
		bool playerBelow = false;
		if (((Entity)player).Bottom.Y - 8f > ((Entity)((ModProjectile)this).Projectile).Bottom.Y)
		{
			playerBelow = true;
		}
		Collision.StepUp(ref ((Entity)((ModProjectile)this).Projectile).position, ref ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ref ((ModProjectile)this).Projectile.stepSpeed, ref ((ModProjectile)this).Projectile.gfxOffY, 1, false, 0);
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			if (!playerBelow && Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0f)
			{
				int i3 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
				int j3 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16 + 1;
				if (toLeft)
				{
					i3--;
				}
				if (toRight)
				{
					i3++;
				}
				WorldGen.SolidTile(i3, j3, false);
			}
			if (solidWhereLeading)
			{
				int i4 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
				int i5 = (int)((Entity)((ModProjectile)this).Projectile).Bottom.Y / 16 + 1;
				if (!WorldGen.SolidTile(i4, i5, false))
				{
					val = ((Tilemap)(ref Main.tile))[i4, i5];
					if (!((Tile)(ref val)).IsHalfBlock)
					{
						val = ((Tilemap)(ref Main.tile))[i4, i5];
						if ((int)((Tile)(ref val)).Slope <= 0)
						{
							goto IL_1509;
						}
					}
				}
				try
				{
					i4 = (int)((Entity)((ModProjectile)this).Projectile).Center.X / 16;
					i5 = (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16;
					if (toLeft)
					{
						i4--;
					}
					if (toRight)
					{
						i4++;
					}
					i4 += (int)((Entity)((ModProjectile)this).Projectile).velocity.X;
					if (!WorldGen.SolidTile(i4, i5 - 1, false) && !WorldGen.SolidTile(i4, i5 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -5.1f;
					}
					else if (!WorldGen.SolidTile(i4, i5 - 2, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -7.1f;
					}
					else if (WorldGen.SolidTile(i4, i5 - 5, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -11.1f;
					}
					else if (WorldGen.SolidTile(i4, i5 - 4, false))
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -10.1f;
					}
					else
					{
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
					}
				}
				catch
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = -9.1f;
				}
			}
		}
		goto IL_1509;
		IL_1509:
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > maxVel2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = maxVel2;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f - maxVel2)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - maxVel2;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = 1;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
		{
			((ModProjectile)this).Projectile.spriteDirection = -1;
		}
		if (playAttackAnimation && ShowAttackFrames)
		{
			if (((ModProjectile)this).Projectile.frame < 11 || ((ModProjectile)this).Projectile.frame > 14)
			{
				((ModProjectile)this).Projectile.frame = 11;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame > 14)
				{
					((ModProjectile)this).Projectile.frame = 0;
					playAttackAnimation = false;
				}
			}
		}
		else if (playAbilityAnimation)
		{
			if (((ModProjectile)this).Projectile.frame < 15 || ((ModProjectile)this).Projectile.frame > 18)
			{
				((ModProjectile)this).Projectile.frame = 15;
			}
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter > 3)
			{
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				projectile4.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame > 18)
				{
					((ModProjectile)this).Projectile.frame = 0;
					playAbilityAnimation = false;
				}
			}
		}
		else if (playAutoAnimation)
		{
			if (((ModProjectile)this).Projectile.frame < 10 || ((ModProjectile)this).Projectile.frame > 10)
			{
				((ModProjectile)this).Projectile.frame = 10;
			}
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			projectile5.frameCounter++;
			if (((ModProjectile)this).Projectile.frameCounter < 8)
			{
				((ModProjectile)this).Projectile.frame = 10;
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 0;
				playAutoAnimation = false;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
		{
			ShowAttackFrames = false;
			if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
			{
				((ModProjectile)this).Projectile.frame = 0;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
			else if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.8f)
			{
				Projectile projectile6 = ((ModProjectile)this).Projectile;
				projectile6.frameCounter += (int)Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X);
				Projectile projectile7 = ((ModProjectile)this).Projectile;
				projectile7.frameCounter++;
				if (((ModProjectile)this).Projectile.frameCounter > 6)
				{
					Projectile projectile8 = ((ModProjectile)this).Projectile;
					projectile8.frame++;
					((ModProjectile)this).Projectile.frameCounter = 0;
				}
				if (((ModProjectile)this).Projectile.frame < 3)
				{
					((ModProjectile)this).Projectile.frame = 3;
				}
				if (((ModProjectile)this).Projectile.frame >= 9)
				{
					((ModProjectile)this).Projectile.frame = 3;
				}
			}
			else
			{
				((ModProjectile)this).Projectile.frame = 0;
				((ModProjectile)this).Projectile.frameCounter = 0;
			}
		}
		else if (((Entity)((ModProjectile)this).Projectile).velocity.Y < 0f || ((Entity)((ModProjectile)this).Projectile).velocity.Y > 0f)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = 2;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 10f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 10f;
		}
	}
}
