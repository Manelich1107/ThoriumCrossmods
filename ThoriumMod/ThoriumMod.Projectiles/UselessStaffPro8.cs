using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class UselessStaffPro8 : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 50;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 8;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		return Lighting.GetColor((int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f), (int)((((Entity)((ModProjectile)this).Projectile).Center.Y - 90f) / 16f)) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.rotation = 0f;
		if (((ModProjectile)this).Projectile.alpha > (int)((ModProjectile)this).Projectile.ai[1])
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 8;
		}
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.25f;
	}
}
