using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Minions;

public class RudeWandPro : ModProjectile
{
	public bool hoverDown = true;

	public int hoverAmount;

	public bool pulseShift;

	public float pulseAmount;

	public bool pulseShift2;

	public float pulseAmount2;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 56;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * pulseAmount * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value);
		Projectile projectile = ((ModProjectile)this).Projectile;
		Color color = lightColor * 0.25f * ((ModProjectile)this).Projectile.Opacity;
		float scaleOffset = 0.1f + pulseAmount2;
		ProjectileExtras.DrawLikeVanilla(projectile, color, null, default(Vector2), null, default(Vector2), 0f, scaleOffset);
	}

	public override void AI()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		int shootProj = ModContent.ProjectileType<RudeWandPro1>();
		int timer = 90;
		int dustType = 88;
		float speed = 0f;
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.15f, 0.35f);
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.25f, 0.15f);
			shootProj = ModContent.ProjectileType<RudeWandPro2>();
			timer = 30;
			speed = 2f;
			dustType = 87;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.25f, 0.15f, 0.3f);
			shootProj = ModContent.ProjectileType<RudeWandPro3>();
			timer = 60;
			speed = 8f;
			dustType = 86;
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 3f)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.3f, 0.15f, 0.15f);
			shootProj = ModContent.ProjectileType<RudeWandPro5>();
			timer = 60;
			speed = 12f;
			dustType = 90;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		float maxDistSQ = 250000f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)npc).Center);
				if (distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > (float)timer)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				Vector2 vector = ((Entity)Main.npc[index]).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				for (int u = 0; u < 10; u++)
				{
					int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 20, 20, dustType, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.35f);
					Main.dust[dust].noGravity = true;
				}
				if (((ModProjectile)this).Projectile.ai[0] == 0f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, shootProj, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack * 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					float num102 = 75f;
					for (int j = 0; (float)j < num102; j++)
					{
						Vector2 vector12 = Vector2.UnitX * 0f;
						vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(10f, 10f);
						vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
						int num104 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 88, 0f, 0f, 0, default(Color), 1.5f);
						Main.dust[num104].noGravity = true;
						Main.dust[num104].position = ((Entity)((ModProjectile)this).Projectile).Center + vector12;
						Main.dust[num104].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 10f;
					}
				}
				else if (((ModProjectile)this).Projectile.ai[0] == 1f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector, shootProj, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				else if (((ModProjectile)this).Projectile.ai[0] == 2f)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector, shootProj, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				else if (((ModProjectile)this).Projectile.ai[0] == 3f)
				{
					SoundEngine.PlaySound(ref SoundID.Item72, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					float numberProjectiles = 3f;
					float rotation = MathHelper.ToRadians(5f);
					for (int k = 0; (float)k < numberProjectiles; k++)
					{
						Vector2 perturbedSpeed = Utils.RotatedBy(vector, (double)MathHelper.Lerp(0f - rotation, rotation, (float)k / (numberProjectiles - 1f)), default(Vector2)) * 0.75f;
						Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, perturbedSpeed, shootProj, ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
					}
				}
			}
		}
		if (pulseShift)
		{
			pulseAmount += 0.005f;
			if (pulseAmount > 0.35f)
			{
				pulseAmount = 0.35f;
				pulseShift = false;
			}
		}
		else
		{
			pulseAmount -= 0.005f;
			if (pulseAmount <= 0f)
			{
				pulseAmount = 0f;
				pulseShift = true;
			}
		}
		if (!pulseShift2)
		{
			pulseAmount2 += 0.005f;
			if ((double)pulseAmount2 >= 0.2)
			{
				pulseShift2 = true;
			}
		}
		else if (pulseShift2)
		{
			pulseAmount2 -= 0.005f;
			if (pulseAmount2 <= 0f)
			{
				pulseShift2 = false;
			}
		}
		if (hoverDown)
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y += 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = false;
				hoverAmount = 0;
			}
		}
		else
		{
			hoverAmount++;
			if (hoverAmount % 15 == 0)
			{
				((Entity)((ModProjectile)this).Projectile).position.Y -= 1f;
			}
			if (hoverAmount > 90)
			{
				hoverDown = true;
				hoverAmount = 0;
			}
		}
	}
}
