using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class GlacialHarvesterPro : ScythePro2
{
	public Player player => Main.player[((ModProjectile)this).Projectile.owner];

	public override void SafeSetDefaults()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.aiStyle = 0;
		((ModProjectile)this).Projectile.light = 0.5f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = true;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 16;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 100;
		((Entity)((ModProjectile)this).Projectile).height = 100;
		((ThoriumProjectile)this).fadeOutTime = 10;
		((ThoriumProjectile)this).fadeOutSpeed = 30;
		rotationSpeed = 0.24f;
		scytheCount = 2;
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(100f, 100f);
		((ModProjectile)this).Projectile.scale = 2f;
		dustOffset = new Vector2(0f, 50f);
		dustCount = 4;
		dustType = 51;
	}

	public override void AI()
	{
		base.AI();
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.timeLeft++;
		if (player.dead || !player.channel)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(44, 300, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 origin = Utils.Size(tex) / 2f;
		float myScale = 2f;
		Main.EntitySpriteDraw(tex, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, origin, myScale, (SpriteEffects)(((Entity)player).direction != 1), 0f);
		return false;
	}
}
