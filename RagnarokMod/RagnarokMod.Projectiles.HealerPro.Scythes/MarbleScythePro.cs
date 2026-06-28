using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class MarbleScythePro : ScythePro2
{
	public override void SafeSetStaticDefaults()
	{
	}

	public override void SafeSetDefaults()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.light = 0.2f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 26;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 10;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ThoriumProjectile)this).fadeOutTime = 10;
		((ThoriumProjectile)this).fadeOutSpeed = 30;
		rotationSpeed = 0.25f;
		scytheCount = 2;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(96f);
		dustOffset = new Vector2(-20f, 20f);
		dustCount = 4;
		dustType = 64;
		((ModProjectile)this).Projectile.scale = 1.75f;
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<HolyGlare>(), 180, false);
	}

	public override void SafeAI()
	{
		if (((ModProjectile)this).Projectile.timeLeft <= 10)
		{
			float fadeProgress = 1f - (float)((ModProjectile)this).Projectile.timeLeft / 10f;
			((ModProjectile)this).Projectile.alpha = (int)MathHelper.Lerp(50f, 255f, fadeProgress);
		}
	}

	public override void ModifyDust(Dust dust, Vector2 position, int scytheIndex)
	{
		dust.scale = 1.5f;
		dust.noLight = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 origin = Utils.Size(texture) / 2f;
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction != 1)
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)1, 0f);
		}
		else
		{
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}
}
