using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class SoulslasherPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 8;
		((ModProjectile)this).Projectile.timeLeft = 180;
		forwardRotation = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, Color.White * 0.15f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] < 1f)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.025f;
			((ModProjectile)this).Projectile.damage = (int)((float)((ModProjectile)this).Projectile.damage * 1.25f);
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = -500;
			for (int k = 0; k < 5; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 113, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 150, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int k = 0; k < 8; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 113, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 150, default(Color), 1.25f);
			Main.dust[dust].noGravity = true;
		}
		return true;
	}
}
