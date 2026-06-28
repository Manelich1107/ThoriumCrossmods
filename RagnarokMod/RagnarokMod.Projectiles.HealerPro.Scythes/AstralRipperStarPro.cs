using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AstralRipperStarPro : ModProjectile, ILocalizedModType, IModType
{
	private Color astralRed = new Color(237, 93, 83);

	private Color astralCyan = new Color(66, 189, 181);

	public const float MaxRadius = 150f;

	public const float GrowthRate = 2.5f;

	public const float OrbitSpeed = 0.06f;

	public const float StandbyOrbitSpeed = 0.06f;

	private const float ReleaseSpeed = 14f;

	private bool _exploded = false;

	private bool Ready => ((ModProjectile)this).Projectile.localAI[0] == 1f;

	private bool Released => ((ModProjectile)this).Projectile.localAI[0] == 2f;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 4;
		Sets.TrailingMode[((ModProjectile)this).Type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 40;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = false;
	}

	public override void AI()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		if (Released)
		{
			((ModProjectile)this).Projectile.ai[0] += 0.06f;
			Vector2 tangent = default(Vector2);
			((Vector2)(ref tangent))._002Ector(0f - MathF.Sin(((ModProjectile)this).Projectile.ai[0]), MathF.Cos(((ModProjectile)this).Projectile.ai[0]));
			((Entity)((ModProjectile)this).Projectile).velocity = tangent * 14f * 1.01f;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += 0.3f;
			SpawnDust(fast: true);
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(0.9f, 0.5f, 0.1f));
			return;
		}
		int scytheIndex = (int)((ModProjectile)this).Projectile.ai[1];
		Projectile scythe = ((scytheIndex >= 0) ? Main.projectile[scytheIndex] : null);
		if (scythe == null || !((Entity)scythe).active || scythe.type != ModContent.ProjectileType<AstralRipperPro>() || (scythe != null && scythe.ai[2] == 1f))
		{
			Vector2 tangent2 = default(Vector2);
			((Vector2)(ref tangent2))._002Ector(0f - MathF.Sin(((ModProjectile)this).Projectile.ai[0]), MathF.Cos(((ModProjectile)this).Projectile.ai[0]));
			((Entity)((ModProjectile)this).Projectile).velocity = tangent2 * 14f;
			((ModProjectile)this).Projectile.localAI[0] = 2f;
			((ModProjectile)this).Projectile.timeLeft = 120;
			((ModProjectile)this).Projectile.netUpdate = true;
			return;
		}
		if (!Ready)
		{
			((ModProjectile)this).Projectile.ai[2] = Math.Min(((ModProjectile)this).Projectile.ai[2] + 2.5f, 150f);
			((ModProjectile)this).Projectile.ai[0] += 0.06f;
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + new Vector2(MathF.Cos(((ModProjectile)this).Projectile.ai[0]), MathF.Sin(((ModProjectile)this).Projectile.ai[0])) * ((ModProjectile)this).Projectile.ai[2];
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			if (((ModProjectile)this).Projectile.ai[2] >= 150f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 1f;
			}
		}
		else
		{
			Player owner2 = Main.player[((ModProjectile)this).Projectile.owner];
			((ModProjectile)this).Projectile.ai[0] += 0.06f;
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner2).Center + new Vector2(MathF.Cos(((ModProjectile)this).Projectile.ai[0]), MathF.Sin(((ModProjectile)this).Projectile.ai[0])) * 150f;
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.timeLeft++;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.rotation += 0.15f;
		SpawnDust(fast: false);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(0.1f, 0.3f, 0.9f));
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 120, false);
		if (Released)
		{
			Explode();
		}
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 120, true, false);
		if (Released)
		{
			Explode();
		}
	}

	public override void OnKill(int timeLeft)
	{
		if (Released)
		{
			Explode();
		}
	}

	private void Explode()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!_exploded)
		{
			_exploded = true;
			for (int i = 0; i < 20; i++)
			{
				float angle = (float)Math.PI * 2f * (float)i / 20f;
				int dType = ((i % 2 == 0) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
				Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dType, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 4f, 9f)), 0, default(Color), 1.2f);
				d.noGravity = true;
			}
		}
	}

	private void SpawnDust(bool fast)
	{
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D glowTexture = TextureAssets.Extra[89].Value;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Color starColor = ((Main.GameUpdateCount % 20 < 10) ? astralRed : astralCyan);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(glowTexture) / 2f;
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.5f, 0f, origin, 1.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.5f, (float)Math.PI / 2f, origin, 1.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.8f, 0f, origin, 1f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * 0.8f, (float)Math.PI / 2f, origin, 1f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, Color.White, 0f, origin, 0.5f, (SpriteEffects)0, 0f);
		spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, Color.White, (float)Math.PI / 2f, origin, 0.5f, (SpriteEffects)0, 0f);
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
