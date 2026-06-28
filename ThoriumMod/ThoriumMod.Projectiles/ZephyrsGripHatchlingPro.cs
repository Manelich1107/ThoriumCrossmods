using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ZephyrsGripHatchlingPro : ThoriumProjectile
{
	private const int despawnThreshold = 30;

	private const int yOffset = 32;

	private int timeLeft;

	private int attachedDuration;

	private Vector2 lastArrivedPos;

	private bool spawned;

	public int ParentIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	private ref float AttachedDurationTimer => ref ((ModProjectile)this).Projectile.ai[1];

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	private bool AttachedToPlayer
	{
		get
		{
			if (AttachedDurationTimer > 0f)
			{
				return AttachedDurationTimer <= (float)attachedDuration;
			}
			return false;
		}
	}

	private bool IsDespawning => timeLeft < 30;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((Entity)((ModProjectile)this).Projectile).width = 74;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		fadeInTime = 5;
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null && parent.type == ModContent.ProjectileType<ZephyrsGripPro>() && parent.ModProjectile is ZephyrsGripPro hook)
			{
				timeLeft = ((ModProjectile)this).Projectile.timeLeft;
				ParentIdentity = parent.identity;
				attachedDuration = hook.HatchlingDuration;
				Vector2 origCenter = ((Entity)((ModProjectile)this).Projectile).Center;
				int dir = Math.Sign(((Entity)Main.player[parent.owner]).Center.X - origCenter.X);
				((Entity)((ModProjectile)this).Projectile).position.X += dir * 64;
				((Entity)((ModProjectile)this).Projectile).position.Y -= 32f;
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).position = ((Entity)projectile).position + Utils.NextVector2Square(Main.rand, -24f, 24f);
				float initialSpeed = 4f;
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(origCenter - ((Entity)((ModProjectile)this).Projectile).Center) * initialSpeed;
				((Entity)((ModProjectile)this).Projectile).position.Y -= 32f;
			}
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write7BitEncodedInt(attachedDuration);
		writer.Write7BitEncodedInt(timeLeft);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		attachedDuration = reader.Read7BitEncodedInt();
		timeLeft = reader.Read7BitEncodedInt();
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
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		if (!spawned)
		{
			spawned = true;
			for (int i = 0; i < 30; i++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.5f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.5f, 50, default(Color), 1.25f);
				obj.velocity *= 1.4f;
				obj.noGravity = true;
			}
		}
		timeLeft--;
		if (timeLeft <= 0 || ParentIdentity == -1 || ParentIdentity > Main.maxProjectiles)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<ZephyrsGripPro>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		HandleDespawning(player, parent);
		bool slowFlight = !AttachedToPlayer;
		if (IsDespawning)
		{
			DespawnAI(player);
		}
		else if (parent.ModProjectile is ZephyrsGripPro hook)
		{
			Vector2 targetPos = Utils.ToWorldCoordinates(hook.HatchlingTilePos, 8f, 8f);
			targetPos.Y -= 32f;
			if (!AttachedToPlayer && (lastArrivedPos == Vector2.Zero || lastArrivedPos != targetPos))
			{
				GoToPos(targetPos);
			}
			else
			{
				AttachToPlayer(player, targetPos);
				if (AttachedToPlayer)
				{
					AttachedDurationTimer += 1f;
					if (!AttachedToPlayer)
					{
						StartDespawnSequence();
					}
				}
			}
			slowFlight &= lastArrivedPos == Utils.ToWorldCoordinates(hook.HatchlingTilePos, 8f, 8f);
		}
		if (AttachedToPlayer)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			((Entity)((ModProjectile)this).Projectile).position.X += -((Entity)player).direction * 4;
			((Entity)((ModProjectile)this).Projectile).position.Y -= 32f;
			((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -((Entity)player).direction);
		}
		Animation(slowFlight);
	}

	private void StartDespawnSequence()
	{
		if (timeLeft > 30)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
			timeLeft = 30;
		}
	}

	private void AttachToPlayer(Player player, Vector2 targetPos)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		targetPos.Y += 32f;
		if (AttachedDurationTimer == 0f && ((Entity)player).DistanceSQ(targetPos) < 256f && ((((Entity)((ModProjectile)this).Projectile).direction == 1 && ((Entity)player).Left.X < targetPos.X) || (((Entity)((ModProjectile)this).Projectile).direction == -1 && ((Entity)player).Right.X > targetPos.X)))
		{
			player.AddBuff(8, attachedDuration, true, false);
			player.RemoveAllGrapplingHooks();
			AttachedDurationTimer = 1f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	private void GoToPos(Vector2 targetPos)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		float speed = 4f;
		((Entity)((ModProjectile)this).Projectile).velocity = Utils.SafeNormalize(targetPos - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.UnitX * (float)((Entity)((ModProjectile)this).Projectile).direction) * speed;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = -Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f));
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(targetPos) < 256f)
		{
			((ModProjectile)this).Projectile.netUpdate = true;
			lastArrivedPos = targetPos;
			((Entity)((ModProjectile)this).Projectile).Center = targetPos;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		}
	}

	private void DespawnAI(Player player)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha += 8;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f && ((Entity)player).velocity.Y < 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)player).velocity.Y * 0.8f;
		}
		int minY = 1;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > (float)(-minY))
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y -= 0.05f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y *= 0.96f;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = (float)Math.Sign(((Entity)player).velocity.X) * Math.Max(0.5f, Math.Abs(((Entity)player).velocity.X / 2f));
		}
	}

	private void HandleDespawning(Player player, Projectile parent)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDespawning)
		{
			if (!((Entity)player).active || player.dead || ((!((Entity)parent).active || parent.type != ModContent.ProjectileType<ZephyrsGripPro>()) && !AttachedToPlayer && Main.myPlayer == ((ModProjectile)this).Projectile.owner))
			{
				StartDespawnSequence();
			}
			else if (!(parent.ModProjectile is ZephyrsGripPro hook))
			{
				StartDespawnSequence();
			}
			else if (!AttachedToPlayer && hook.State == 1)
			{
				StartDespawnSequence();
			}
			else if (Utils.ToTileCoordinates(((Entity)parent).Center) != hook.HatchlingTilePos && hook.State == 2)
			{
				StartDespawnSequence();
			}
		}
	}

	private void Animation(bool slowFlight)
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (IsDespawning || (AttachedToPlayer && AttachedDurationTimer > (float)(attachedDuration / 2)))
		{
			if (((ModProjectile)this).Projectile.frame < 2)
			{
				((ModProjectile)this).Projectile.frame = 2;
			}
			if (((ModProjectile)this).Projectile.frameCounter > 5)
			{
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				projectile2.frame++;
				((ModProjectile)this).Projectile.frameCounter = 0;
				if (((ModProjectile)this).Projectile.frame >= 4)
				{
					((ModProjectile)this).Projectile.frame = 2;
				}
			}
			return;
		}
		int speed = 2;
		if (slowFlight)
		{
			speed = 4;
		}
		if (((ModProjectile)this).Projectile.frameCounter > speed)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 2)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}
}
