using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class GlassStormPro2 : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 120;
		fadeInSpeed = 10;
		fadeOutTime = 30;
		forwardRotation = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * ((ModProjectile)this).Projectile.Opacity;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		lightColor = new Color(255, 255, 255, 150);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width / 2f, (float)((Entity)((ModProjectile)this).Projectile).height / 2f);
		Vector2 offSet = default(Vector2);
		for (int k = 0; k < 4; k++)
		{
			((Vector2)(ref offSet))._002Ector((float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6));
			Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + offSet, (Rectangle?)null, lightColor * 0.35f * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			float scaleDown = 1f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - i);
			float alphaDown = 0.5f / (float)Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] * (float)(Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] - i);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[i] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)null, lightColor * alphaDown * ((ModProjectile)this).Projectile.Opacity, ((ModProjectile)this).Projectile.rotation, drawOrigin, scaleDown, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public sealed override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(6, 6);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft > 4)
		{
			SoundEngine.PlaySound(ref SoundID.Item89, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			for (int k = 0; k < 20; k++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).Center, 10, 10, 229, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 2f);
				obj.shader = GameShaders.Armor.GetSecondaryShader(103, Main.LocalPlayer);
				obj.noGravity = true;
			}
			((ModProjectile)this).Projectile.timeLeft = 4;
		}
	}

	public override void AI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.owner == Main.myPlayer && ((ModProjectile)this).Projectile.timeLeft <= 3)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((ModProjectile)this).Projectile.Resize(120, 120);
		}
	}
}
