using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class IridescentPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).AIType = 14;
	}

	public override void AI()
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		((ModProjectile)this).Projectile.frame = (thoriumPlayer.darkAura ? 1 : 0);
		if (thoriumPlayer.darkAura)
		{
			for (int num363 = 0; num363 < 3; num363++)
			{
				float num364 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)num363;
				float num365 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)num363;
				int num366 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, 0f, 0f, 255, default(Color), 1.5f);
				Main.dust[num366].position.X = ((Entity)((ModProjectile)this).Projectile).Center.X - num364;
				Main.dust[num366].position.Y = ((Entity)((ModProjectile)this).Projectile).Center.Y - num365;
				Dust obj = Main.dust[num366];
				obj.velocity *= 0f;
				Main.dust[num366].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 3; i++)
			{
				float num367 = ((Entity)((ModProjectile)this).Projectile).velocity.X / 3f * (float)i;
				float num368 = ((Entity)((ModProjectile)this).Projectile).velocity.Y / 3f * (float)i;
				int num369 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, 0f, 0f, 255, default(Color), 1.25f);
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
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!target.IsHostile())
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		for (int k = 0; k < 255; k++)
		{
			Player other = Main.player[k];
			if (((Entity)other).active && !other.dead && other != player && other.statLife < other.statLifeMax2 && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)other).Center) < 250000f)
			{
				Projectile.NewProjectile(source, ((Entity)other).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, (float)((Entity)other).whoAmI, 0f);
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().darkAura)
		{
			for (int k = 0; k < 15; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 27, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 255, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
		else
		{
			for (int i = 0; i < 8; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 15, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 255, default(Color), 1.25f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}
}
