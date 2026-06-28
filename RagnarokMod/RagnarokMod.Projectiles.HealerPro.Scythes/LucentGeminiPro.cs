using CalamityMod;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class LucentGeminiPro : ScythePro2
{
	private const int TrailLen = 8;

	private const int PulseInterval = 45;

	private int pulseTimer = 0;

	private float pulseFade = 0f;

	private static Asset<Texture2D> GlowTex;

	private Player Owner => Main.player[((ModProjectile)this).Projectile.owner];

	private static Texture2D GetGlowTex()
	{
		if (GlowTex == null)
		{
			GlowTex = ModContent.Request<Texture2D>("CalamityMod/Particles/BloomCircle", (AssetRequestMode)2);
		}
		return GlowTex.Value;
	}

	public override void SafeSetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SafeSetDefaults()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.oldPos = (Vector2[])(object)new Vector2[8];
		((ModProjectile)this).Projectile.oldRot = new float[8];
		((Entity)((ModProjectile)this).Projectile).Size = new Vector2(220f, 220f);
		((ModProjectile)this).Projectile.timeLeft = 20;
		((ModProjectile)this).Projectile.idStaticNPCHitCooldown = 8;
		((Entity)((ModProjectile)this).Projectile).width = 256;
		((Entity)((ModProjectile)this).Projectile).height = 288;
		rotationSpeed = 0.24f;
	}

	public override void SafeAI()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Player player = Owner;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.timeLeft++;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
		((ModProjectile)this).Projectile.gfxOffY = player.gfxOffY;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.15f, 0.35f, 0.6f);
		pulseFade = MathHelper.Max(pulseFade - 1f / 45f, 0f);
		pulseTimer++;
		if (pulseTimer >= 45)
		{
			pulseTimer = 0;
			pulseFade = 1f;
		}
		if (player.dead || !player.channel)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (Utils.NextBool(Main.rand, 3))
		{
			CalamityPlayer obj = CalamityUtils.Calamity(owner);
			obj.StratusStarburst++;
			CalamityUtils.Calamity(owner).StratusStarburstResetTimer = (int)MathHelper.Max((float)CalamityUtils.Calamity(owner).StratusStarburstResetTimer, 600f);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Texture2D glowTex = GetGlowTex();
		Vector2 drawOrigin = ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			if (!(((ModProjectile)this).Projectile.oldPos[k] == Vector2.Zero) || k <= 0)
			{
				Vector2 pos = ((ModProjectile)this).Projectile.oldPos[k] + drawOrigin;
				Color drawColor = lightColor * (1f / ((float)k + 1f));
				SpriteEffects flip = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection != 1);
				Main.EntitySpriteDraw(texture, pos - Main.screenPosition, (Rectangle?)null, drawColor, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, flip, 0f);
			}
		}
		lightColor = Color.White;
		if (pulseFade > 0f)
		{
			float ringExpand = 1f - pulseFade;
			CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseOpacity(0.1f * pulseFade);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseSaturation(0.1f);
			CalamityUtils.SetShaderTexture(GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"], ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Neurons", (AssetRequestMode)2), 1);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].Apply((DrawData?)null);
			Texture2D ringTex = ModContent.Request<Texture2D>("CalamityMod/Particles/HigResThinCircle", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(ringTex, drawPos, (Rectangle?)null, new Color(120, 200, 255) * pulseFade * 0.75f, 0f, Utils.Size(ringTex) * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).width * 2f * ringExpand / (float)ringTex.Width, (SpriteEffects)0, 0f);
			CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
			CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseOpacity(0.5f * pulseFade);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].UseSaturation(0.2f);
			CalamityUtils.SetShaderTexture(GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"], ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/MeltyNoiseHighContrast", (AssetRequestMode)2), 1);
			GameShaders.Misc["CalamityMod:OtherworldBarrierDistortion"].Apply((DrawData?)null);
			Texture2D bloomTex = ModContent.Request<Texture2D>("CalamityMod/Particles/BloomCircle", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(bloomTex, drawPos, (Rectangle?)null, new Color(100, 180, 255) * pulseFade * 0.35f, 0f, Utils.Size(bloomTex) * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).width * 2f * ringExpand / (float)bloomTex.Width, (SpriteEffects)0, 0f);
			CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		}
		return true;
	}
}
