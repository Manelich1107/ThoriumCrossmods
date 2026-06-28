using System;
using CalamityMod.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.String;

public class StellarRiffPro : BardProjectile, ILocalizedModType, IModType
{
	public int spawnTime = 0;

	public int spawnFreq = 60;

	public int StarchildCount = 1;

	private Color astralRed = new Color(237, 93, 83);

	private Color astralCyan = new Color(66, 189, 181);

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 4;
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Type] = 0;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 20;
		((Entity)((ModProjectile)this).Projectile).height = 20;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.timeLeft = 180;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 10; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<AstralOrange>(), (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f).noGravity = true;
		}
		return true;
	}

	public override void AI()
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha -= 25;
			if (((ModProjectile)this).Projectile.alpha < 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.extraUpdates = 2;
		}
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		projectile2.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame > 3)
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X) + (float)Math.PI / 2f;
		if (spawnTime < spawnFreq)
		{
			spawnTime++;
		}
		else
		{
			spawnTime = 0;
			if (((ModProjectile)this).Projectile.ai[2] != 1f)
			{
				SpawnChild();
			}
		}
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		float homingDelay = 20f;
		if (((ModProjectile)this).Projectile.localAI[0] > homingDelay)
		{
			float inertia = 16f;
			float homeSpeed = 12f;
			float minDist = 40f;
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			NPC target = ((ModProjectile)this).Projectile.FindNearestNPCIgnoreTiles(800f);
			if (target != null && ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)target).Center) > minDist)
			{
				Vector2 desiredVelocity = ((Entity)((ModProjectile)this).Projectile).DirectionTo(((Entity)target).Center) * homeSpeed;
				((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + desiredVelocity) / inertia;
			}
		}
		if (Utils.NextBool(Main.rand))
		{
			Color color = (Utils.NextBool(Main.rand) ? astralRed : astralCyan);
			Dust star = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 43, (Vector2?)(-((Entity)((ModProjectile)this).Projectile).velocity * 0.4f), 0, color, Utils.NextFloat(Main.rand, 1.6f, 3f));
			star.noGravity = true;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).Projectile.ai[2] != 1f)
		{
			SpawnChild();
		}
	}

	private void SpawnChild()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		float speed = 8f;
		float baseAngle = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		int projcount = StarchildCount;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<AureusRiff>())
		{
			projcount *= 2;
		}
		for (int i = 0; i < projcount; i++)
		{
			float angle = MathHelper.ToRadians(360f / (float)projcount * (float)i) + baseAngle;
			Vector2 velocity = Utils.ToRotationVector2(angle) * speed;
			Projectile newProj = Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, velocity, ((ModProjectile)this).Projectile.type, ((ModProjectile)this).Projectile.damage / 4, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			newProj.scale = 0.6f;
			newProj.ai[2] = 1f;
			newProj.timeLeft = 300;
			newProj.penetrate = 1;
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 4; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<AstralOrange>(), (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1.5f).noGravity = true;
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<AstralBlue>(), (float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3), 0, default(Color), 1.5f).noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		SpriteBatch spriteBatch = Main.spriteBatch;
		Texture2D glowTexture = TextureAssets.Extra[89].Value;
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Color starColor = ((Main.GameUpdateCount % 20 < 10) ? astralRed : astralCyan);
		float opacity = (float)(255 - ((ModProjectile)this).Projectile.alpha) / 255f;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(glowTexture) / 2f;
		int count = StarchildCount;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<AureusRiff>())
		{
			count *= 2;
		}
		float angleStep = (float)Math.PI * 2f / (float)count;
		for (int i = 0; i < count; i++)
		{
			float angleOffset = angleStep * (float)i;
			spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * opacity * 0.5f, ((ModProjectile)this).Projectile.rotation + angleOffset, origin, 1.5f, (SpriteEffects)0, 0f);
			spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, starColor * opacity * 0.8f, ((ModProjectile)this).Projectile.rotation + angleOffset, origin, 1f, (SpriteEffects)0, 0f);
			spriteBatch.Draw(glowTexture, drawPos, (Rectangle?)null, Color.White * opacity, ((ModProjectile)this).Projectile.rotation + angleOffset, origin, 0.5f, (SpriteEffects)0, 0f);
		}
		spriteBatch.End();
		spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		return false;
	}
}
