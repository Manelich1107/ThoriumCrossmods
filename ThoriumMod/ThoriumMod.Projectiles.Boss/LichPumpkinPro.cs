using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Boss;

public class LichPumpkinPro : ModProjectile
{
	public bool rotateSwap;

	public int frameCheck;

	public int pumpkinTimeLeft;

	public const int GlowFrameCount = 4;

	public int glowFrameCounter;

	public int glowFrame;

	public float glowRotation;

	public Vector2 rotVec = new Vector2(0f, 180f);

	public float rot;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Back", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 4, 0, glowFrame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector(27f, 26f);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.2f * ((ModProjectile)this).Projectile.Opacity, glowRotation, drawOrigin, 1.25f, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 0) * 0.6f * ((ModProjectile)this).Projectile.Opacity, 0f - glowRotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 200) * 1f;
	}

	public override void AI()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		int index = (int)((ModProjectile)this).Projectile.ai[1];
		if (index < 0 || index >= Main.maxNPCs)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		NPC npc = Main.npc[index];
		pumpkinTimeLeft++;
		if (((Entity)npc).whoAmI < 0 || !((Entity)npc).active || (float)pumpkinTimeLeft > 120f + ((ModProjectile)this).Projectile.ai[0] * 30f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		rot += 0.05f;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)npc).Center + Utils.RotatedBy(rotVec, (double)(rot + ((ModProjectile)this).Projectile.ai[0] * ((float)Math.PI / 4f)), default(Vector2));
		glowRotation += 0.05f;
		glowFrameCounter++;
		if (glowFrameCounter > 10)
		{
			glowFrameCounter = 0;
			glowFrame++;
			if (glowFrame >= 4)
			{
				glowFrame = 0;
			}
		}
		float flux = 0f;
		if (((ModProjectile)this).Projectile.rotation > 0.1f || ((ModProjectile)this).Projectile.rotation < -0.1f)
		{
			flux = 0.001f * (1f - Math.Abs(((ModProjectile)this).Projectile.rotation));
		}
		if (!rotateSwap)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.01f - flux;
			if (((ModProjectile)this).Projectile.rotation > 0.2f)
			{
				rotateSwap = true;
			}
		}
		else
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation -= 0.01f - flux;
			if (((ModProjectile)this).Projectile.rotation < -0.2f)
			{
				rotateSwap = false;
			}
		}
		if (frameCheck == 0)
		{
			frameCheck = 1 + Main.rand.Next(3);
			((ModProjectile)this).Projectile.frame = 2 * (frameCheck - 1);
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 8)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 2 + 2 * (frameCheck - 1))
		{
			((ModProjectile)this).Projectile.frame = 2 * (frameCheck - 1);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			int index = -1;
			float maxDistSQ = 9000000f;
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (((Entity)player).active && !player.dead)
				{
					float distSQ = ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center);
					if (distSQ < maxDistSQ)
					{
						maxDistSQ = distSQ;
						index = i;
					}
				}
			}
			if (index != -1)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				Vector2 vector = ((Entity)Main.player[index]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float speed = 11f;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, vector, ModContent.ProjectileType<LichPumpkinPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item42, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 87, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.25f).noGravity = true;
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 20, 20, 174, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1.25f).noGravity = true;
		}
	}
}
