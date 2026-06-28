using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles;

public class BoneFlayerTailPro : FlailProBase
{
	public int timer;

	public override void SafeSetStaticDefaults()
	{
		SetFlailStats(new FlailStats(15, 17f, 18f, 22f));
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 34;
		((Entity)((ModProjectile)this).Projectile).height = 34;
		((ModProjectile)this).DrawOffsetX = -8;
		((ModProjectile)this).DrawOriginOffsetY = -8;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Singed>(), 120, false);
		target.AddBuff(24, 120, false);
	}

	public override void SafeAI(Player player, bool doFastThrowDust)
	{
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (base.State == AIState.Dropping)
		{
			timer++;
			if (timer > 60)
			{
				for (int k = 0; k < 8; k++)
				{
					Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 55, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 150, default(Color), 1.25f);
					obj.noGravity = true;
					obj.noLight = true;
				}
				IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int damageReal = (int)((float)((ModProjectile)this).Projectile.damage * 0.25f * 2f);
				for (int i = 0; i < 8; i++)
				{
					Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 4f, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -2f, -1f), ModContent.ProjectileType<BoneFlayerTailPro2>(), damageReal, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
				timer = 0;
			}
		}
		if (Utils.NextBool(Main.rand, doFastThrowDust ? 1 : 3))
		{
			int DustID = Dust.NewDust(new Vector2(((Entity)((ModProjectile)this).Projectile).position.X, ((Entity)((ModProjectile)this).Projectile).position.Y), ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 55, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.25f, ((Entity)((ModProjectile)this).Projectile).velocity.Y * 0.25f, 150, default(Color), 2f);
			Main.dust[DustID].noGravity = true;
		}
	}
}
