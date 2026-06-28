using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class AquamarineWineGlassPro : BardProjectile
{
	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = 14;
		((ModProjectile)this).Projectile.alpha = 30;
		((ModProjectile)this).Projectile.light = 0.15f;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).AIType = 24;
		fadeOutTime = 30;
		fadeOutSpeed = 4;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle shatter = SoundID.Shatter;
		((SoundStyle)(ref shatter)).Volume = 0.8f;
		((SoundStyle)(ref shatter)).MaxInstances = 0;
		SoundEngine.PlaySound(ref shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 5), 0, default(Color), 1f).noGravity = true;
		}
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			int type = ModContent.ProjectileType<AquamarineWineGlassPro2>();
			int damage = ((ModProjectile)this).Projectile.damage;
			float knockBack = ((ModProjectile)this).Projectile.knockBack;
			for (int i = 0; i < 5; i++)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, new Vector2((float)Main.rand.Next(-5, 6), (float)Main.rand.Next(-5, 6)), type, damage, knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
