using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class JavelinClusterPro : ThoriumProjectile
{
	public int explosion = -1;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Ranged;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 30;
		fadeOutTime = 30;
		fadeOutSpeed = 8;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 20;
		height = 20;
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 0) * 0.35f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects spriteEffects = (SpriteEffects)0;
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		for (int num383 = 0; num383 < 10; num383++)
		{
			Color alpha14 = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
			int num384 = 0;
			int num385 = 0;
			float num386 = (float)(Utils.Width(TextureAssets.Projectile[((ModProjectile)this).Projectile.type]) - ((Entity)((ModProjectile)this).Projectile).width) * 0.5f + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f;
			float num387 = (float)(9 - num383) / 9f;
			((Color)(ref alpha14)).R = (byte)((float)(int)((Color)(ref alpha14)).R * num387);
			((Color)(ref alpha14)).G = (byte)((float)(int)((Color)(ref alpha14)).G * num387);
			((Color)(ref alpha14)).B = (byte)((float)(int)((Color)(ref alpha14)).B * num387);
			((Color)(ref alpha14)).A = (byte)((float)(int)((Color)(ref alpha14)).A * num387);
			float num388 = (float)(9 - num383) / 9f;
			Main.EntitySpriteDraw(texture2D, new Vector2(((ModProjectile)this).Projectile.oldPos[num383].X - Main.screenPosition.X + num386 + (float)num385, ((ModProjectile)this).Projectile.oldPos[num383].Y - Main.screenPosition.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2) + ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)new Rectangle(0, 0, Utils.Width(TextureAssets.Projectile[((ModProjectile)this).Projectile.type]), Utils.Height(TextureAssets.Projectile[((ModProjectile)this).Projectile.type])), alpha14, ((ModProjectile)this).Projectile.rotation, new Vector2(num386, (float)(((Entity)((ModProjectile)this).Projectile).height / 2 + num384)), num388 * ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			explosion = 2;
			((ModProjectile)this).Projectile.tileCollide = true;
		}
		((ModProjectile)this).Projectile.light = ((ModProjectile)this).Projectile.scale * 0.5f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.2f;
		((ModProjectile)this).Projectile.ai[1] += 1f;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.985f;
		if (((ModProjectile)this).Projectile.ai[1] > 130f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.scale -= 0.05f;
			if ((double)((ModProjectile)this).Projectile.scale <= 0.2)
			{
				((ModProjectile)this).Projectile.scale = 0.2f;
				((ModProjectile)this).Projectile.Kill();
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		if (explosion > -1)
		{
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 110, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			SoundEngine.PlaySound(ref SoundID.Item89, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (explosion > -1 && Main.myPlayer == ((ModProjectile)this).Projectile.owner && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				int explosionRadius = explosion;
				Vector2 compareSpot = ((Entity)((ModProjectile)this).Projectile).Center;
				int minTileX = (int)(compareSpot.X / 16f - (float)explosionRadius);
				int maxTileX = (int)(compareSpot.X / 16f + (float)explosionRadius);
				int minTileY = (int)(compareSpot.Y / 16f - (float)explosionRadius);
				int maxTileY = (int)(compareSpot.Y / 16f + (float)explosionRadius);
				Utils.ClampWithinWorld(ref minTileX, ref minTileY, ref maxTileX, ref maxTileY, false, 0, 0);
				bool explodeWalls = ((ModProjectile)this).Projectile.ShouldWallExplode(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY);
				((ModProjectile)this).Projectile.ExplodeTiles(compareSpot, explosionRadius, minTileX, maxTileX, minTileY, maxTileY, explodeWalls);
			}
		}
		else
		{
			for (int i = 0; i < 5; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 110, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 75, default(Color), 1.15f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}
}
