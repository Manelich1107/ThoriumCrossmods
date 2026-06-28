using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class AuraLife : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 142;
		((Entity)((ModProjectile)this).Projectile).height = 142;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 3600;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * (0.5f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, ((ModProjectile)this).Projectile.GetAlpha(lightColor), 0f - ((ModProjectile)this).Projectile.rotation, Utils.Size(frame) / 2f, 1f, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.05f;
		if (player.TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0f;
		}
		LifeRecoveryEffectType auraStaff = LifeRecoveryEffectType.AuraStaff;
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (!((Entity)target).active || target.dead || target == player || !(((Entity)target).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 7744f))
			{
				continue;
			}
			ThoriumPlayer thoriumTarget = target.GetThoriumPlayer();
			if (!thoriumTarget.HasLifeRecoveryEffect(auraStaff))
			{
				for (int i = 0; i < 15; i++)
				{
					int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 89, 0f, 0f, 125, default(Color), 1f);
					Main.dust[num6].noGravity = true;
					Dust obj = Main.dust[num6];
					obj.velocity *= 0.75f;
					int num7 = Main.rand.Next(-50, 51);
					int num8 = Main.rand.Next(-50, 51);
					Main.dust[num6].position.X += num7;
					Main.dust[num6].position.Y += num8;
					Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
					Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
				}
			}
			thoriumTarget.SetLifeRecoveryEffect(auraStaff, 300);
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= 5)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
