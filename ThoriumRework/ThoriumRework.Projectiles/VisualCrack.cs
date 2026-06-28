using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class VisualCrack : ModProjectile
{
	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 1;
		((Entity)((ModProjectile)this).Projectile).height = 1;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.timeLeft = 100;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		if (((ModProjectile)this).Projectile.alpha == 255)
		{
			((ModProjectile)this).Projectile.rotation = Utils.NextFloat(Main.rand, (float)Math.PI * 2f);
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 17)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 15;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 51;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		for (int i = 0; i <= 4; i++)
		{
			Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((i < 4) ? Utils.RotatedBy(Vector2.UnitX, (double)((float)Math.PI / 2f * (float)i), default(Vector2)) : Vector2.Zero) - Main.screenPosition;
			Color val2;
			if (i >= 4)
			{
				val2 = Color.Black;
			}
			else
			{
				Color pink = Color.Pink;
				((Color)(ref pink)).A = 0;
				val2 = pink;
			}
			Main.EntitySpriteDraw(texture, val, (Rectangle?)null, val2 * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, (((ModProjectile)this).Projectile.ai[0] == 0f) ? ((ModProjectile)this).Projectile.scale : ((ModProjectile)this).Projectile.ai[0], (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		overWiresUI.Add(index);
	}
}
