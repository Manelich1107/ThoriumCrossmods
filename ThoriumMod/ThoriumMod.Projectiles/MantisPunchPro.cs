using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class MantisPunchPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.FlailProjectileIDCache.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)((double)((Entity)((ModProjectile)this).Projectile).velocity.X * 0.001), (float)((double)((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.001), ModContent.ProjectileType<MantisPunchPro2>(), (int)((double)((ModProjectile)this).Projectile.damage * 0.75), 8f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.NetSync();
	}

	public override void AI()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		player.SetDummyItemTime(8);
		if (((ModProjectile)this).Projectile.alpha == 0)
		{
			player.ChangeDir(Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X));
			((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction;
		}
		Vector2 vector15 = default(Vector2);
		((Vector2)(ref vector15))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num167 = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - vector15.X;
		float num168 = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - vector15.Y;
		float num169 = (float)Math.Sqrt(num167 * num167 + num168 * num168);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (num169 > 500f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 5f)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 8f)
			{
				((ModProjectile)this).Projectile.ai[1] = 8f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 10f)
			{
				((ModProjectile)this).Projectile.ai[1] = 15f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.3f;
			}
			((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f);
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(num168, num167) - 1.57f;
			if (num169 < 50f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			num169 = 20f / num169;
			num167 *= num169;
			num168 *= num169;
			((Entity)((ModProjectile)this).Projectile).velocity.X = num167 * 1.35f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = num168 * 1.35f;
			((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.ai[0] != 1f && ((ModProjectile)this).Projectile.frameCounter >= 3)
		{
			float num170 = 30f;
			for (int i = 0; (float)i < num170; i++)
			{
				Vector2 vector16 = Vector2.UnitX * 0f;
				vector16 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num170)), default(Vector2)) * new Vector2(6f, 16f);
				vector16 = Utils.RotatedBy(vector16, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				int num171 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 229, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num171].noGravity = true;
				Main.dust[num171].position = ((Entity)((ModProjectile)this).Projectile).Center + vector16;
				Main.dust[num171].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f + Utils.SafeNormalize(vector16, Vector2.UnitY) * 0.75f;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 37, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
		}
		((ModProjectile)this).Projectile.ai[0] = 1f;
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
		return true;
	}
}
