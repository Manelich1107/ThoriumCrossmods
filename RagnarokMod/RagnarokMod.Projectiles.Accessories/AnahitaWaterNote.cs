using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.Accessories;

public class AnahitaWaterNote : ModProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Magic/AnahitasArpeggioNote";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 16;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Generic;
		((ModProjectile)this).Projectile.scale = 0.8f;
	}

	public override void AI()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
		if (Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().sirenVisualHidden)
		{
			((ModProjectile)this).Projectile.alpha = 75;
		}
		else
		{
			((ModProjectile)this).Projectile.alpha = 255;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.player[((ModProjectile)this).Projectile.owner].GetRagnarokModPlayer().sirenVisualHidden)
		{
			for (int i = 0; i < 8; i++)
			{
				Vector2 speed = Utils.NextVector2CircularEdge(Main.rand, 3f, 3f);
				Dust dust = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 4, 4, 33, speed.X, speed.Y, 100, default(Color), 1f);
				dust.noGravity = true;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Color drawColor = Color.Lerp(lightColor, new Color(100, 220, 255), 0.6f);
		Main.spriteBatch.Draw(tex, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, drawColor * ((float)((ModProjectile)this).Projectile.alpha / 255f), ((ModProjectile)this).Projectile.rotation, Utils.Size(tex) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
