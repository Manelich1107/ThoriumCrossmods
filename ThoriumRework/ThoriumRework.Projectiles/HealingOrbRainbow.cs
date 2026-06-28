using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumRework.Projectiles;

public class HealingOrbRainbow : HealingOrb
{
	public override Vector3 LightColor
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Color discoColor = Main.DiscoColor;
			return ((Color)(ref discoColor)).ToVector3();
		}
	}

	public override int HealAmountMax => 9;

	public override float Distance => 2000f;

	public override void GetKillDustParams(out int type, out int alpha, out float scale)
	{
		scale = (type = (alpha = -1));
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		Texture2D obj = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(obj, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 255, 0, 0), ((ModProjectile)this).Projectile.rotation, new Vector2(10f, 6f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(obj, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(0, 255, 255, 0), ((ModProjectile)this).Projectile.rotation + (float)Math.PI * 2f / 3f, new Vector2(10f, 6f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		Main.EntitySpriteDraw(obj, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(255, 0, 255, 0), ((ModProjectile)this).Projectile.rotation + 4.1887903f, new Vector2(10f, 6f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		Player target = Main.player[((ModProjectile)this).Projectile.owner];
		Rectangle hitbox = ((Entity)target).Hitbox;
		if (((Rectangle)(ref hitbox)).Intersects(((Entity)((ModProjectile)this).Projectile).Hitbox) || timeLeft > 0)
		{
			for (int u = 0; u < 10; u++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 278, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 150, Main.hslToRgb((float)u * 0.1f, 1f, 0.7f, byte.MaxValue), 1f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].velocity = (((Entity)target).Center - Main.dust[dust].position) * -0.1f;
				Dust obj = Main.dust[dust];
				obj.position += Main.dust[dust].velocity;
			}
		}
	}
}
