using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Glacier : ModProjectile
{
	public int offSet = 16;

	public override string Texture => "ThoriumMod/Empty";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().strider;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				4,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override void AI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).direction = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X > 0f);
		if (Collision.SolidCollision(new Vector2(((Entity)((ModProjectile)this).Projectile).BottomLeft.X, ((Entity)((ModProjectile)this).Projectile).BottomLeft.Y - 6f), ((Entity)((ModProjectile)this).Projectile).width, 1, true))
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = -8f;
		}
		else if (Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).BottomLeft, ((Entity)((ModProjectile)this).Projectile).width, 1, true))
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
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Bottom.Y - 34f + (float)offSet, ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.01f, 0f, ModContent.ProjectileType<Glacier2>(), ((ModProjectile)this).Projectile.damage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 1f, 0f);
			}
			((ModProjectile)this).Projectile.ai[1] = 0f;
			offSet -= 4;
		}
	}
}
