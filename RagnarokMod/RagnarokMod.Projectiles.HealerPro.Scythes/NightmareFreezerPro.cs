using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class NightmareFreezerPro : ScythePro2
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(204f, 182f);
		dustOffset = new Vector2(-35f, 7f);
		dustCount = 4;
		dustType = 122;
		rotationSpeed = 0.25f;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 6;
		((ModProjectile)this).Projectile.light = 1f;
		((ThoriumProjectile)this).fadeOutSpeed = 10;
		rotationSpeed = 0.25f;
		scytheCount = 2;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<Voidfrost>(), 180, false);
		target.AddBuff(47, 60, false);
		target.AddBuff(324, 300, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		lightColor *= MathHelper.Lerp(1f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI / 4f * (float)((ModProjectile)this).Projectile.spriteDirection, Utils.Size(texture) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Color scytheColor = Color.DarkCyan * MathHelper.Lerp(0.15f, 0f, (float)((ModProjectile)this).Projectile.alpha / 255f);
		((Color)(ref scytheColor)).A = 0;
		Texture2D slashTexture = (Texture2D)ModContent.Request<Texture2D>("RagnarokMod/Effects/Assets/Slash_3", (AssetRequestMode)2);
		float slashScale = 2.65f;
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
