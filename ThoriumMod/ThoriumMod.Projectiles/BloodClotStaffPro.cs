using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class BloodClotStaffPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).AIType = 14;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		int heal = damageDone / 20;
		((ModProjectile)this).Projectile.timeLeft = 4;
		if (heal > 0 && Utils.NextBool(Main.rand, 3) && target.IsHostile())
		{
			Player obj = Main.player[((ModProjectile)this).Projectile.owner];
			obj.HealLife(heal);
			obj.AddBuff(ModContent.BuffType<LifeTransfusion>(), 300, false, false);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		((ModProjectile)this).Projectile.timeLeft = 4;
		return true;
	}

	public override void AI()
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft <= 3)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
				((ModProjectile)this).Projectile.tileCollide = false;
				((ModProjectile)this).Projectile.alpha = 255;
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
				((Entity)((ModProjectile)this).Projectile).width = 100;
				((Entity)((ModProjectile)this).Projectile).height = 100;
				((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
				((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			}
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] > 5f)
		{
			for (int num754 = 0; num754 < 8; num754++)
			{
				Vector2 vector71 = Vector2.UnitX * -8f;
				vector71 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num754 * (float)Math.PI / 4f), default(Vector2)) * new Vector2(4f, 8f);
				vector71 = Utils.RotatedBy(vector71, (double)(((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f), default(Vector2));
				int num755 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 5, 0f, 0f, 150, default(Color), 1.25f);
				Main.dust[num755].noGravity = true;
				Main.dust[num755].position = ((Entity)((ModProjectile)this).Projectile).Center + vector71;
				Main.dust[num755].velocity = ((Entity)((ModProjectile)this).Projectile).velocity * 0f;
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 40; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 16, 16, 5, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 1.75f);
			Main.dust[dust].noGravity = true;
			Main.dust[dust].noLight = true;
		}
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
	}
}
