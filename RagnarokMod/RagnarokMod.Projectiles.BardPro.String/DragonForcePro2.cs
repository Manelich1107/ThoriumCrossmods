using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class DragonForcePro2 : BardProjectile, ILocalizedModType, IModType
{
	private int noHomeTimer = 0;

	private const int NoHomeTime = 10;

	private const int TrailLength = 12;

	private Vector2[] trailPositions = (Vector2[])(object)new Vector2[12];

	private bool trailInitialized = false;

	private static readonly Rectangle PixelRect = new Rectangle(0, 0, 1, 1);

	private static readonly Vector2 PixelOriginLeft = new Vector2(0f, 0.5f);

	private static readonly Vector2 PixelOriginCenter = new Vector2(0.5f, 0.5f);

	public override string Texture => $"Terraria/Images/Projectile_{15}";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
	}

	public override void AI()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		if (!trailInitialized)
		{
			for (int i = 0; i < 12; i++)
			{
				trailPositions[i] = ((Entity)((ModProjectile)this).Projectile).Center;
			}
			trailInitialized = true;
		}
		for (int i2 = 11; i2 > 0; i2--)
		{
			trailPositions[i2] = trailPositions[i2 - 1];
		}
		trailPositions[0] = ((Entity)((ModProjectile)this).Projectile).Center;
		noHomeTimer++;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		if (noHomeTimer > 10)
		{
			NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(900f);
			if (npc != null)
			{
				((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 22f, 0.2f);
			}
			else if (noHomeTimer > 50)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		if (Utils.NextBool(Main.rand, 2))
		{
			Dust fire = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 6f, 6f), 6, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.15f + Utils.NextVector2Circular(Main.rand, 1.5f, 1.5f)), 80, default(Color), Utils.NextFloat(Main.rand, 1f, 1.8f));
			fire.noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 3))
		{
			Dust smoke = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 4f, 4f), 31, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.1f + new Vector2(0f, Utils.NextFloat(Main.rand, -1f, -0.3f))), 120, new Color(50, 25, 10), Utils.NextFloat(Main.rand, 1.2f, 2f));
			smoke.noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			Dust ember = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 6, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.05f + Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 0.5f, 2f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.6f, 1.2f));
			ember.noGravity = false;
		}
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.8f, 0.3f, 0.05f);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(ModContent.BuffType<Dragonfire>(), 180, false);
		SoundStyle val = SoundID.DD2_ExplosiveTrapExplode;
		val = ((SoundStyle)(ref val)).WithVolumeScale(0.5f);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		for (int i = 0; i < 15; i++)
		{
			Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 3f, 9f);
			Dust burst = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 6, (Vector2?)vel, 60, default(Color), Utils.NextFloat(Main.rand, 1.5f, 2.8f));
			burst.noGravity = true;
		}
		for (int j = 0; j < 8; j++)
		{
			Vector2 vel2 = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 1f, 4f);
			Dust smoke = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 31, (Vector2?)vel2, 150, new Color(60, 30, 10), Utils.NextFloat(Main.rand, 2f, 3.5f));
			smoke.noGravity = true;
		}
		for (int k = 0; k < 6; k++)
		{
			Dust ember = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 6, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 6f)), 0, default(Color), Utils.NextFloat(Main.rand, 1f, 2f));
			ember.noGravity = false;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		if (!trailInitialized)
		{
			return false;
		}
		SpriteBatch sb = Main.spriteBatch;
		Texture2D vortexNoise = ModContent.Request<Texture2D>("CalamityMod/ExtraTextures/GreyscaleGradients/Cracks", (AssetRequestMode)2).Value;
		Vector2 vortexOrigin = Utils.Size(vortexNoise) * 0.5f;
		float time = Main.GlobalTimeWrappedHourly;
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		for (int i = 11; i >= 1; i--)
		{
			Vector2 pos = trailPositions[i];
			if (!(pos == trailPositions[0]) || i <= 1)
			{
				float t = (float)i / 12f;
				float alpha = 1f - t;
				alpha *= alpha;
				float scale = MathHelper.Lerp(0.15f, 0.06f, t);
				float spinSpeed = MathHelper.Lerp(1.5f, 0.6f, t);
				GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(alpha * 0.5f);
				GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 10, 5));
				GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 60, 15));
				GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
				for (int j = 0; j < 3; j++)
				{
					float angle = (float)Math.PI * 2f * (float)j / 3f - time * ((float)Math.PI * 2f) * spinSpeed;
					Color drawColor = Color.White * alpha * 0.7f;
					((Color)(ref drawColor)).A = 0;
					Vector2 drawPosition = pos - Main.screenPosition + Utils.ToRotationVector2(angle) * 2f;
					Main.EntitySpriteDraw(vortexNoise, drawPosition, (Rectangle?)null, drawColor, angle + (float)Math.PI / 2f, vortexOrigin, scale, (SpriteEffects)0, 0f);
				}
			}
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		CalamityUtils.EnterShaderRegion(Main.spriteBatch, (BlendState)null, (Effect)null, (Matrix?)null);
		float pulse = 1f + (float)Math.Sin(time * 10f) * 0.12f;
		GameShaders.Misc["CalamityMod:DoGPortal"].UseOpacity(0.8f);
		GameShaders.Misc["CalamityMod:DoGPortal"].UseColor(new Color(220, 20, 5));
		GameShaders.Misc["CalamityMod:DoGPortal"].UseSecondaryColor(new Color(255, 70, 20));
		GameShaders.Misc["CalamityMod:DoGPortal"].Apply((DrawData?)null);
		for (int k = 0; k < 4; k++)
		{
			float angle2 = (float)Math.PI * 2f * (float)k / 4f - time * ((float)Math.PI * 2f) * 1.4f;
			Color drawColor2 = Color.White * 0.85f;
			((Color)(ref drawColor2)).A = 0;
			Vector2 drawPosition2 = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + Utils.ToRotationVector2(angle2) * 3f;
			Main.EntitySpriteDraw(vortexNoise, drawPosition2, (Rectangle?)null, drawColor2, angle2 + (float)Math.PI / 2f, vortexOrigin, 0.25f * pulse, (SpriteEffects)0, 0f);
		}
		CalamityUtils.ExitShaderRegion(Main.spriteBatch, (Matrix?)null);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			Vector2 vel = Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 2f, 6f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 6, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1f, 1.8f));
			d.noGravity = true;
		}
		for (int j = 0; j < 5; j++)
		{
			Dust smoke = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 31, (Vector2?)(Utils.NextVector2Unit(Main.rand, 0f, (float)Math.PI * 2f) * Utils.NextFloat(Main.rand, 1f, 3f)), 120, new Color(50, 25, 10), Utils.NextFloat(Main.rand, 1.5f, 2.5f));
			smoke.noGravity = true;
		}
	}
}
