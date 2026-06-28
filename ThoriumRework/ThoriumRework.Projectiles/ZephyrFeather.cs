using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework.Projectiles;

public class ZephyrFeather : ModProjectile
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<ReworkTogglesConfig>().bird;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModContent.GetInstance<CompatConfig>().defenseDamage)
		{
			calamity.Call(new object[3]
			{
				"SetDefenseDamageProjectile",
				((ModProjectile)this).Projectile,
				true
			});
		}
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hostile = true;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 120)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
			if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 60f)
			{
				((ModProjectile)this).Projectile.ai[0] = 0f;
			}
			((Entity)((ModProjectile)this).Projectile).velocity.X += Utils.RotatedBy(Vector2.UnitY, (double)(MathHelper.ToRadians((float)((Entity)((ModProjectile)this).Projectile).whoAmI) * 1.8f + (float)Math.PI * ((ModProjectile)this).Projectile.ai[0] / 60f), default(Vector2)).X * 0.1f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.1f;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += (float)((Entity)((ModProjectile)this).Projectile).direction / 15f;
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		}
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.alpha -= 51;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor * MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f), ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f, Utils.Size(texture) * 0.5f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}
}
