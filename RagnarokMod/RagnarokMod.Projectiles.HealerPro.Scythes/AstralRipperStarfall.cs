using System;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AstralRipperStarfall : ModProjectile, ILocalizedModType, IModType
{
	private Color astralRed = new Color(237, 93, 83);

	private Color astralCyan = new Color(66, 189, 181);

	public override string Texture => "RagnarokMod/Projectiles/HealerPro/Scythes/AstralRipperStarPro";

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 6;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 44;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 300;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.localAI[1] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[1] = 1f;
			SoundStyle item = SoundID.Item9;
			((SoundStyle)(ref item)).Pitch = -0.5f;
			((SoundStyle)(ref item)).Volume = 0.6f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		((Entity)((ModProjectile)this).Projectile).velocity.Y = Math.Min(((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.3f, 26f);
		if (Utils.NextBool(Main.rand, 3))
		{
			int dType = (Utils.NextBool(Main.rand) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dType, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.15f + Utils.NextVector2Circular(Main.rand, 1f, 1f)), 0, default(Color), 0.9f);
			d.noGravity = true;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, new Vector3(0.4f, 0.2f, 0.6f));
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<AstralInfectionDebuff>(), 120, false);
		Explode();
	}

	public override void OnKill(int timeLeft)
	{
		Explode();
	}

	private void Explode()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 14; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 14f;
			int dType = ((i % 2 == 0) ? ModContent.DustType<AstralBlue>() : ModContent.DustType<AstralOrange>());
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dType, (Vector2?)(Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 3f, 7f)), 0, default(Color), 1.1f);
			d.noGravity = true;
		}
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
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch sb = Main.spriteBatch;
		Texture2D tex = TextureAssets.Extra[89].Value;
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Color starColor = ((Main.GameUpdateCount % 20 < 10) ? astralRed : astralCyan);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(tex) / 2f;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			float alpha = (1f - (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.5f;
			Vector2 trailPos = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size / 2f - Main.screenPosition;
			sb.Draw(tex, trailPos, (Rectangle?)null, starColor * alpha, ((ModProjectile)this).Projectile.oldRot[i], origin, 1f * alpha, (SpriteEffects)0, 0f);
		}
		sb.Draw(tex, drawPos, (Rectangle?)null, starColor * 0.5f, 0f, origin, 1.5f, (SpriteEffects)0, 0f);
		sb.Draw(tex, drawPos, (Rectangle?)null, starColor * 0.5f, (float)Math.PI / 2f, origin, 1.5f, (SpriteEffects)0, 0f);
		sb.Draw(tex, drawPos, (Rectangle?)null, starColor * 0.8f, 0f, origin, 1f, (SpriteEffects)0, 0f);
		sb.Draw(tex, drawPos, (Rectangle?)null, starColor * 0.8f, (float)Math.PI / 2f, origin, 1f, (SpriteEffects)0, 0f);
		sb.Draw(tex, drawPos, (Rectangle?)null, Color.White, 0f, origin, 0.45f, (SpriteEffects)0, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
