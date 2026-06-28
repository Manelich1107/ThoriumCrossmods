using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AuricGreatscytheSwing : ModProjectile
{
	private int SwingDuration = 24;

	private float BoltFirePoint = 0.6f;

	private float SwingArc = 4.1783185f;

	private int TrailLength = 10;

	private bool hasFiredBolt = false;

	private bool initialized = false;

	private Vector2 boltDirection;

	private Player Owner => Main.player[((ModProjectile)this).Projectile.owner];

	private float SwingProgress => 1f - (float)((ModProjectile)this).Projectile.timeLeft / (float)SwingDuration;

	private float EasedProgress
	{
		get
		{
			float t = SwingProgress;
			return (t < 0.5f) ? (4f * t * t * t) : (1f - MathF.Pow(-2f * t + 2f, 3f) / 2f);
		}
	}

	public override string Texture => "RagnarokMod/Items/HealerItems/Scythes/AuricGreatscythe";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = TrailLength;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 206;
		((Entity)((ModProjectile)this).Projectile).height = 190;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = SwingDuration;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.alpha = 0;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void AI()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Player player = Owner;
		if (player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (!initialized)
		{
			initialized = true;
			boltDirection = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.UnitX * (float)((Entity)player).direction);
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		}
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		float startAngle = (0f - SwingArc) / 2f;
		float currentAngle = startAngle + SwingArc * EasedProgress;
		((ModProjectile)this).Projectile.rotation = currentAngle * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 1f, 1f, 1f);
		SpawnSwingDust(currentAngle, ((Entity)player).direction);
		if (!hasFiredBolt && SwingProgress >= BoltFirePoint)
		{
			hasFiredBolt = true;
			FireBolt(player);
		}
	}

	private Vector2 GetSwingTip()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Player player = Owner;
		float reach = 90f;
		Vector2 tipOffset = Utils.RotatedBy(new Vector2(reach * (float)((Entity)player).direction, 0f - reach), (double)((ModProjectile)this).Projectile.rotation, default(Vector2));
		return ((Entity)player).Center + tipOffset;
	}

	private void SpawnSwingDust(float angle, int direction)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Vector2 tipPos = GetSwingTip();
		for (int i = 0; i < 3; i++)
		{
			Vector2 pos = tipPos + Utils.NextVector2Circular(Main.rand, 20f, 20f);
			Dust dust = Dust.NewDustDirect(pos, 1, 1, 226, 0f, 0f, 100, default(Color), 1.5f);
			dust.noGravity = true;
			Vector2 outward = Utils.SafeNormalize(tipPos - ((Entity)Owner).Center, Vector2.Zero);
			dust.velocity = Utils.RotatedBy(outward, (double)((float)Math.PI / 2f * (float)direction), default(Vector2)) * 3f;
			dust.velocity += Utils.NextVector2Circular(Main.rand, 1f, 1f);
		}
	}

	private void FireBolt(Player player)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			SoundEngine.PlaySound(ref SoundID.Item94, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			Vector2 spawnPos = GetSwingTip() - new Vector2(0f, 50f);
			Vector2 mouseWorld = Main.MouseWorld;
			Vector2 direction = Utils.SafeNormalize(mouseWorld - spawnPos, Vector2.UnitX * (float)((Entity)player).direction);
			Vector2 velocity = direction * 14f;
			int boltDamage = ((ModProjectile)this).Projectile.damage * 10;
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, velocity, ModContent.ProjectileType<AuricGreatscytheBolt>(), boltDamage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector2 swingTip = GetSwingTip();
		float collisionPoint = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)Owner).Center, swingTip, 40f, ref collisionPoint);
	}

	private Vector2 GetHandleOrigin(Texture2D texture)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(0f, (float)texture.Height);
	}

	private Vector2 GetDrawPosition()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Owner;
		return ((Entity)player).Center - Main.screenPosition;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<AuricRebuke>(), 60, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<AuricRebuke>(), 60, false, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 handleOrigin = GetHandleOrigin(texture);
		Vector2 drawPos = GetDrawPosition();
		SpriteEffects flip = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1);
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			handleOrigin.X = texture.Width;
		}
		for (int k = 1; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (((ModProjectile)this).Projectile.oldRot[k] != 0f || k <= 1)
			{
				float trailProgress = 1f - (float)k / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Color trailColor = lightColor * MathF.Pow(trailProgress, 1.5f) * 0.4f;
				float trailScale = ((ModProjectile)this).Projectile.scale * (0.6f + 0.4f * trailProgress);
				Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, trailColor, ((ModProjectile)this).Projectile.oldRot[k], handleOrigin, trailScale, flip, 0f);
			}
		}
		Color glowColor = new Color(120, 180, 255) * 0.3f;
		Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, glowColor, ((ModProjectile)this).Projectile.rotation, handleOrigin, ((ModProjectile)this).Projectile.scale * 1.15f, flip, 0f);
		Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, Color.White, ((ModProjectile)this).Projectile.rotation, handleOrigin, ((ModProjectile)this).Projectile.scale, flip, 0f);
		return false;
	}
}
