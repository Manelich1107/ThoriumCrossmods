using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Wind;

public class SteampipesPro : BardProjectile, ILocalizedModType, IModType
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 48;
		((Entity)((ModProjectile)this).Projectile).height = 80;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 200;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 5)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			if (++projectile2.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 55, 0f, 0f, 0, default(Color), 1f);
		((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(323, 180, false);
		target.AddBuff(ModContent.BuffType<CrushDepth>(), 180, false);
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(323, 180, true, false);
		target.AddBuff(ModContent.BuffType<CrushDepth>(), 180, true, false);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		SpriteEffects spriteEffects = (SpriteEffects)0;
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			spriteEffects = (SpriteEffects)1;
		}
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Type];
		int startY = frameHeight * ((ModProjectile)this).Projectile.frame;
		Rectangle sourceRectangle = default(Rectangle);
		((Rectangle)(ref sourceRectangle))._002Ector(0, startY, texture.Width, frameHeight);
		Vector2 origin = Utils.Size(sourceRectangle) / 2f;
		float offsetX = 20f;
		origin.X = ((((ModProjectile)this).Projectile.spriteDirection == 1) ? ((float)sourceRectangle.Width - offsetX) : offsetX);
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)sourceRectangle, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, spriteEffects, 0f);
		return false;
	}
}
