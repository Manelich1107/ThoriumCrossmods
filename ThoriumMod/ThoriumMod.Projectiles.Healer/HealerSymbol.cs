using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

/// <summary>
/// Checks owners headMirror to stay alive
/// </summary>
public class HealerSymbol : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 72;
		((Entity)((ModProjectile)this).Projectile).height = 72;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 1600;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.8f * ((ModProjectile)this).Projectile.Opacity;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		if (thoriumPlayer.accMedicalBagBoost)
		{
			texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect2", (AssetRequestMode)2).Value;
		}
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.8f * ((ModProjectile)this).Projectile.Opacity, 0f, drawOrigin, 1f, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			((ModProjectile)this).Projectile.alpha = 255;
		}
		if (thoriumPlayer.headMirror.Active)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
			((ModProjectile)this).Projectile.frame = 0;
			if (thoriumPlayer.accMedicalBagBoost)
			{
				((ModProjectile)this).Projectile.frame = 1;
			}
			Player target = Main.player[thoriumPlayer.LowestPlayer];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(0f, -58f);
			((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
			if (((Entity)target).whoAmI != ((Entity)player).whoAmI)
			{
				((ModProjectile)this).Projectile.alpha = 0;
				Vector2 toTarget = ((Entity)target).Center + new Vector2(0f, target.gfxOffY) - ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				((ModProjectile)this).Projectile.rotation = Utils.ToRotation(toTarget);
			}
			else
			{
				((ModProjectile)this).Projectile.alpha = 255;
			}
		}
	}
}
