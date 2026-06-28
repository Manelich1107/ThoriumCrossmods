using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class AirStrikeShieldPro : ModProjectile
{
	public float GlowmaskScale
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 142;
		((Entity)((ModProjectile)this).Projectile).height = 142;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * 0.15f, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + GlowmaskScale, (SpriteEffects)0, 0f);
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.4f;
	}

	public override void AI()
	{
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && (player.dead || !modPlayer.itemAirStrikeShield || player.ownedProjectileCounts[((ModProjectile)this).Projectile.type] > 1))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 2;
		if (((ModProjectile)this).Projectile.ai[1] == 0f)
		{
			GlowmaskScale += 0.01f;
			if ((double)GlowmaskScale >= 0.1)
			{
				((ModProjectile)this).Projectile.ai[1] = 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[1] == 1f)
		{
			GlowmaskScale -= 0.01f;
			if (GlowmaskScale <= 0f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
			}
		}
		if (player.TryGetMousePosition(out var mousePosition))
		{
			((Entity)((ModProjectile)this).Projectile).Center = mousePosition;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0f;
		}
		int type = ModContent.BuffType<AirStrikeShieldBuff>();
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (!((Entity)target).active || target.dead || !(((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 7744f))
			{
				continue;
			}
			if (!target.HasBuff(type))
			{
				for (int i = 0; i < 15; i++)
				{
					int num6 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 89, 0f, 0f, 125, default(Color), 1.5f);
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
			target.AddBuff(type, 20, true, false);
		}
	}
}
