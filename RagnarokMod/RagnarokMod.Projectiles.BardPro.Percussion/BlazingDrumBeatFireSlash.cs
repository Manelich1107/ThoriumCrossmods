using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class BlazingDrumBeatFireSlash : BardProjectile, ILocalizedModType, IModType
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 11;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 300;
		((Entity)((ModProjectile)this).Projectile).height = 398;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 10;
	}

	public override void AI()
	{
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player == null || player.dead)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		AdjustPlayerPositionValues(player);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] >= 4f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			((ModProjectile)this).Projectile.ai[0] = 0f;
			if (((ModProjectile)this).Projectile.ai[1] == 5f)
			{
				((ModProjectile)this).Projectile.friendly = true;
			}
		}
		if (((ModProjectile)this).Projectile.ai[1] >= 11f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[1];
		AdjustPlayerItemFrameValues(player);
	}

	public void AdjustPlayerPositionValues(Player player)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((Entity)((ModProjectile)this).Projectile).position.X += 60 * ((Entity)player).direction;
		((Entity)((ModProjectile)this).Projectile).position.Y -= 30f;
	}

	public void AdjustPlayerItemFrameValues(Player player)
	{
		if (((ModProjectile)this).Projectile.ai[1] < 5f)
		{
			player.bodyFrame.Y = player.bodyFrame.Height;
		}
		else if (((ModProjectile)this).Projectile.ai[1] < 8f)
		{
			player.bodyFrame.Y = 3 * player.bodyFrame.Height;
		}
		else
		{
			player.bodyFrame.Y = 4 * player.bodyFrame.Height;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)player).direction;
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<HolyFlames>(), 300, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		int frameWidth = 74;
		int frameHeight = 138;
		float scaleX = (float)((Entity)((ModProjectile)this).Projectile).width / (float)frameWidth;
		float scaleY = (float)((Entity)((ModProjectile)this).Projectile).height / (float)frameHeight;
		Vector2 drawScale = default(Vector2);
		((Vector2)(ref drawScale))._002Ector(scaleX, scaleY);
		Vector2 drawCenter = ((Entity)((ModProjectile)this).Projectile).Center;
		Rectangle frameRectangle = default(Rectangle);
		((Rectangle)(ref frameRectangle))._002Ector(((ModProjectile)this).Projectile.frame / 2 * frameWidth, ((ModProjectile)this).Projectile.frame % 2 * frameHeight, frameWidth, frameHeight);
		Texture2D scytheTexture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Texture2D glowTexture = ModContent.Request<Texture2D>("RagnarokMod/Projectiles/BardPro/Percussion/BlazingDrumBeatFireSlash_Glow", (AssetRequestMode)2).Value;
		Main.spriteBatch.Draw(scytheTexture, drawCenter - Main.screenPosition, (Rectangle?)frameRectangle, ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, Utils.Size(frameRectangle) / 2f, drawScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1), 0f);
		Main.spriteBatch.Draw(glowTexture, drawCenter - Main.screenPosition, (Rectangle?)frameRectangle, ((ModProjectile)this).Projectile.GetAlpha(Color.White), ((ModProjectile)this).Projectile.rotation, Utils.Size(frameRectangle) / 2f, drawScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1), 0f);
		return false;
	}
}
