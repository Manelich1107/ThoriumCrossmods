using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class EchoWave : BardProjectile
{
	public int collide;

	public int collideMax = 1;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
		fadeOutTime = 30;
		fadeOutSpeed = 7;
		forwardRotation = true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((ModProjectile)this).Projectile.Bounce(oldVelocity, collideMax, ref collide);
	}

	public override void AI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			int numDusts = 30;
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * new Vector2(4f, 14f);
				offset = Utils.RotatedBy(offset, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 110, (Vector2?)(Utils.SafeNormalize(offset, Vector2.UnitY) * 3f), 0, default(Color), 1f).noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[0] = 1f;
		}
		((ModProjectile)this).Projectile.localAI[1] += 1f;
		if (((ModProjectile)this).Projectile.localAI[1] >= 0f)
		{
			int numDusts2 = 20;
			for (int j = 0; j < numDusts2; j++)
			{
				Vector2 offset2 = -Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI * 2f) / (float)numDusts2), default(Vector2)) * new Vector2(8f, 14f);
				offset2 = Utils.RotatedBy(offset2, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset2, 110, (Vector2?)Vector2.Zero, 0, default(Color), 1.25f).noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[1] = -2f;
		}
		if (collide != collideMax)
		{
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (((Entity)player).active && !player.dead && ((Entity)player).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 3600f)
		{
			player.AddBuff(ModContent.BuffType<AudioOverload>(), 600, true, false);
			int numDusts3 = 20;
			for (int k = 0; k < numDusts3; k++)
			{
				Vector2 offset3 = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)k * ((float)Math.PI * 2f) / (float)numDusts3), default(Vector2)), (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)player).Center + offset3 * 18f, 110, (Vector2?)offset3, 0, default(Color), 1f);
				obj.scale = 1.5f;
				obj.noGravity = true;
			}
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 110, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 0.8f).noGravity = true;
		}
	}
}
