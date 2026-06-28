using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GlassOrbPro3 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 600;
	}

	public override void AI()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			if (((ModProjectile)this).Projectile.ai[0] % 8f == 0f)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-40, 40), ((Entity)((ModProjectile)this).Projectile).Center.Y - 750f, (float)Main.rand.Next(-3, 3), 13f, ModContent.ProjectileType<GlassStormPro1>(), (int)((float)((ModProjectile)this).Projectile.damage * 0.75f), 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (((ModProjectile)this).Projectile.ai[0] % 20f == 0f)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-40, 40), ((Entity)((ModProjectile)this).Projectile).Center.Y - 750f, (float)Main.rand.Next(-3, 3), 10f, ModContent.ProjectileType<GlassStormPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.25f), 3f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			if (((ModProjectile)this).Projectile.ai[0] % 60f == 0f)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-40, 40), ((Entity)((ModProjectile)this).Projectile).Center.Y - 750f, (float)Main.rand.Next(-3, 3), 8f, ModContent.ProjectileType<GlassStormPro4>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.5f), 6f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
