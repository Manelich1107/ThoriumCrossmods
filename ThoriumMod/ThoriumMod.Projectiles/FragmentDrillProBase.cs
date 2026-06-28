using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class FragmentDrillProBase : ModProjectile
{
	[CloneByReference]
	public Lazy<Asset<Texture2D>> glowmask;

	protected override bool CloneNewInstances => true;

	public override void Load()
	{
		glowmask = new Lazy<Asset<Texture2D>>(() => ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glow", (AssetRequestMode)2));
	}

	public override void Unload()
	{
		glowmask = null;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int offsetY = 0;
		int offsetX = 0;
		Texture2D value = glowmask.Value.Value;
		float originX = (float)(value.Width - ((Entity)((ModProjectile)this).Projectile).width) * 0.5f + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f;
		ProjectileLoader.DrawOffset(((ModProjectile)this).Projectile, ref offsetX, ref offsetY, ref originX);
		SpriteEffects spriteEffects = (SpriteEffects)0;
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			spriteEffects = (SpriteEffects)1;
		}
		if (((ModProjectile)this).Projectile.ownerHitCheck && player.gravDir == -1f)
		{
			if (((Entity)player).direction == 1)
			{
				spriteEffects = (SpriteEffects)1;
			}
			else if (((Entity)player).direction == -1)
			{
				spriteEffects = (SpriteEffects)0;
			}
		}
		Vector2 drawPos = default(Vector2);
		((Vector2)(ref drawPos))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X - Main.screenPosition.X + originX + (float)offsetX, ((Entity)((ModProjectile)this).Projectile).position.Y - Main.screenPosition.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) + ((ModProjectile)this).Projectile.gfxOffY);
		Rectangle sourceRect = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Color glowColor = new Color(255, 255, 255, 255) * 0.7f * ((ModProjectile)this).Projectile.Opacity;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector(originX, (float)(((Entity)((ModProjectile)this).Projectile).height / 2 + offsetY));
		Main.EntitySpriteDraw(value, drawPos, (Rectangle?)sourceRect, glowColor, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
	}
}
