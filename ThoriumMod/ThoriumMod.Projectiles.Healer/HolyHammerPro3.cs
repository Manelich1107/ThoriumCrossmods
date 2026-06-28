using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class HolyHammerPro3 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).AIType = 14;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.ThoriumHeal(0, 30f, onHealEffects: true, bonusHealing: false, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			healAmount = Math.Min(4, player.GetThoriumPlayer().healBonus);
			for (int i = 0; i < 10; i++)
			{
				int num = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1.2f);
				Main.dust[num].noGravity = true;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		});
	}
}
