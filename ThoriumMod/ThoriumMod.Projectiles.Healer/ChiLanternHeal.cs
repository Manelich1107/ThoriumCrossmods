using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class ChiLanternHeal : ModProjectile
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
		((ModProjectile)this).Projectile.ThoriumHeal(3, 20f, onHealEffects: true, bonusHealing: true, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < 10; i++)
			{
				int num = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 107, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num].noGravity = true;
				Dust obj = Main.dust[num];
				obj.velocity *= 0.75f;
				int num2 = Main.rand.Next(-50, 51);
				int num3 = Main.rand.Next(-50, 51);
				Main.dust[num].position.X += num2;
				Main.dust[num].position.Y += num3;
				Main.dust[num].velocity.X = (0f - (float)num2) * 0.06f;
				Main.dust[num].velocity.Y = (0f - (float)num3) * 0.06f;
			}
		});
	}
}
