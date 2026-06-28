using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class CatsEyeGreatStaffPro2 : ModProjectile
{
	public Vector2 rotVec = new Vector2(0f, 75f);

	public float rot;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.75f;
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		if (obj.TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition + Utils.RotatedBy(rotVec, (double)(rot + ((ModProjectile)this).Projectile.ai[0] * 3.14f), default(Vector2));
		}
		if (obj.channel)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.25f;
		rot += 0.1f;
		for (int k = 0; k < 3; k++)
		{
			int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 57, 0f, 0f, 100, default(Color), 1.25f);
			Dust obj2 = Main.dust[num234];
			obj2.velocity *= 0.2f;
			Main.dust[num234].noGravity = true;
		}
		for (int l = 0; l < 2; l++)
		{
			int num235 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, 0f, 0f, 100, default(Color), 0.75f);
			Dust obj3 = Main.dust[num235];
			obj3.velocity *= 0.2f;
			Main.dust[num235].noGravity = true;
		}
	}
}
