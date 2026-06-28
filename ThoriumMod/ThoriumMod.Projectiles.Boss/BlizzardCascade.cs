using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Boss;

public class BlizzardCascade : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 160;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.coldDamage = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		Vector2 bottomLeft = ((Entity)((ModProjectile)this).Projectile).BottomLeft;
		if (MiscHelper.IsOnStandableGround(in bottomLeft.X, ((Entity)((ModProjectile)this).Projectile).BottomLeft.Y - 6f, ((Entity)((ModProjectile)this).Projectile).width))
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -8f;
		}
		else if (((Entity)(object)((ModProjectile)this).Projectile).IsOnStandableGround())
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 15f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)((Entity)((ModProjectile)this).Projectile).direction * 0.1f, -0.5f, ModContent.ProjectileType<BlizzardBoom>(), ((ModProjectile)this).Projectile.damage, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = -10f;
		}
	}
}
