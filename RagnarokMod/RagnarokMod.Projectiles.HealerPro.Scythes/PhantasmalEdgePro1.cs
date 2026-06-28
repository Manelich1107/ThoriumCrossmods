using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class PhantasmalEdgePro1 : ScythePro2
{
	private int trail = 6;

	private int fireBallCounter = 0;

	public Player player => Main.player[((ModProjectile)this).Projectile.owner];

	public override void SafeSetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = trail;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SafeSetDefaults()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[trail];
		((ModProjectile)this).Projectile.oldRot = new float[trail];
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(278f, 274f);
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
		rotationSpeed = 0.2f;
	}

	public override void AI()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.timeLeft++;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 0.686f, 0.686f);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)player).direction * rotationSpeed;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Vector2 spawnLoc = Vector2.Zero;
		spawnLoc.X = Main.rand.Next(-((Entity)((ModProjectile)this).Projectile).width / 2, ((Entity)((ModProjectile)this).Projectile).width / 2);
		spawnLoc.Y = Main.rand.Next(-((Entity)((ModProjectile)this).Projectile).height / 2, ((Entity)((ModProjectile)this).Projectile).height / 2);
		if (Main.rand.Next(1, 34) == 33 && fireBallCounter != 15)
		{
			Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center + spawnLoc, Vector2.Zero, ModContent.ProjectileType<PhantasmalEdgeBombs>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, -1, 0f, 0f, 0f);
			fireBallCounter++;
		}
		if (player.dead || !player.channel)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 drawOrigin = ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 pos = ((ModProjectile)this).Projectile.oldPos[k] + drawOrigin;
			Color drawColor = lightColor * (1f / ((float)k + 1f));
			SpriteEffects flipped = ((((Entity)((ModProjectile)this).Projectile).oldDirection != 1) ? ((SpriteEffects)1) : ((SpriteEffects)0));
			Main.EntitySpriteDraw(texture, pos - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, flipped, 0f);
		}
		lightColor = Color.White;
		return true;
	}
}
