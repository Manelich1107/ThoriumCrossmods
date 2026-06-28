using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class TheBopperPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 26;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.alpha = 100;
		((ModProjectile)this).Projectile.timeLeft = 50;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
		forwardRotation = true;
		fadeInTime = 3;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * (1f - 0.01f * (float)(((ModProjectile)this).Projectile.alpha / 2));
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 18;
		height = 18;
		return true;
	}

	public override void AI()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector9 = Utils.RandomVector2(Main.rand, -0.5f, 0.5f) * new Vector2(20f, 40f);
		vector9 = Utils.RotatedBy(vector9, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
		Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 229, 0f, 0f, 255, default(Color), 1f);
		obj.fadeIn = 1.25f;
		obj.scale = 1.25f;
		obj.velocity *= 0.25f;
		obj.position = ((Entity)((ModProjectile)this).Projectile).Center + vector9;
		obj.noGravity = true;
		obj.color = new Color(255, 255, 255, 0);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		int num276 = Main.rand.Next(15, 25);
		for (int i = 0; i < num276; i++)
		{
			int num278 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 229, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 255, new Color(255, 255, 255, 0), 1.25f);
			_ = Main.dust[num278];
			Main.dust[num278].fadeIn = 1.25f + Utils.NextFloat(Main.rand) * 0.25f;
			Main.dust[num278].noGravity = true;
			Dust obj = Main.dust[num278];
			obj.position += Main.dust[num278].velocity * 4f;
		}
	}
}
