using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class SunrayStaffPro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 45;
		((ModProjectile)this).Projectile.extraUpdates = 5;
	}

	public override void AI()
	{
		((ModProjectile)this).Projectile.ThoriumHeal(15, 30f, onHealEffects: true, bonusHealing: true, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			target.AddBuff(ModContent.BuffType<Singed>(), 180, false, false);
			for (int i = 0; i < 10; i++)
			{
				int num = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 127, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1f);
				Main.dust[num].noGravity = true;
				int num2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 6, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1f);
				Main.dust[num2].noGravity = true;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		});
	}
}
