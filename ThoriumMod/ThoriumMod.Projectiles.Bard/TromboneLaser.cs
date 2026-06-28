using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class TromboneLaser : BardProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CastLight;

		public static TileActionAttempt _003C1_003E__CutTiles;
	}

	private const int MAX_CHARGE = 40;

	private const float MOVE_DISTANCE = 50f;

	private const int ChargeWindupMax = 60;

	public float Distance
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public float Charge
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public float ChargeWindup
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public float ChargeWindupRatio => ChargeWindup / 60f;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1000;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Rectangle rect = Utils.CenteredRectangle(((Entity)target).Center, new Vector2((float)Math.Min(((Entity)target).width, 20)));
		for (int i = 0; i < 2; i++)
		{
			Dust obj = Dust.NewDustDirect(Utils.TopLeft(rect), rect.Width, rect.Height, 222, 0f, 0f, 0, default(Color), 1f);
			obj.noGravity = true;
			obj.noLight = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (Charge == 40f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			Vector2 center = GetOrigin(player) + new Vector2(0f, player.gfxOffY);
			Vector2 unit = ((Entity)((ModProjectile)this).Projectile).velocity;
			Color color = Color.White * 0.9f;
			((Color)(ref color)).A = (byte)(255f - 255f / (1f + Ease(ChargeWindupRatio)));
			float scale = 1.5f - 0.6f * Ease(ChargeWindupRatio);
			int frameYBody = 24;
			int frameBodyHeight = 30;
			float startOffset = 60f;
			float speed = 2.5f;
			Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			ProjectileExtras.DrawLaser(value, frameYBody, frameBodyHeight, center, unit, 0.4f, -(float)Math.PI / 2f, scale, Distance, color, startOffset, speed);
			color *= 0.75f;
			ProjectileExtras.DrawLaser(value, frameYBody, frameBodyHeight, center, unit, 0.4f, -(float)Math.PI / 2f, scale * 1.2f, Distance, color, startOffset, speed, 1f);
		}
		return false;
		static float Ease(float x)
		{
			if (!((double)x < 0.5))
			{
				return 1f - MathF.Pow(-2f * x + 2f, 3f) / 2f;
			}
			return 4f * x * x * x;
		}
	}

	/// <summary>
	/// Change the way of collision check of the projectile
	/// </summary>
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (Charge == 40f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			Vector2 center = GetOrigin(player);
			Vector2 unit = ((Entity)((ModProjectile)this).Projectile).velocity;
			float point = 0f;
			if (Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), center, center + unit * Distance, 22f, ref point))
			{
				return true;
			}
		}
		return false;
	}

	public Vector2 GetOrigin(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = Utils.Floor(player.MountedCenter - new Vector2(0f, 6f));
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(4f, -8f * player.gravDir);
		if (player.gravDir == -1f)
		{
			offset.Y += 10f;
		}
		if (((Entity)player).direction == -1)
		{
			offset.Y *= -1f;
		}
		return val + Utils.RotatedBy(offset, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
	}

	/// <summary>
	/// The AI of the projectile
	/// </summary>
	public override void AI()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Expected O, but got Unknown
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (!thoriumPlayer.accPitchHelper)
			{
				if (thoriumPlayer.bardResource > 0)
				{
					(player.HeldItem.ModItem as Trombone)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
					SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					thoriumPlayer.inspirationRegenTimer = -60f;
					thoriumPlayer.inspirationRegenBase = 0f;
					thoriumPlayer.bardResource--;
				}
				else
				{
					((ModProjectile)this).Projectile.Kill();
				}
			}
			((ModProjectile)this).Projectile.ai[1] = -15f;
		}
		Vector2 center = GetOrigin(player) + new Vector2(0f, player.gfxOffY);
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 diff = mousePosition - ((Entity)player).Center - new Vector2(0f, player.gfxOffY);
			diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
			((Entity)((ModProjectile)this).Projectile).velocity = diff;
			((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
		}
		((Entity)((ModProjectile)this).Projectile).position = center + ((Entity)((ModProjectile)this).Projectile).velocity * 50f;
		((ModProjectile)this).Projectile.timeLeft = 2;
		int dir = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(dir);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)dir, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)dir);
		if (!player.channel || player.noItems || player.CCed)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		else
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity;
			offset *= 30f;
			Vector2 pos = center + offset - new Vector2((float)(4 + ((Entity)player).direction * 8), 6f) + Vector2.UnitY * 2f * (float)((Entity)player).direction;
			if (Charge < 40f)
			{
				Charge++;
				if (Charge == 40f)
				{
					ScreenShakeSystem.AddScreenShake(new ScreenShake(14, 4f, ((Entity)player).Center));
				}
			}
			float chargeFact = Charge / 40f;
			Vector2 dustVelocity = ((Entity)((ModProjectile)this).Projectile).velocity * 18f;
			Vector2 spawnPos = center + dustVelocity;
			for (int k = 0; (float)k < chargeFact * 0.8f; k++)
			{
				Vector2 spawn = spawnPos + Utils.ToRotationVector2((float)Main.rand.NextDouble() * 6.28f) * (12f - chargeFact * 2f);
				Dust dust = Main.dust[Dust.NewDust(pos, 12, 14, 222, ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 0, default(Color), 1f)];
				dust.velocity = Vector2.Normalize(spawnPos - spawn) * 1.5f * (10f - chargeFact * 2f) / 10f;
				dust.position += ((Entity)((ModProjectile)this).Projectile).velocity * 16f;
				if (Charge == 40f)
				{
					dust.velocity += ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
				}
				dust.noGravity = true;
				dust.scale = (float)Main.rand.Next(10, 20) * 0.05f;
			}
		}
		if (Charge < 40f)
		{
			return;
		}
		if (ChargeWindup < 60f)
		{
			ChargeWindup++;
		}
		for (Distance = 50f; Distance <= 800f; Distance += 5f)
		{
			Vector2 start = center - new Vector2((float)(((Entity)player).direction * 15), 0f) + ((Entity)((ModProjectile)this).Projectile).velocity * Distance;
			if (!Collision.CanHitLine(((Entity)player).Center, 1, 1, start, 1, 1) && !Collision.CanHit(((Entity)player).Center, 1, 1, start, 1, 1))
			{
				Distance -= 5f;
				break;
			}
		}
		Vector2 val = center + ((Entity)((ModProjectile)this).Projectile).velocity * (Distance + 16.666666f);
		float num1 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * 1.57f;
		float num2 = (float)(Main.rand.NextDouble() * 0.800000011920929 + 1.0);
		Vector2 dustVel = default(Vector2);
		((Vector2)(ref dustVel))._002Ector((float)Math.Cos(num1) * num2, (float)Math.Sin(num1) * num2);
		Dust obj = Dust.NewDustDirect(val, 0, 0, 222, dustVel.X, dustVel.Y, 0, default(Color), 1f);
		obj.noGravity = true;
		obj.scale = 1.2f;
		DelegateMethods.v3_1 = new Vector3(1f, 1f, 0.6f);
		Vector2 center2 = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val2 = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (Distance - 50f);
		object obj2 = _003C_003EO._003C0_003E__CastLight;
		if (obj2 == null)
		{
			TileActionAttempt val3 = DelegateMethods.CastLight;
			_003C_003EO._003C0_003E__CastLight = val3;
			obj2 = (object)val3;
		}
		Utils.PlotTileLine(center2, val2, 26f, (TileActionAttempt)obj2);
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void CutTiles()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		DelegateMethods.tilecut_0 = (TileCuttingContext)2;
		Vector2 unit = ((Entity)((ModProjectile)this).Projectile).velocity;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + unit * Distance;
		float num = (float)(((Entity)((ModProjectile)this).Projectile).width + 16) * ((ModProjectile)this).Projectile.scale;
		object obj = _003C_003EO._003C1_003E__CutTiles;
		if (obj == null)
		{
			TileActionAttempt val2 = DelegateMethods.CutTiles;
			_003C_003EO._003C1_003E__CutTiles = val2;
			obj = (object)val2;
		}
		Utils.PlotTileLine(center, val, num, (TileActionAttempt)obj);
	}
}
