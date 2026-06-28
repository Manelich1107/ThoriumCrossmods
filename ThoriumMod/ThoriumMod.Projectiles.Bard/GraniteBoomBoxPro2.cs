using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Projectiles.Bard;

public class GraniteBoomBoxPro2 : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public ref float Timer => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.extraUpdates = 50;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<GraniteSurge>(), 120, false);
	}

	public override void AI()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile proj = Main.projectile[i];
				if (((Entity)proj).active && proj.owner == ((ModProjectile)this).Projectile.owner && proj.type == ModContent.ProjectileType<GraniteBoomBoxPro>() && proj.ModProjectile is GraniteBoomBoxPro boomBox)
				{
					boomBox.SetPulseFX();
				}
			}
		}
		Timer += 1f;
		if (Timer == 8f)
		{
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 2, 2, 15, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -2f, 2f), 255, default(Color), 1f).noGravity = true;
			}
		}
		if (Timer > 8f)
		{
			for (int j = 0; j < 2; j++)
			{
				Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * (float)j * 0.25f;
				Dust obj = Dust.NewDustPerfect(val, 59, (Vector2?)null, 0, default(Color), 1f);
				obj.noGravity = true;
				obj.velocity *= 0.2f;
				Dust obj2 = Dust.NewDustPerfect(val, 15, (Vector2?)null, 0, default(Color), 1f);
				obj2.alpha = 255;
				obj2.noGravity = true;
				obj2.velocity *= 0.2f;
			}
		}
	}
}
