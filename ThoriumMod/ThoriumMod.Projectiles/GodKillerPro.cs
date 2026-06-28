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
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GodKillerPro : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CastLight;

		public static TileActionAttempt _003C1_003E__CutTiles;
	}

	private const int MAX_CHARGE = 50;

	private const float MOVE_DISTANCE = 58f;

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

	public override void SetStaticDefaults()
	{
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1000;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<GraniteSurge>(), 90, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (Charge == 50f)
		{
			Vector2 unit = ((Entity)((ModProjectile)this).Projectile).velocity;
			DrawLaser(TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value, ((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center, unit, 10f, ((ModProjectile)this).Projectile.damage, -1.57f, 1f, 1000f, Color.White, 58);
		}
		return false;
	}

	/// <summary>
	/// The core function of drawing a laser
	/// </summary>
	public void DrawLaser(Texture2D texture, Vector2 start, Vector2 unit, float step, int damage, float rotation = 0f, float scale = 1f, float maxDist = 2000f, Color color = default(Color), int transDist = 50)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 origin = start;
		float r = Utils.ToRotation(unit) + rotation;
		for (float i = transDist; i <= Distance; i += step)
		{
			Color c = Color.White;
			origin = start + i * unit;
			Main.EntitySpriteDraw(texture, origin - Main.screenPosition, (Rectangle?)new Rectangle(0, 26, 28, 26), (i < (float)transDist) ? Color.Transparent : c, r, new Vector2(14f, 13f), scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, start + unit * ((float)transDist - step) - Main.screenPosition, (Rectangle?)new Rectangle(0, 0, 28, 26), Color.White, r, new Vector2(14f, 13f), scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(texture, start + (Distance + step) * unit - Main.screenPosition, (Rectangle?)new Rectangle(0, 52, 28, 26), Color.White, r, new Vector2(14f, 13f), scale, (SpriteEffects)0, 0f);
	}

	/// <summary>
	/// Change the way of collision check of the projectile
	/// </summary>
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (Charge == 50f)
		{
			Player p = Main.player[((ModProjectile)this).Projectile.owner];
			Vector2 unit = ((Entity)((ModProjectile)this).Projectile).velocity;
			float point = 0f;
			if (Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)p).Center, ((Entity)p).Center + unit * Distance, 22f, ref point))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// The AI of the projectile
	/// </summary>
	public override void AI()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.soundDelay <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.soundDelay = 10;
		}
		if (player.TryGetMousePosition(out var mousePosition))
		{
			Vector2 diff = mousePosition - ((Entity)player).Center;
			diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
			((Entity)((ModProjectile)this).Projectile).velocity = diff;
			((Entity)((ModProjectile)this).Projectile).direction = ((diff.X > 0f) ? 1 : (-1));
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 58f;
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
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] % 10f == 0f && !player.CheckMana(player.inventory[player.selectedItem], -1, true, false))
			{
				((ModProjectile)this).Projectile.Kill();
			}
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity;
			offset *= 38f;
			Vector2 pos = ((Entity)player).Center + offset - new Vector2(10f, 10f);
			if (Charge < 50f)
			{
				Charge++;
			}
			int chargeFact = (int)(Charge / 20f);
			Vector2 dustVelocity = Vector2.UnitX * 18f;
			dustVelocity = Utils.RotatedBy(dustVelocity, (double)(((ModProjectile)this).Projectile.rotation - 1.57f), default(Vector2));
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + dustVelocity;
			for (int k = 0; k < chargeFact + 1; k++)
			{
				Vector2 spawn = spawnPos + Utils.ToRotationVector2((float)Main.rand.NextDouble() * 6.28f) * (12f - (float)(chargeFact * 2));
				Dust obj = Main.dust[Dust.NewDust(pos, 20, 20, 88, ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f, 0, default(Color), 1f)];
				obj.velocity = Vector2.Normalize(spawnPos - spawn) * 1.5f * (10f - (float)chargeFact * 2f) / 10f;
				obj.noGravity = true;
				obj.scale = (float)Main.rand.Next(10, 20) * 0.05f;
			}
		}
		if (Charge < 50f)
		{
			return;
		}
		Vector2 start = ((Entity)player).Center;
		_ = ((Entity)((ModProjectile)this).Projectile).velocity * -1f;
		for (Distance = 58f; Distance <= 1200f; Distance += 5f)
		{
			start = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * Distance;
			if (!Collision.CanHitLine(((Entity)player).Center, 1, 1, start, 1, 1) && !Collision.CanHit(((Entity)player).Center, 1, 1, start, 1, 1))
			{
				Distance -= 5f;
				break;
			}
		}
		Vector2 dustPos = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * Distance;
		Vector2 dustVel = default(Vector2);
		for (int i = 0; i < 2; i++)
		{
			float num1 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * 1.57f;
			float num2 = (float)(Main.rand.NextDouble() * 0.800000011920929 + 1.0);
			((Vector2)(ref dustVel))._002Ector((float)Math.Cos(num1) * num2, (float)Math.Sin(num1) * num2);
			Dust obj2 = Main.dust[Dust.NewDust(dustPos, 0, 0, 88, dustVel.X, dustVel.Y, 0, default(Color), 1f)];
			obj2.noGravity = true;
			obj2.scale = 1.2f;
		}
		DelegateMethods.v3_1 = new Vector3(0.8f, 0.8f, 1f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (Distance - 58f);
		object obj3 = _003C_003EO._003C0_003E__CastLight;
		if (obj3 == null)
		{
			TileActionAttempt val2 = DelegateMethods.CastLight;
			_003C_003EO._003C0_003E__CastLight = val2;
			obj3 = (object)val2;
		}
		Utils.PlotTileLine(center, val, 26f, (TileActionAttempt)obj3);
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
