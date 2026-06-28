using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class BuisinePro : BardProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.65f;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
		((ModProjectile)this).Projectile.spriteDirection = ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 1 : (-1));
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
			if (((ModProjectile)this).Projectile.frame >= 4)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			NPC target = ((ModProjectile)this).Projectile.FindNearestNPC(700f, absoluteDistance: false);
			if (target != null)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				float speed = 5f;
				Vector2 velocity = Utils.SafeNormalize(((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center, -Vector2.UnitY) * speed * 1.15f;
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center, velocity, ModContent.ProjectileType<BuisinePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
		for (int k = 0; k < 10; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, 10, 10, 87, (float)Main.rand.Next(-3, 4), (float)Main.rand.Next(-3, 4), 0, default(Color), 1.25f).noGravity = true;
		}
	}
}
