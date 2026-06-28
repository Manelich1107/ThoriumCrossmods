using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LilCherubsWandPro : ShoulderGuardianProBase
{
	public override int FrameSpeed => 4;

	public override Vector3 LightColor => new Vector3(0.35f, 0.35f, 0.1f);

	public override void SafeSetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 34;
	}

	public override void CheckActive(Player player)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionLilCherubsWand = false;
		}
		if (modPlayer.minionLilCherubsWand)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SafeAI(Player player)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		int interval = (int)(90f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		((ModProjectile)this).Projectile.ai[1] = -interval;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && target != player && target.statLife < target.statLifeMax2 && ((Entity)player).DistanceSQ(((Entity)target).Center) < 455625f && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
			{
				Vector2 vector = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)target).Center);
				float speed = 15f;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, vector * speed, ModContent.ProjectileType<LilCherubsWandPro2>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
