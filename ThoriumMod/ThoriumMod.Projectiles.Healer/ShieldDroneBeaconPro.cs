using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class ShieldDroneBeaconPro : ShoulderGuardianProBase
{
	public override int FrameSpeed => 4;

	public override Vector3 LightColor => new Vector3(0.05f, 0.35f, 0.5f);

	public override void SafeSetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
	}

	public override void SafeSetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 34;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}

	public override void CheckActive(Player player)
	{
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (player.dead)
		{
			modPlayer.minionShieldDroneBeacon = false;
		}
		if (modPlayer.minionShieldDroneBeacon)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}

	public override void SafeAI(Player player)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] >= 0f))
		{
			return;
		}
		int interval = (int)(20f / player.GetTotalAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance));
		((ModProjectile)this).Projectile.ai[1] = -interval;
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && target != player && target.GetThoriumPlayer().shieldHealth < ShieldDroneBeacon.ShieldTotal && ((Entity)player).DistanceSQ(((Entity)target).Center) < 6969600f && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
			{
				Vector2 vector = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)target).Center);
				float speed = 15f;
				vector *= speed;
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center + vector, vector, ModContent.ProjectileType<ShieldDroneLaser>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}
}
