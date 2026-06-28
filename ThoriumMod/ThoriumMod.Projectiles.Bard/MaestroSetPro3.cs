using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Bard;

public class MaestroSetPro3 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 4;
		}
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.975f;
		if (((ModProjectile)this).Projectile.timeLeft <= 4 && ((ModProjectile)this).Projectile.ai[1] <= 0f)
		{
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.tileCollide = false;
			((Entity)((ModProjectile)this).Projectile).position = ((Entity)((ModProjectile)this).Projectile).Center;
			((Entity)((ModProjectile)this).Projectile).width = (((Entity)((ModProjectile)this).Projectile).height = 150);
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)((ModProjectile)this).Projectile).position;
			for (int k = 0; k < 30; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 91, Utils.NextFloat(Main.rand, -9f, 9f), Utils.NextFloat(Main.rand, -9f, 9f), 0, default(Color), 3f);
				Main.dust[dust].noGravity = true;
			}
			((ModProjectile)this).Projectile.ai[1] = 1f;
		}
		else
		{
			for (int num451 = 0; num451 < 2; num451++)
			{
				Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).Center;
				vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num451 * 0.25f);
				int num452 = Dust.NewDust(vector36, 1, 1, 91, 0f, 0f, 0, default(Color), 1.25f);
				Main.dust[num452].noGravity = true;
				Main.dust[num452].position = vector36;
				Dust obj = Main.dust[num452];
				obj.velocity *= 0.2f;
			}
		}
	}
}
