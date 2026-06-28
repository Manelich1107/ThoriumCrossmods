using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class DarkTomePro : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).AIType = 1;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		for (int num363 = 0; num363 < 1; num363++)
		{
			float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 2.5f * (float)num363;
			float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2.5f * (float)num363;
			int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 254, 0f, 0f, 0, default(Color), 1.25f);
			Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
			Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
			Dust obj = Main.dust[num366];
			obj.velocity *= 0f;
			Main.dust[num366].noGravity = true;
		}
		for (int i = 0; i < 2; i++)
		{
			float num367 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 2.5f * (float)i;
			float num368 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2.5f * (float)i;
			int num369 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 205, 0f, 0f, 0, default(Color), 0.75f);
			Main.dust[num369].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num367;
			Main.dust[num369].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num368;
			Dust obj2 = Main.dust[num369];
			obj2.velocity *= 0f;
			Main.dust[num369].noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 254, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 5; i++)
		{
			int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 173, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.1f);
			Main.dust[dust2].noGravity = true;
		}
	}
}
