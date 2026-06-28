using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class PrimeRoarPro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = 1;
		((ModProjectile)this).Projectile.alpha = 150;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 5;
		((ModProjectile)this).AIType = 14;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, (float)Main.rand.Next(-12, 13), (float)Main.rand.Next(-12, 13), 0, default(Color), 1.25f).noGravity = true;
		}
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC newTarget = Main.npc[u];
			if (newTarget.CanBeChasedBy((object)null, false) && ((Entity)newTarget).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 122500f)
			{
				newTarget.AddBuff(ModContent.BuffType<Tuned>(), 300, false);
				Projectile.NewProjectile(source, ((Entity)newTarget).Center, Vector2.Zero, ModContent.ProjectileType<BongoEffect>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override void AI()
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[1] < 3f)
		{
			Vector2 offsetMult = default(Vector2);
			((Vector2)(ref offsetMult))._002Ector(10f, 18f);
			int numDusts = 30;
			float num = ((ModProjectile)this).Projectile.localAI[1];
			if (num != 1f)
			{
				if (num == 2f)
				{
					((Vector2)(ref offsetMult))._002Ector(5f, 6f);
					numDusts = 14;
				}
			}
			else
			{
				((Vector2)(ref offsetMult))._002Ector(7.5f, 12f);
				numDusts = 20;
			}
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)) * offsetMult;
				offset = Utils.RotatedBy(offset, (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset, 60, (Vector2?)(Utils.SafeNormalize(offset, Vector2.UnitY) * 3f), 0, default(Color), 1.25f).noGravity = true;
			}
			((ModProjectile)this).Projectile.localAI[1] += 1f;
		}
		for (int j = 0; j < 2; j++)
		{
			Vector2 offset2 = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)j * (float)Math.PI), default(Vector2)), (double)Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity), default(Vector2));
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + offset2 * 6f, 60, (Vector2?)offset2, 0, default(Color), 2f).noGravity = true;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 90, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1.25f).noGravity = true;
		}
	}
}
