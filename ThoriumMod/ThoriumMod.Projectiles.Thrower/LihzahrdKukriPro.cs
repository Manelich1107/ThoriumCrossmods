using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class LihzahrdKukriPro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).AIType = 14;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			float spread = 0.25f;
			float baseSpeed = (float)Math.Sqrt(((Entity)((ModProjectile)this).Projectile).velocity.X * ((Entity)((ModProjectile)this).Projectile).velocity.X + ((Entity)((ModProjectile)this).Projectile).velocity.Y * ((Entity)((ModProjectile)this).Projectile).velocity.Y);
			double num = Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y);
			double randomAngle1 = num - (double)(0.16f * spread);
			double randomAngle2 = num + (double)(0.16f * spread);
			int type = ModContent.ProjectileType<LihzahrdKukriPro2>();
			float knockBack = ((ModProjectile)this).Projectile.knockBack / 2f;
			int damage = (int)((double)((ModProjectile)this).Projectile.damage * 0.8);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, baseSpeed * 1.5f * (float)Math.Sin(randomAngle1), baseSpeed * 1.5f * (float)Math.Cos(randomAngle1), type, damage, knockBack, ((ModProjectile)this).Projectile.owner, 6f, 0f, 0f);
			Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, baseSpeed * 1.5f * (float)Math.Sin(randomAngle2), baseSpeed * 1.5f * (float)Math.Cos(randomAngle2), type, damage, knockBack, ((ModProjectile)this).Projectile.owner, 6f, 0f, 0f);
		}
		for (int k = 0; k < 12; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 75, default(Color), 1f);
			Main.dust[dust].noGravity = true;
		}
	}
}
