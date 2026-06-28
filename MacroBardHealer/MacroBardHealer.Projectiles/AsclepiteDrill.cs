using System;
using MacroBardHealer.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace MacroBardHealer.Projectiles;

public class AsclepiteDrill : ModProjectile
{
	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(432);
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
	}

	public override bool PreAI()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
		((ModProjectile)this).DrawOffsetX = 5 * Math.Sign(((Entity)((ModProjectile)this).Projectile).velocity.X) - 4;
		if (Utils.NextBool(Main.rand, 4))
		{
			Dust obj = Main.dust[Dust.NewDust(new Vector2((float)hitbox.X, (float)hitbox.Y), hitbox.Width, hitbox.Height, ModContent.DustType<AsclepiteDust>(), (float)(-35 * ((Entity)player).direction), 0f, 0, default(Color), Utils.NextFloat(Main.rand, 1.25f, 1.35f))];
			obj.velocity *= 0.05f;
		}
		Lighting.AddLight(((Entity)player).position, 0.09470589f, 0.26764706f, 0.2937255f);
		return true;
	}
}
