using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class ToothOfTheConsumerPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center10 = ((Entity)((ModProjectile)this).Projectile).Center;
		((ModProjectile)this).Projectile.scale = 1f - ((ModProjectile)this).Projectile.localAI[0];
		((Entity)((ModProjectile)this).Projectile).width = (int)(20f * ((ModProjectile)this).Projectile.scale);
		((Entity)((ModProjectile)this).Projectile).height = ((Entity)((ModProjectile)this).Projectile).width;
		((Entity)((ModProjectile)this).Projectile).position.X = center10.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		((Entity)((ModProjectile)this).Projectile).position.Y = center10.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		if ((double)((ModProjectile)this).Projectile.localAI[0] < 0.1)
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.01f;
		}
		else
		{
			((ModProjectile)this).Projectile.localAI[0] += 0.025f;
		}
		if (((ModProjectile)this).Projectile.localAI[0] >= 0.95f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X + ((ModProjectile)this).Projectile.ai[0] * 1.5f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + ((ModProjectile)this).Projectile.ai[1] * 1.5f;
		if (((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length() > 16f)
		{
			((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Normalize();
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 16f;
		}
		((ModProjectile)this).Projectile.ai[0] *= 1.05f;
		((ModProjectile)this).Projectile.ai[1] *= 1.05f;
		if (((ModProjectile)this).Projectile.scale < 1f)
		{
			for (int num890 = 0; (float)num890 < ((ModProjectile)this).Projectile.scale * 5f; num890++)
			{
				int num891 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 100, default(Color), 1.1f);
				Main.dust[num891].position = (Main.dust[num891].position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
				Main.dust[num891].noGravity = true;
				Dust obj = Main.dust[num891];
				obj.velocity *= 0.1f;
				Dust obj2 = Main.dust[num891];
				obj2.velocity -= ((Entity)((ModProjectile)this).Projectile).velocity * (1.3f - ((ModProjectile)this).Projectile.scale);
				Main.dust[num891].fadeIn = 100 + ((ModProjectile)this).Projectile.owner;
				Dust obj3 = Main.dust[num891];
				obj3.scale += ((ModProjectile)this).Projectile.scale * 0.5f;
			}
		}
	}
}
