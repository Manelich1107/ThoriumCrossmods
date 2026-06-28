using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Projectiles.Healer;

public class RaPro2 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 50;
		((ModProjectile)this).Projectile.light = 0.25f;
	}

	public override void AI()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && ((Entity)target).whoAmI != ((ModProjectile)this).Projectile.owner && ((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 6400f)
			{
				target.AddBuff(ModContent.BuffType<QuickRecovery>(), 600, true, false);
			}
		}
		int totalItemTime = 50;
		if (((ModProjectile)this).Projectile.timeLeft > totalItemTime)
		{
			return;
		}
		float rotation = 1f / ((float)totalItemTime * 0.5f) * 3f;
		for (int i = 0; i < 3; i++)
		{
			float cRotation = ((float)(-((ModProjectile)this).Projectile.timeLeft) + (float)totalItemTime * 0.5f) * rotation + rotation * (float)(i - 1);
			for (int j = 0; j < 8; j++)
			{
				float flyOut = cRotation * 30f;
				if (flyOut >= 8f)
				{
					flyOut = 8f - (flyOut - 8f);
				}
				Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, 60f + flyOut), (double)(cRotation + (float)j * ((float)Math.PI / 4f)), default(Vector2)), 87, (Vector2?)Vector2.Zero, 0, default(Color), 1f).noGravity = true;
			}
		}
	}
}
