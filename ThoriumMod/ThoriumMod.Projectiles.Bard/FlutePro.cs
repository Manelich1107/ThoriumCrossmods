using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class FlutePro : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 6;
		((Entity)((ModProjectile)this).Projectile).height = 6;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 3; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).velocity / 3f * (float)i;
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - offset, 31, (Vector2?)Vector2.Zero, 0, default(Color), 1f);
			obj.noGravity = true;
			obj.noLight = true;
		}
		bool homeIn = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().accWindHoming;
		if (!homeIn)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 2f)
			{
				homeIn = true;
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		if (homeIn)
		{
			WindHomingCommon(null, 384f, null, null, skipCondition: true);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 2f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f - oldVelocity.X;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f - oldVelocity.Y;
		}
		return false;
	}
}
