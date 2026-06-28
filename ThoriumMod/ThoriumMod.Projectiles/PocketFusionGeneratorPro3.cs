using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class PocketFusionGeneratorPro3 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 30;
		((ModProjectile)this).Projectile.extraUpdates = 2;
	}

	public override void AI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft >= 28)
		{
			return;
		}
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
			for (int num890 = 0; (float)num890 < ((ModProjectile)this).Projectile.scale * 4f; num890++)
			{
				int num891 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 174, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 100, default(Color), 1f);
				Main.dust[num891].position = (Main.dust[num891].position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
				Main.dust[num891].noGravity = true;
				Dust obj = Main.dust[num891];
				obj.velocity *= 0.1f;
				Dust obj2 = Main.dust[num891];
				obj2.velocity -= ((Entity)((ModProjectile)this).Projectile).velocity * (1.3f - ((ModProjectile)this).Projectile.scale);
				Main.dust[num891].fadeIn = 100 + ((ModProjectile)this).Projectile.owner;
				Dust obj3 = Main.dust[num891];
				obj3.scale += ((ModProjectile)this).Projectile.scale * 0.35f;
			}
		}
	}
}
