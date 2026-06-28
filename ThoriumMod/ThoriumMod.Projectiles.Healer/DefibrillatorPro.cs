using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class DefibrillatorPro : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 45;
		((ModProjectile)this).Projectile.extraUpdates = 5;
	}

	public override void AI()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		Timer += 1f;
		if (Timer > 3f)
		{
			for (int num452 = 0; num452 < 3; num452++)
			{
				Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
				vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
				int num453 = Dust.NewDust(vector36, 1, 1, 15, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num453].noGravity = true;
				Main.dust[num453].position = vector36;
				Main.dust[num453].scale = (float)Main.rand.Next(75, 100) * 0.012f;
				Dust obj = Main.dust[num453];
				obj.velocity *= 0.2f;
			}
			for (int i = 0; i < 2; i++)
			{
				Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
				vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
				int num455 = Dust.NewDust(vector37, 1, 1, 172, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num455].noGravity = true;
				Main.dust[num455].position = vector37;
				Main.dust[num455].scale = (float)Main.rand.Next(75, 100) * 0.016f;
				Dust obj2 = Main.dust[num455];
				obj2.velocity *= 0.2f;
			}
		}
		((ModProjectile)this).Projectile.ThoriumHeal(5, 30f, onHealEffects: true, bonusHealing: true, delegate(Player player, Player target, ref int healAmount, ref int selfHealAmount)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num456 = 5 * (int)(4f - (float)target.statLife / ((float)target.statLifeMax2 * 0.25f));
			healAmount += num456;
			for (int j = 0; j < 10; j++)
			{
				int num457 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 172, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 1f);
				Main.dust[num457].noGravity = true;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		});
	}
}
