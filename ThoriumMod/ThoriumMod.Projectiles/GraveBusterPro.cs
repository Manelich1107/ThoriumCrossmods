using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GraveBusterPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 40;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void AI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		Vector2 bottomLeft = ((Entity)((ModProjectile)this).Projectile).BottomLeft;
		if (MiscHelper.IsOnStandableGround(in bottomLeft.X, ((Entity)((ModProjectile)this).Projectile).BottomLeft.Y - 8f, ((Entity)((ModProjectile)this).Projectile).width))
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -8f;
		}
		else if (((Entity)(object)((ModProjectile)this).Projectile).IsOnStandableGround())
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 8f;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (((ModProjectile)this).Projectile.ai[1] >= 0f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Bottom.Y - 30f, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.01f, 8f, ModContent.ProjectileType<GraveBusterPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = -6f;
		}
	}
}
