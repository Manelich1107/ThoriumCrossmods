using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class SolVisual : ModProjectile
{
	public const int Distance = 70;

	public int flyOut;

	public float rot;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (Main.player[((ModProjectile)this).Projectile.owner].TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		}
		Visuals();
	}

	private void Visuals()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		rot += 0.06f;
		if (flyOut > -48)
		{
			flyOut -= 4;
		}
		int amount = 25;
		for (int dir = 0; dir < 2; dir++)
		{
			float rotDir = ((dir == 0) ? (0f - rot) : rot);
			for (int i = 0; i < amount; i++)
			{
				float offset = (float)i * ((float)Math.PI * 2f / (float)amount);
				Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, (float)(70 + flyOut)), (double)(rotDir + offset), default(Vector2));
				int dustCount = 2;
				for (int j = 0; j < dustCount; j++)
				{
					int index = Dust.NewDust(position, 1, 1, 169, 0f, 0f, 0, default(Color), 1f);
					Dust obj = Main.dust[index];
					obj.position.X = position.X;
					obj.position.Y = position.Y + ((ModProjectile)this).Projectile.gfxOffY;
					obj.velocity *= 0f;
					obj.noGravity = true;
				}
			}
		}
	}
}
