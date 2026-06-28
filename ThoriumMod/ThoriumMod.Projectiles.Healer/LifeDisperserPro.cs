using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LifeDisperserPro : ThoriumProjectile
{
	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		forwardRotation = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * 1f;
	}

	public override void AI()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetThoriumPlayer().darkAura)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0f, 0.15f);
			((ModProjectile)this).Projectile.frame = 1;
		}
		else
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.05f, 0.15f, 0f);
			((ModProjectile)this).Projectile.frame = 0;
		}
		Timer += 1f;
		if (!(Timer > 2f))
		{
			return;
		}
		if (player.GetThoriumPlayer().darkAura)
		{
			for (int num363 = 0; num363 < 2; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 255, default(Color), 1.25f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
				Main.dust[num366].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 2; i++)
			{
				float num367 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 2f * (float)i;
				float num368 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 2f * (float)i;
				int num369 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 157, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num369].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num367;
				Main.dust[num369].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num368;
				Dust obj2 = Main.dust[num369];
				obj2.velocity *= 0f;
				Main.dust[num369].noGravity = true;
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		if (target.IsHostile())
		{
			for (int k = 0; k < 255; k++)
			{
				Player other = Main.player[k];
				if (((Entity)other).active && !other.dead && other != player && other.statLife < other.statLifeMax2 && ((Entity)other).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 250000f)
				{
					Projectile.NewProjectile(source, ((Entity)other).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, (float)((Entity)other).whoAmI, 0f);
				}
			}
		}
		if (player.GetThoriumPlayer().darkAura)
		{
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 27, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 255, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 15; i++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 157, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 1.25f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 255, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 10; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 157, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1.25f);
				Main.dust[dust2].noGravity = true;
			}
		}
		return true;
	}
}
