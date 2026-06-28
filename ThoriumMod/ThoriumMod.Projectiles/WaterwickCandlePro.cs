using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class WaterwickCandlePro : ModProjectile
{
	private const float homingRange = 250f;

	private const float homingVelo = 20f;

	private const float homingAccel = 0.5f;

	private const float veloSmoothing = 3f;

	private const float stopHomingDistance = 1f;

	private const int targetTimeLeft = 420;

	private const int expiryTimeLeft = 240;

	private const int explosionSize = 100;

	private int flameTimer = 5;

	private Vector2[] flamePos = (Vector2[])(object)new Vector2[4];

	public override string Texture => "ThoriumMod/Projectiles/Healer/GraveGoodPro";

	public int Timer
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

	public int TargetIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(659);
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 30)
		{
			float a = (float)((ModProjectile)this).Projectile.timeLeft / 30f;
			((ModProjectile)this).Projectile.alpha = (int)(255f - 255f * a);
		}
		return new Color(255 - ((ModProjectile)this).Projectile.alpha, 255 - ((ModProjectile)this).Projectile.alpha, 255 - ((ModProjectile)this).Projectile.alpha, 128 - ((ModProjectile)this).Projectile.alpha / 2);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle sourceRectangle = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 origin = Utils.Size(sourceRectangle) / 2f;
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((ModProjectile)this).Projectile.Opacity * 0.5f;
		Main.EntitySpriteDraw(texture2D, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Vector2[] array = flamePos;
		foreach (Vector2 flameOffset in array)
		{
			Vector2 drawPosition = ((Entity)((ModProjectile)this).Projectile).Center + flameOffset - Main.screenPosition;
			Main.EntitySpriteDraw(texture2D, drawPosition, (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.immune[((ModProjectile)this).Projectile.owner] = 5;
		((ModProjectile)this).Projectile.timeLeft = 0;
	}

	private void SearchTarget()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (Timer > 0)
		{
			Timer--;
		}
		if (Timer > 0 || TargetIndex >= 0 || ((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		Timer = 5;
		int index = -1;
		float closestDistance = 250f;
		for (int k = 0; k < Main.maxNPCs; k++)
		{
			NPC npc = Main.npc[k];
			if (npc.CanBeChasedBy((object)((ModProjectile)this).Projectile, false) && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)npc).Center, 0, 0))
			{
				float distance = Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)npc).Center);
				if (distance < closestDistance)
				{
					closestDistance = distance;
					index = k;
				}
			}
		}
		if (index >= 0)
		{
			TargetIndex = index;
			((ModProjectile)this).Projectile.timeLeft = 420;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		SearchTarget();
		if (((ModProjectile)this).Projectile.timeLeft > 30 && ((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 12;
			if (((ModProjectile)this).Projectile.alpha < 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft > 30 && ((ModProjectile)this).Projectile.alpha < 128 && Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
		{
			((ModProjectile)this).Projectile.alpha = 128;
		}
		if (((ModProjectile)this).Projectile.alpha < 0)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		if (++projectile2.frameCounter > 4)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			if (++projectile3.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		flameTimer--;
		if (flameTimer <= 0)
		{
			flameTimer = 5;
			for (int k = 0; k < 4; k++)
			{
				flamePos[k].X = (float)Main.rand.Next(-10, 11) * 0.25f;
				flamePos[k].Y = (float)Main.rand.Next(-10, 1) * 0.4f;
			}
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(0f, 0.5f, 1f) * ((ModProjectile)this).Projectile.Opacity);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		float timeRatio = ((ModProjectile)this).Projectile.ai[1] / 180f * ((float)Math.PI * 2f);
		float dustScale = 0.25f;
		if (((ModProjectile)this).Projectile.timeLeft < 120)
		{
			dustScale = 0.75f;
		}
		if (((ModProjectile)this).Projectile.timeLeft < 60)
		{
			dustScale = 1.25f;
		}
		for (float i = 0f; i < 3f; i += 1f)
		{
			if (((ModProjectile)this).Projectile.timeLeft > 15 && Utils.NextBool(Main.rand, 3))
			{
				Vector2 offset = Utils.RotatedBy(Vector2.UnitY, (double)(i * ((float)Math.PI * 2f) / 3f + timeRatio), default(Vector2)) * 10f;
				Vector2 dustPosition = ((Entity)((ModProjectile)this).Projectile).Center + offset;
				int dustIndex = Dust.NewDust(dustPosition, 0, 0, Utils.NextBool(Main.rand, 3) ? 180 : 172, 0f, -2f, 0, default(Color), 1f);
				Dust obj = Main.dust[dustIndex];
				obj.position = dustPosition;
				obj.velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).Center + new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f)) - dustPosition);
				obj.noGravity = true;
				obj.scale = dustScale;
				obj.fadeIn = 0.2f;
				obj.alpha = 225;
			}
		}
		if (TargetIndex >= 0 && ((Entity)Main.npc[TargetIndex]).active)
		{
			NPC target = Main.npc[TargetIndex];
			if (Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)target).Center) > 1f)
			{
				Vector2 direction = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)target).Center);
				if (!Utils.HasNaNs(direction))
				{
					float newSpeed = MathHelper.Clamp(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() + 0.5f, 0f, 20f);
					Vector2 desiredVelocity = direction * newSpeed;
					((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 2f + desiredVelocity) / 3f;
				}
			}
			return;
		}
		if (TargetIndex >= 0 && !Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, ((Entity)Main.npc[TargetIndex]).Center, 0, 0))
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.timeLeft--;
		}
		if (TargetIndex == -1 && ((ModProjectile)this).Projectile.timeLeft > 5)
		{
			((ModProjectile)this).Projectile.timeLeft = 5;
		}
		else if (TargetIndex == -2 && ((ModProjectile)this).Projectile.timeLeft > 240)
		{
			((ModProjectile)this).Projectile.timeLeft = 240;
		}
		if (TargetIndex >= 0)
		{
			Timer = 0;
			TargetIndex = -1;
			SearchTarget();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (!((float)TargetIndex >= 0f))
		{
			return;
		}
		((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
		((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 100);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
		((ModProjectile)this).Projectile.Damage();
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 30; i++)
		{
			int dustIndex = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, Utils.NextBool(Main.rand, 3) ? 180 : 172, 0f, 0f, 0, default(Color), 2f + Utils.NextFloat(Main.rand) * 0.5f);
			Dust dust = Main.dust[dustIndex];
			dust.noGravity = true;
			if (i < 15)
			{
				float angle = ((float)i + 1f) / 15f * ((float)Math.PI * 2f);
				dust.fadeIn = 1.5f + Utils.NextFloat(Main.rand) * 0.5f;
				dust.position = ((Entity)((ModProjectile)this).Projectile).Center;
				dust.velocity = Utils.RotatedBy(Vector2.UnitY, (double)angle, default(Vector2)) * (5f + Utils.NextFloat(Main.rand) * 1.5f);
			}
			else
			{
				dust.position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedByRandom(Vector2.UnitY, 3.1415927410125732) * Utils.NextFloat(Main.rand) * (float)((Entity)((ModProjectile)this).Projectile).width / 3f;
				dust.fadeIn = 0.5f + Utils.NextFloat(Main.rand) * 0.5f;
				dust.velocity *= 2f;
			}
		}
	}
}
