using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AuricGreatscythePro : ScythePro2
{
	private int trail = 8;

	public Player player => Main.player[((ModProjectile)this).Projectile.owner];

	public override void SafeSetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = trail;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SafeSetDefaults()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[trail];
		((ModProjectile)this).Projectile.oldRot = new float[trail];
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(206f, 190f);
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.light = 1f;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 32;
		rotationSpeed = 0.1f;
		dustCount = 64;
		dustType = 226;
		dustOffset = new Vector2(-100f, 220f);
		dustNoGravity = false;
	}

	public override void AI()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.timeLeft++;
		rotationSpeed = Math.Min(rotationSpeed + 0.001f, 0.6f);
		float t = rotationSpeed / 0.4f;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = Math.Max((int)MathHelper.Lerp(30f, 3f, t), 3);
		dustVel = new Vector2(rotationSpeed * 4f, (0f - rotationSpeed) * 4f);
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		dustScale = Math.Min(rotationSpeed * 5f, 2f);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 1f, 1f);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.rotation += (float)((Entity)player).direction * rotationSpeed;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		if (player.dead || !player.channel)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		SpawnDust();
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<AuricRebuke>(), 60, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<AuricRebuke>(), 60, false, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 drawOrigin = ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 pos = ((k == 0) ? ((Entity)((ModProjectile)this).Projectile).Center : (((ModProjectile)this).Projectile.oldPos[k] + drawOrigin));
			float trailProgress = 1f - (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length;
			Color drawColor = lightColor * MathF.Pow(trailProgress, 1.1f);
			SpriteEffects flipped = (SpriteEffects)(((Entity)((ModProjectile)this).Projectile).oldDirection != 1);
			Main.EntitySpriteDraw(texture, pos - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, flipped, 0f);
		}
		lightColor = Color.White;
		return true;
	}
}
