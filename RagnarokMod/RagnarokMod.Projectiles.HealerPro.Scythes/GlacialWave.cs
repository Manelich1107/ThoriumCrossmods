using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class GlacialWave : ModProjectile
{
	private const int WaveCount = 6;

	private const int ShrinkTime = 10;

	private const int BaseWidth = 166;

	private const int BaseHeight = 82;

	private const int NearGrowFrames = 5;

	private const int FarGrowFrames = 9;

	private const float BaseDelay = 3.5f;

	private const int NearHoldFrames = 8;

	private const int FarHoldFrames = 22;

	private bool initialized = false;

	private int Timer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	private bool Grounded => ((ModProjectile)this).Projectile.localAI[1] == 1f;

	private int WaveIndex => (int)((ModProjectile)this).Projectile.ai[0];

	private float TargetScale => ((ModProjectile)this).Projectile.ai[2];

	private int GrowFrames
	{
		get
		{
			float t = (float)WaveIndex / 5f;
			return (int)MathHelper.Lerp(5f, 9f, t);
		}
	}

	private int SpawnDelay => (int)(3.5f * MathF.Pow(WaveIndex, 1.6f));

	private int HoldFrames
	{
		get
		{
			float t = (float)WaveIndex / 5f;
			return (int)MathHelper.Lerp(8f, 22f, t);
		}
	}

	private int NeededLifetime => SpawnDelay + GrowFrames + HoldFrames + 10 + 5;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 166;
		((Entity)((ModProjectile)this).Projectile).height = 82;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
		((ModProjectile)this).Projectile.scale = 0.01f;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override void OnSpawn(IEntitySource source)
	{
		((Entity)((ModProjectile)this).Projectile).direction = (int)((ModProjectile)this).Projectile.ai[1];
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.timeLeft = NeededLifetime;
	}

	public override void AI()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		Timer++;
		if (!initialized)
		{
			initialized = true;
			DetectGround();
		}
		int activeTime = Timer - SpawnDelay;
		if (activeTime <= 0)
		{
			((ModProjectile)this).Projectile.scale = 0.01f;
			((ModProjectile)this).Projectile.friendly = false;
			return;
		}
		((ModProjectile)this).Projectile.friendly = true;
		Vector2 anchor = (Grounded ? ((Entity)((ModProjectile)this).Projectile).Bottom : ((Entity)((ModProjectile)this).Projectile).Center);
		float grownScale;
		if (activeTime <= GrowFrames)
		{
			float growT = (float)activeTime / (float)GrowFrames;
			grownScale = TargetScale * EaseOutQuart(growT);
		}
		else
		{
			grownScale = TargetScale;
		}
		int timeIntoShrink = activeTime - GrowFrames - HoldFrames;
		if (timeIntoShrink > 0)
		{
			float shrinkT = (float)((ModProjectile)this).Projectile.timeLeft / 10f;
			((ModProjectile)this).Projectile.scale = grownScale * MathHelper.Clamp(shrinkT, 0f, 1f);
		}
		else
		{
			((ModProjectile)this).Projectile.scale = grownScale;
		}
		if (((ModProjectile)this).Projectile.scale <= 0f)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((Entity)((ModProjectile)this).Projectile).width = (int)(166f * ((ModProjectile)this).Projectile.scale);
		((Entity)((ModProjectile)this).Projectile).height = (Grounded ? ((int)(82f * ((ModProjectile)this).Projectile.scale)) : ((int)(82f * ((ModProjectile)this).Projectile.scale * 2f)));
		if (Grounded)
		{
			((Entity)((ModProjectile)this).Projectile).Bottom = anchor;
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).Center = anchor;
		}
		if (Grounded && activeTime >= 1 && activeTime <= 3)
		{
			SpawnTileDust(((Entity)((ModProjectile)this).Projectile).Bottom, 5);
		}
		if (activeTime == 1 && Main.netMode != 2)
		{
			float volumeFalloff = 0.95f - (float)WaveIndex / 6f * 0.35f;
			float pitch = -0.5f + (float)WaveIndex * 0.12f;
			SoundStyle item = SoundID.Item62;
			((SoundStyle)(ref item)).Volume = volumeFalloff;
			((SoundStyle)(ref item)).Pitch = pitch;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
	}

	private static float EaseOutQuart(float t)
	{
		float u = 1f - t;
		return 1f - u * u * u * u;
	}

	private void DetectGround()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Point tile = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center);
		for (int y = -1; y <= 4; y++)
		{
			if (IsSolidOrPlatform(tile.X, tile.Y + y))
			{
				((Entity)((ModProjectile)this).Projectile).Bottom = new Vector2(((Entity)((ModProjectile)this).Projectile).Center.X, (float)(tile.Y + y) * 16f);
				((ModProjectile)this).Projectile.localAI[1] = 1f;
				return;
			}
		}
		((ModProjectile)this).Projectile.localAI[1] = 0f;
	}

	private static bool IsSolidOrPlatform(int x, int y)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(x, y);
		return ((Tile)(ref tile)).HasTile && (Main.tileSolid[((Tile)(ref tile)).TileType] || Main.tileSolidTop[((Tile)(ref tile)).TileType]);
	}

	private static void SpawnTileDust(Vector2 position, int count)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		Point pt = Utils.ToTileCoordinates(position);
		for (int x = -1; x <= 1; x++)
		{
			int tx = pt.X + x;
			int ty = pt.Y;
			Tile tile = Framing.GetTileSafely(tx, ty);
			if (!((Tile)(ref tile)).HasTile)
			{
				continue;
			}
			for (int i = 0; i < count; i++)
			{
				int d = WorldGen.KillTile_MakeTileDust(tx, ty, tile);
				if (d >= 0 && d < 6000)
				{
					Main.dust[d].velocity = new Vector2(Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -7f, -2f));
					Dust obj = Main.dust[d];
					obj.scale *= Utils.NextFloat(Main.rand, 1.2f, 1.8f);
					Main.dust[d].noGravity = false;
				}
			}
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(44, 300, false);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = TextureAssets.Projectile[((ModProjectile)this).Type].Value;
		Vector2 bottomOrigin = default(Vector2);
		((Vector2)(ref bottomOrigin))._002Ector((float)tex.Width / 2f, (float)tex.Height);
		Vector2 topOrigin = default(Vector2);
		((Vector2)(ref topOrigin))._002Ector((float)tex.Width / 2f, 0f);
		SpriteEffects fx = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		if (Grounded)
		{
			Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Bottom - Main.screenPosition;
			Main.EntitySpriteDraw(tex, drawPos, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, bottomOrigin, ((ModProjectile)this).Projectile.scale, fx, 0f);
		}
		else
		{
			Vector2 meetPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, meetPos, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, bottomOrigin, ((ModProjectile)this).Projectile.scale, fx, 0f);
			Main.EntitySpriteDraw(tex, meetPos, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, topOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(fx | 2), 0f);
		}
		return false;
	}
}
