using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class MartyrChalicePro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Player healedTarget = Main.player[(int)((ModProjectile)this).Projectile.ai[1]];
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)healedTarget).Center;
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
			{
				healedTarget.SetImmune((short)(MartyrChalice.InvulSeconds * 60), 0, noBlink: false, 127, "", default(Color), dramatic: false, dot: false, request: true);
			}
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)healedTarget).position, ((Entity)healedTarget).width, ((Entity)healedTarget).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		((ModProjectile)this).Projectile.ThoriumHeal((int)((ModProjectile)this).Projectile.ai[0], 30f, onHealEffects: true, bonusHealing: true, null, null, ((Entity)healedTarget).whoAmI);
	}
}
