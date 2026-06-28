using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Thrower;

public class BloomingShurikenPro2 : ThoriumProjectile
{
	public const int total = 4;

	public const int lifetime = 180;

	public int timer;

	public int radiusIncrease;

	public int timer2;

	public float rotation;

	public Vector2 center = Vector2.Zero;

	public Vector2 rotVec = new Vector2(0f, 8f);

	public float rot;

	public int Index => (int)((ModProjectile)this).Projectile.ai[0];

	public override void SetStaticDefaults()
	{
		((ModType)this).SetStaticDefaults();
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 30;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		fadeOutTime = 20;
		fadeOutSpeed = 10;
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
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor * 0.25f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, color * (0.0025f * (float)((ModProjectile)this).Projectile.timeLeft), rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().SetLifeRecoveryEffect(LifeRecoveryEffectType.Petal, 180, request: true);
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.spriteDirection = (int)((ModProjectile)this).Projectile.ai[1];
		if (center == Vector2.Zero)
		{
			center = ((Entity)((ModProjectile)this).Projectile).Center;
		}
		rot += ((ModProjectile)this).Projectile.ai[1] * 0.05f;
		float rotationOffset = MathHelper.Lerp(4f, 5f, (float)timer / 180f) * ((float)Math.PI / 4f);
		((ModProjectile)this).Projectile.rotation = rot + rotationOffset + ((ModProjectile)this).Projectile.ai[0] * ((float)Math.PI * 2f) / 4f;
		timer++;
		if (timer % 5 == 0)
		{
			rotation = ((ModProjectile)this).Projectile.rotation;
		}
		timer2++;
		if (timer2 > 1)
		{
			radiusIncrease++;
			timer2 = 0;
		}
		rotVec.Y = 8 + radiusIncrease;
		((Entity)((ModProjectile)this).Projectile).Center = center + Utils.RotatedBy(rotVec, (double)(rot + (float)Index * ((float)Math.PI / 2f)), default(Vector2));
	}
}
