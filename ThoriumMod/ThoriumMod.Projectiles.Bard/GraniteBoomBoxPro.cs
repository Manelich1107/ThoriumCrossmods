using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class GraniteBoomBoxPro : BardProjectile
{
	private static float VisualTimerSpeedCap = 1.75f;

	private static float VisualTimerSpeedReduction = 1f / 30f;

	private float VisualTimer;

	private float VisualTimerSpeed = 1f;

	public ref float AttackTimer => ref ((ModProjectile)this).Projectile.ai[0];

	public bool DoProlongForMP
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 1f : 0f);
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.timeLeft = 1200;
		fadeInTime = 30;
		fadeOutTime = 120;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		float fadeIn = ((ModProjectile)this).Projectile.Opacity;
		int count = 72;
		Vector2 offset = Vector2.UnitY * 50f;
		for (int i = 0; i < count; i++)
		{
			float commonPhaseShift = VisualTimer * ((float)Math.PI * 2f) / (float)count;
			float ratio = (float)i / (float)count;
			float rotation = (float)Math.PI * 2f * ratio;
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(offset, (double)rotation, default(Vector2)) + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			float period = 8f;
			float phaseShift = commonPhaseShift;
			float heightMod = -0.75f;
			float num = (float)Math.Sin(period * ratio * ((float)Math.PI * 2f) + phaseShift);
			float secondSinPeriod = 0.25f * period;
			float num2 = num * (float)Math.Sin(secondSinPeriod * (1f - ratio) * ((float)Math.PI * 2f) + phaseShift);
			float intensityRatio = Utils.Remap(VisualTimerSpeed, 1f, VisualTimerSpeedCap, 0f, 1f, true);
			intensityRatio *= 4f * (0.5f - Math.Abs(0.5f - ratio));
			intensityRatio *= intensityRatio;
			intensityRatio *= 0.5f;
			intensityRatio += 1f;
			int height = (int)(num2 * intensityRatio * 0.7f * heightMod * (float)texture.Height);
			Rectangle sourceRect = Utils.Frame(texture, 1, 1, 0, 0, 0, height);
			float colorPeriod = 2f;
			float colorPhaseShift = commonPhaseShift;
			Color color = Main.hslToRgb(new Vector3(0.6f + (float)Math.Sin(colorPeriod * ratio * ((float)Math.PI * 2f) + colorPhaseShift) * 0.1f, 1f, 0.6f));
			float colorPeriod2 = 0.5067085f;
			float colorPhaseShift2 = 0.4f * commonPhaseShift;
			Color color2 = Main.hslToRgb(new Vector3(0.7f + (float)Math.Sin(colorPeriod2 * ratio * ((float)Math.PI * 2f) + colorPhaseShift2) * 0.1f, 1f, 0.6f));
			color = Color.Lerp(color, color2, 0.5f) * fadeIn * 0.8f;
			float scale = fadeIn;
			Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)sourceRect, color, rotation, new Vector2(1f, 1f), scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		if (DoProlongForMP)
		{
			Prolong();
		}
	}

	public void Prolong()
	{
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			DoProlongForMP = true;
			((ModProjectile)this).Projectile.NetSync();
		}
		DoProlongForMP = false;
		((ModProjectile)this).Projectile.timeLeft = spawnedTimeLeft - fadeInTime;
		((ModProjectile)this).Projectile.Opacity = 1f;
	}

	public void SetPulseFX()
	{
		VisualTimerSpeed = VisualTimerSpeedCap;
	}

	private void HandleVisual()
	{
		VisualTimer += VisualTimerSpeed;
		if (VisualTimerSpeed > VisualTimerSpeedCap)
		{
			VisualTimerSpeed = VisualTimerSpeedCap;
		}
		if (VisualTimerSpeed > 1f)
		{
			VisualTimerSpeed -= VisualTimerSpeedReduction;
			if (VisualTimerSpeed < 1f)
			{
				VisualTimerSpeed = 1f;
			}
		}
	}

	public override void AI()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		HandleVisual();
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.1f, 0.5f, 0.7f);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		AttackTimer += 1f;
		if (!(AttackTimer >= 0f))
		{
			return;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft > fadeOutTime)
		{
			NPC target = ((ModProjectile)this).Projectile.FindNearestNPC(400f, absoluteDistance: false);
			if (target != null)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 vec = ((Entity)((ModProjectile)this).Projectile).Center;
				vec.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y;
				Vector2 vector = ((Entity)target).Center - vec;
				float speed = 5f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				Projectile.NewProjectile(source_FromThis, vec, vector * 1.15f, ModContent.ProjectileType<GraniteBoomBoxPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		AttackTimer = -20f;
	}
}
