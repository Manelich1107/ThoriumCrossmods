using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class ToxicSharkron : BardProjectile
{
	private const float PhaseOneEnd = 40f;

	private const float PhaseTwoDie = 200f;

	private const float PhaseTwoFall = 150f;

	private const float MaxSpeed = 16f;

	private const float InitialSpeed = 10.72f;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override string Texture => "CalamityMod/NPCs/OldDuke/SulphurousSharkron";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 1;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.scale = 0.8f;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0603: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.alpha -= 15;
		if (((ModProjectile)this).Projectile.alpha < 0)
		{
			((ModProjectile)this).Projectile.alpha = 0;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((!(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)) ? 1 : (-1));
		((ModProjectile)this).Projectile.rotation = (float)Math.Atan2((((ModProjectile)this).Projectile.spriteDirection == 1) ? ((Entity)((ModProjectile)this).Projectile).velocity.Y : (0f - ((Entity)((ModProjectile)this).Projectile).velocity.Y), (((ModProjectile)this).Projectile.spriteDirection == 1) ? ((Entity)((ModProjectile)this).Projectile).velocity.X : (0f - ((Entity)((ModProjectile)this).Projectile).velocity.X));
		int targetIndex = (int)((ModProjectile)this).Projectile.ai[2];
		NPC target = ((targetIndex >= 0 && targetIndex < Main.maxNPCs && ((Entity)Main.npc[targetIndex]).active && !Main.npc[targetIndex].friendly) ? Main.npc[targetIndex] : null);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (((ModProjectile)this).Projectile.ai[1] == 0f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity = ((target != null) ? (Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 10.72f) : (Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitY) * 10.72f));
				SoundEngine.PlaySound(ref SoundID.NPCDeath19, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 20f && target != null)
			{
				float speed = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				Vector2 dir = Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center);
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Lerp(((Entity)((ModProjectile)this).Projectile).velocity, dir * Math.Max(speed, 16f), 0.04f);
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 40f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
				((ModProjectile)this).Projectile.ai[1] = 0f;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.tileCollide = true;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (target != null)
			{
				float speed2 = ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
				Vector2 dir2 = Vector2.Normalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center);
				float inertia = 22f;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + dir2 * Math.Max(speed2, 16f)) / inertia;
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitY) * Math.Max(speed2, 16f);
			}
			else
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.15f;
				if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 16f)
				{
					((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
				}
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 150f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.3f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 200f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile other = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)other).active && other.type == ((ModProjectile)this).Type && Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)other).Center) < 80f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X += ((((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)other).Center.X) ? (-0.5f) : 0.5f);
				((Entity)((ModProjectile)this).Projectile).velocity.Y += ((((Entity)((ModProjectile)this).Projectile).Center.Y < ((Entity)other).Center.Y) ? (-0.5f) : 0.5f);
			}
		}
		if (Utils.NextBool(Main.rand))
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.3f + Utils.NextVector2Circular(Main.rand, 1f, 1f)), 0, new Color(55, 195, 0), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.7f, 0.2f);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 16; i++)
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)Utils.NextVector2Circular(Main.rand, 8f, 8f), 0, new Color(55, 195, 0), Utils.NextFloat(Main.rand, 1f, 2f));
			d.noGravity = true;
		}
		for (int j = 0; j < 10; j++)
		{
			Dust blood = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 100, default(Color), 1.5f);
			blood.velocity *= 3f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle nPCDeath = SoundID.NPCDeath12;
		((SoundStyle)(ref nPCDeath)).Volume = 0.5f;
		SoundEngine.PlaySound(ref nPCDeath, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 4; i++)
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)Utils.NextVector2Circular(Main.rand, 6f, 6f), 0, new Color(55, 195, 0), Utils.NextFloat(Main.rand, 0.8f, 1.5f));
			d.noGravity = true;
		}
		for (int j = 0; j < 8; j++)
		{
			Dust blood = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, 0f, 0f, 100, default(Color), 1.2f);
			blood.velocity.Y *= 4f;
			blood.velocity.X *= 2f;
		}
		if (Main.netMode != 1)
		{
			int spawnRadius = ((Entity)((ModProjectile)this).Projectile).width / 2;
			for (int k = 0; k < 2; k++)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-spawnRadius, spawnRadius), ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-12, -6), ModContent.ProjectileType<ToxicSharkronGore>(), ((ModProjectile)this).Projectile.damage / 3, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		SpriteEffects spriteEffects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != -1);
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		int frameCount = Main.projFrames[((ModProjectile)this).Type];
		int frameHeight = texture.Height / frameCount;
		Rectangle frameRect = default(Rectangle);
		((Rectangle)(ref frameRect))._002Ector(0, ((ModProjectile)this).Projectile.frame * frameHeight, texture.Width, frameHeight);
		Vector2 halfSize = Utils.Size(frameRect) / 2f;
		int afterimageAmt = 10;
		if (CalamityClientConfig.Instance.Afterimages)
		{
			for (int i = 1; i < afterimageAmt; i += 2)
			{
				if (!(((ModProjectile)this).Projectile.oldPos[i] == Vector2.Zero))
				{
					Color afterimageColor = Color.Lerp(lightColor, Color.Lime, 0.5f);
					afterimageColor = ((ModProjectile)this).Projectile.GetAlpha(afterimageColor);
					afterimageColor *= (float)(afterimageAmt - i) / 15f;
					((Color)(ref afterimageColor)).A = 0;
					Vector2 afterimagePos = ((ModProjectile)this).Projectile.oldPos[i] + new Vector2((float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) / 2f - Main.screenPosition;
					spriteBatch.Draw(texture, afterimagePos, (Rectangle?)frameRect, afterimageColor, ((ModProjectile)this).Projectile.rotation, halfSize, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
				}
			}
		}
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		spriteBatch.Draw(texture, drawPos, (Rectangle?)frameRect, ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, halfSize, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}
}
