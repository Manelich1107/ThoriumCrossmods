using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GlacierPro : ModProjectile
{
	public int offSet = 16;

	public float scaling = 0.4f;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 45;
	}

	public override void AI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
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
		if (((ModProjectile)this).Projectile.ai[1] >= 4f)
		{
			if (offSet < 0)
			{
				offSet = 0;
			}
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Bottom.Y - 34f + (float)offSet, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.01f, 0f, ModContent.ProjectileType<GlacierPro2>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, scaling, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
			offSet -= 4;
			scaling += 0.1f;
		}
	}
}
