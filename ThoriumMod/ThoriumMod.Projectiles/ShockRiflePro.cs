using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ShockRiflePro : ThoriumProjectile
{
	public bool pulseValue1;

	public float pulseValue2;

	public float hitState;

	public float Timer
	{
		get
		{
			return hitState;
		}
		set
		{
			hitState = value;
		}
	}

	public int StuckState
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

	public int TargetIndex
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

	public float AmpCount
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 25;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 3;
		((ModProjectile)this).DrawOffsetX = -9;
		((ModProjectile)this).DrawOriginOffsetX = 4f;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.75f;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		StuckState = 1;
		TargetIndex = ((Entity)target).whoAmI;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.friendly = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		if (StuckState == 0)
		{
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)((texture2D.Width - ((Entity)((ModProjectile)this).Projectile).width) / 2 + ((Entity)((ModProjectile)this).Projectile).width / 2) + ((ModProjectile)this).DrawOriginOffsetX, (float)(((Entity)((ModProjectile)this).Projectile).height / 2));
			lightColor *= Math.Min(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() / 3f, 1f);
			for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2((float)((ModProjectile)this).DrawOffsetX, ((ModProjectile)this).Projectile.gfxOffY);
				Color color = ((ModProjectile)this).Projectile.GetAlpha(new Color(255, 255, 255, 0) * 0.25f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		else
		{
			Main.EntitySpriteDraw(texture2D, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, Color.White * 0.25f, ((ModProjectile)this).Projectile.rotation, new Vector2(14f, 7f), 1.1f + pulseValue2, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		bool killProj = false;
		if (StuckState == 0)
		{
			if (((ModProjectile)this).Projectile.timeLeft < 176)
			{
				float addAmplitude = 0.05f;
				float cicleDiv = 24f;
				float waveStep = (float)Math.PI * 2f / cicleDiv;
				float amplitude = 6f + AmpCount;
				float time = Timer * waveStep;
				if (Timer == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
				{
					time += (float)Math.PI;
				}
				float curHeight = HeightMult(time) * amplitude;
				float realSpeed;
				float realRot;
				if (Timer == 0f)
				{
					realSpeed = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
					realRot = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
					if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f)
					{
						Timer += cicleDiv / 2f;
					}
				}
				else
				{
					float heightDiff = curHeight - HeightMult(time - waveStep) * (amplitude - addAmplitude);
					realSpeed = (float)Math.Sqrt(((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).LengthSquared() - heightDiff * heightDiff);
					realRot = Utils.ToRotation(Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, (double)(0f - Utils.ToRotation(new Vector2(realSpeed, heightDiff))), default(Vector2)));
				}
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.RotatedBy(new Vector2(Math.Min(realSpeed * 1.025f, 5f), HeightMult(time + waveStep) * (amplitude + addAmplitude) - curHeight), (double)realRot, default(Vector2));
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 4f;
				Timer++;
				AmpCount += addAmplitude;
			}
			else
			{
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 0.785f;
			}
		}
		else if (StuckState == 1)
		{
			if (!pulseValue1)
			{
				pulseValue2 += 0.005f;
				if ((double)pulseValue2 >= 0.2)
				{
					pulseValue1 = true;
				}
			}
			else if (pulseValue1)
			{
				pulseValue2 -= 0.005f;
				if (pulseValue2 <= 0f)
				{
					pulseValue1 = false;
				}
			}
			((ModProjectile)this).Projectile.extraUpdates = 0;
			((ModProjectile)this).Projectile.frame = 1;
			((ModProjectile)this).Projectile.rotation = 0f;
			((ModProjectile)this).Projectile.ignoreWater = true;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			int projTargetIndex = TargetIndex;
			if (((ModProjectile)this).Projectile.localAI[0] >= 300f)
			{
				killProj = true;
			}
			if (projTargetIndex < 0 || projTargetIndex >= 200)
			{
				killProj = true;
			}
			else
			{
				NPC npc = Main.npc[projTargetIndex];
				if (npc != null && ((Entity)npc).active && !npc.dontTakeDamage)
				{
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
					((ModProjectile)this).Projectile.gfxOffY = npc.gfxOffY;
				}
				else
				{
					killProj = true;
				}
			}
		}
		else if (StuckState == 2)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, 0f, 0f, ModContent.ProjectileType<ShockRiflePro3>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.25f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				killProj = true;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 1f;
			if (((ModProjectile)this).Projectile.localAI[0] >= 60f)
			{
				killProj = true;
			}
		}
		if (killProj)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		static float HeightMult(float counter)
		{
			float sinCounter = (counter + (float)Math.PI / 2f) % ((float)Math.PI * 2f) / (float)Math.PI;
			return ((sinCounter < 1f) ? (sinCounter - 0.5f) : (0.5f - (sinCounter - 1f))) * 2f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (StuckState == 2)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit43, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.2f, 100, default(Color), 1.25f).noGravity = true;
		}
	}
}
