using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class DrumMalletPro2 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 52;
		((Entity)((ModProjectile)this).Projectile).height = 60;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 10;
	}

	public override void AI()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int xOffset = ((((Entity)player).direction > 0) ? (-34) : 34);
		((Entity)((ModProjectile)this).Projectile).position = new Vector2(((Entity)player).Center.X - (float)xOffset - 23f, ((Entity)player).Center.Y - 30f);
	}
}
