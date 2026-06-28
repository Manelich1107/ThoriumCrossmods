using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class CooksAttack : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = ((Entity)((ModProjectile)this).Projectile).width / 2;
		height = ((Entity)((ModProjectile)this).Projectile).height / 2;
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color * 0.15f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void AI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X > 0f) ? 0.35f : (-0.35f));
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] >= 20f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.4f;
			((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.97f;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Shatter, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 5; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 51, (float)Main.rand.Next(-1, 1), (float)Main.rand.Next(-1, 1), 50, default(Color), 1.15f);
			Main.dust[dust].noGravity = true;
		}
	}
}
