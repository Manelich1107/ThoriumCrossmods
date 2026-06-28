using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class MiniDoGDeathRenderer : ModProjectile
{
	public static Dictionary<int, List<SegmentSnapshot>> SegmentSnapshots = new Dictionary<int, List<SegmentSnapshot>>();

	private int lastExploded = -1;

	private Asset<Texture2D> bodyTexAsset;

	private Asset<Texture2D> tailTexAsset;

	private Asset<Texture2D> bodyGlowAsset;

	private Asset<Texture2D> tailGlowAsset;

	public override string Texture => "CalamityMod/Projectiles/InvisibleProj";

	private ref float MyKey => ref ((ModProjectile)this).Projectile.ai[0];

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 2;
		((Entity)((ModProjectile)this).Projectile).height = 2;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 126;
	}

	public override void AI()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!SegmentSnapshots.TryGetValue((int)MyKey, out var snapshots))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		int elapsed = 126 - ((ModProjectile)this).Projectile.timeLeft;
		int targetSegment = elapsed / 4;
		while (lastExploded < targetSegment && lastExploded + 1 < snapshots.Count)
		{
			lastExploded++;
			SpawnExplosionDust(snapshots[lastExploded].Center);
		}
		if (lastExploded >= snapshots.Count - 1 && elapsed > snapshots.Count * 4)
		{
			SegmentSnapshots.Remove((int)MyKey);
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		if (!SegmentSnapshots.TryGetValue((int)MyKey, out var snapshots))
		{
			return false;
		}
		if (bodyTexAsset == null)
		{
			bodyTexAsset = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Summon/VoidEaterMarionetteBody", (AssetRequestMode)2);
		}
		if (tailTexAsset == null)
		{
			tailTexAsset = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Summon/VoidEaterMarionetteTail", (AssetRequestMode)2);
		}
		if (bodyGlowAsset == null)
		{
			bodyGlowAsset = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Summon/VoidEaterMarionetteBodyGlow", (AssetRequestMode)2);
		}
		if (tailGlowAsset == null)
		{
			tailGlowAsset = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Summon/VoidEaterMarionetteTailGlow", (AssetRequestMode)2);
		}
		int elapsed = 126 - ((ModProjectile)this).Projectile.timeLeft;
		for (int i = snapshots.Count - 1; i >= 0; i--)
		{
			if (i > lastExploded)
			{
				SegmentSnapshot snap = snapshots[i];
				int framesUntilExplosion = i * 4 - elapsed;
				float opacity = MathHelper.Clamp((float)framesUntilExplosion / 4f, 0f, 1f) * snap.Opacity;
				Texture2D tex = ((snap.SegmentType == 0) ? bodyTexAsset.Value : tailTexAsset.Value);
				Texture2D glowTex = ((snap.SegmentType == 0) ? bodyGlowAsset.Value : tailGlowAsset.Value);
				Color color = Lighting.GetColor(Utils.ToTileCoordinates(snap.Center)) * opacity;
				Main.spriteBatch.Draw(tex, snap.Center - Main.screenPosition, (Rectangle?)null, color, snap.Rotation, Utils.Size(tex) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
				Main.spriteBatch.Draw(glowTex, snap.Center - Main.screenPosition, (Rectangle?)null, Color.White * opacity, snap.Rotation, Utils.Size(glowTex) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		return false;
	}

	private static void SpawnExplosionDust(Vector2 center)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 40; i++)
		{
			Vector2 speed = Utils.NextVector2CircularEdge(Main.rand, 8f, 8f);
			Dust dust = Dust.NewDustDirect(center, 16, 16, 173, speed.X, speed.Y, 100, default(Color), 1.5f);
			dust.noGravity = true;
		}
		for (int j = 0; j < 20; j++)
		{
			Vector2 speed2 = Utils.NextVector2Circular(Main.rand, 5f, 5f);
			Dust dust2 = Dust.NewDustDirect(center, 16, 16, 229, speed2.X, speed2.Y, 100, default(Color), 1.2f);
			dust2.noGravity = true;
		}
	}
}
