using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class Darkness : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 0;
		((Entity)((ModProjectile)this).Projectile).height = 0;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 16;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.timeLeft = 16;
			((ModProjectile)this).Projectile.ai[0] -= 1f;
			if (((ModProjectile)this).Projectile.alpha > 0)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				projectile.alpha -= 17;
			}
		}
		else if (((ModProjectile)this).Projectile.alpha < 255)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha += 17;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.LocalPlayer).Center;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Texture2D obj = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		lightColor = Color.Black * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Main.EntitySpriteDraw(obj, Vector2.Zero, (Rectangle?)null, lightColor, 0f, Vector2.Zero, Utils.ToVector2(Main.ScreenSize), (SpriteEffects)0, 0f);
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindProjectiles.Add(index);
	}
}
