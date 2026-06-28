using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class NirvanaLaser : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 2;
		((ModProjectile)this).Projectile.timeLeft = 100;
		((ModProjectile)this).Projectile.extraUpdates = 44;
	}

	public override void AI()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Timer += 1f;
		if (Timer > 44f)
		{
			return;
		}
		for (int num452 = 0; num452 < 4; num452++)
		{
			Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
			vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
			int num453 = Dust.NewDust(vector36, 1, 1, 87, 0f, 0f, 0, default(Color), 1f);
			Main.dust[num453].noGravity = true;
			Main.dust[num453].position = vector36;
			Dust obj = Main.dust[num453];
			obj.velocity *= 0.2f;
		}
		for (int i = 0; i < 2; i++)
		{
			Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
			vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
			int num455 = Dust.NewDust(vector37, 1, 1, 88, 0f, 0f, 0, default(Color), 0.75f);
			Main.dust[num455].noGravity = true;
			Main.dust[num455].position = vector37;
			Dust obj2 = Main.dust[num455];
			obj2.velocity *= 0.2f;
		}
		if (((ModProjectile)this).Projectile.penetrate == 2 && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int heal = 2 * Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().healBonus;
			((ModProjectile)this).Projectile.ThoriumHeal(heal, 30f, onHealEffects: true, bonusHealing: false, delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			});
		}
	}
}
