using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class TorpedoPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).AIType = 14;
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		int num234 = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 31, 0f, 0f, 100, default(Color), 1f);
		Dust obj = Main.dust[num234];
		obj.scale *= 1.25f + (float)Main.rand.Next(10) * 0.1f;
		Dust obj2 = Main.dust[num234];
		obj2.velocity *= 0.2f;
		Main.dust[num234].noGravity = true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.05f, ModContent.ProjectileType<TorpedoPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.5f), 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 3)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
