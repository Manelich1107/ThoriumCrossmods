using System;
using CalamityMod;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class GlacialSlam : ModProjectile, ILocalizedModType, IModType
{
	private const int WindupFrames = 22;

	private const int SwingDuration = 12;

	private const int ImpactFreeze = 35;

	private const float ArmLength = 72f;

	private const float SweepArc = (float)Math.PI;

	private const float WindupEnd = 0.15f;

	private const float FollowthroughStart = 0.9f;

	private const int WaveCount = 6;

	private const int BaseWaveWidth = 166;

	private const float NearScale = 0.55f;

	private const float FarScale = 3.8f;

	private const float AirScaleMult = 2f / 3f;

	private const float OverlapFactor = 0.55f;

	public override string Texture => "RagnarokMod/Items/HealerItems/Scythes/GlacialHarvester";

	private Player Owner => Main.player[((ModProjectile)this).Projectile.owner];

	private bool IsActive => ((ModProjectile)this).Projectile.localAI[0] == 1f;

	private bool IsFrozen => ((ModProjectile)this).Projectile.localAI[0] == 2f;

	private bool CanHit
	{
		get
		{
			return ((ModProjectile)this).Projectile.friendly;
		}
		set
		{
			((ModProjectile)this).Projectile.friendly = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 10;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 54;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 79;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = -1;
	}

	public override void AI()
	{
		Player owner = Owner;
		if (!((Entity)owner).active || owner.dead)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		owner.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		if (IsFrozen)
		{
			HandleImpactFreeze(owner);
		}
		else if (!IsActive)
		{
			BeginSwing(owner);
		}
		else
		{
			HandleSwing(owner);
		}
	}

	private void BeginSwing(Player owner)
	{
		float cockedAngle = 0f - ((float)Math.PI / 2f + (float)Math.PI * 3f / 8f * (float)((Entity)owner).direction);
		((ModProjectile)this).Projectile.ai[1] = 0f;
		((ModProjectile)this).Projectile.ai[2] = cockedAngle;
		((ModProjectile)this).Projectile.localAI[0] = 1f;
		((ModProjectile)this).Projectile.netUpdate = true;
	}

	private void HandleSwing(Player owner)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] += 1f;
		float cockedAngle = ((ModProjectile)this).Projectile.ai[2];
		SoundStyle item;
		if (((ModProjectile)this).Projectile.ai[1] <= 22f)
		{
			float windupT = ((ModProjectile)this).Projectile.ai[1] / 22f;
			float pullback = MathHelper.SmoothStep(0f, 0.25f, windupT);
			float angle = cockedAngle - pullback * (float)((Entity)owner).direction;
			PositionScythe(owner, angle);
			CanHit = false;
			if (((ModProjectile)this).Projectile.ai[1] == 1f)
			{
				item = SoundID.Item71;
				((SoundStyle)(ref item)).Pitch = -0.5f;
				((SoundStyle)(ref item)).Volume = 0.7f;
				SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
			}
			if (((ModProjectile)this).Projectile.ai[1] == 19f)
			{
				item = SoundID.Item71;
				((SoundStyle)(ref item)).Pitch = 0f;
				((SoundStyle)(ref item)).Volume = 0.85f;
				SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
			}
			return;
		}
		float swingTime = ((ModProjectile)this).Projectile.ai[1] - 22f;
		float progress = swingTime / 12f;
		float startAngle = cockedAngle;
		float endAngle = startAngle + (float)Math.PI * (float)((Entity)owner).direction;
		float easedT = EaseInQuart(Math.Max(0f, (progress - 0.15f) / 0.85f));
		float curAngle = MathHelper.Lerp(startAngle, endAngle, easedT);
		PositionScythe(owner, curAngle);
		CanHit = progress >= 0.15f && progress <= 0.9f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, CanHit ? new Vector3(0.7f, 0.35f, 0.9f) : new Vector3(0.2f, 0.1f, 0.3f));
		if (swingTime == 1f)
		{
			item = SoundID.Item71;
			((SoundStyle)(ref item)).Pitch = 0.5f;
			((SoundStyle)(ref item)).Volume = 1.1f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
		}
		if (swingTime >= 12f)
		{
			FinishSwing(owner);
		}
	}

	private static float EaseInQuart(float t)
	{
		return t * t * t * t;
	}

	private void PositionScythe(Player owner, float angle)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Center + Utils.ToRotationVector2(angle) * 72f;
		((ModProjectile)this).Projectile.rotation = ((((Entity)owner).direction == 1) ? (angle + (float)Math.PI / 4f) : (angle - (float)Math.PI / 4f - (float)Math.PI));
		owner.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).Center - owner.MountedCenter);
		if (((Entity)owner).direction == -1)
		{
			owner.itemRotation += (float)Math.PI;
		}
		owner.itemTime = 2;
		owner.itemAnimation = 2;
	}

	private void FinishSwing(Player owner)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		CanHit = false;
		int groundTileY;
		bool hitTile = CheckForGround(((Entity)owner).Bottom, out groundTileY);
		SpawnWaves(owner, hitTile, groundTileY);
		if (hitTile)
		{
			((ModProjectile)this).Projectile.localAI[0] = 2f;
			((ModProjectile)this).Projectile.localAI[1] = 0f;
			Vector2 groundPos = default(Vector2);
			((Vector2)(ref groundPos))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, (float)groundTileY * 16f);
			Point groundTile = Utils.ToTileCoordinates(groundPos);
			for (int x = -2; x <= 2; x++)
			{
				int tx = groundTile.X + x;
				int ty = groundTile.Y;
				Tile tile = Framing.GetTileSafely(tx, ty);
				if (!((Tile)(ref tile)).HasTile)
				{
					continue;
				}
				for (int i = 0; i < 5; i++)
				{
					int d = WorldGen.KillTile_MakeTileDust(tx, ty, tile);
					if (d >= 0 && d < 6000)
					{
						Main.dust[d].velocity = new Vector2(Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -8f, -2f));
						Dust obj = Main.dust[d];
						obj.scale *= Utils.NextFloat(Main.rand, 1.2f, 2.2f);
						Main.dust[d].noGravity = false;
					}
				}
			}
			SoundStyle item = SoundID.Item27;
			((SoundStyle)(ref item)).Pitch = -0.4f;
			((SoundStyle)(ref item)).Volume = 1.2f;
			SoundEngine.PlaySound(ref item, (Vector2?)groundPos, (SoundUpdateCallback)null);
			if (((Entity)Main.LocalPlayer).Distance(((Entity)((ModProjectile)this).Projectile).Center) < 1000f)
			{
				CalamityUtils.Calamity(Main.LocalPlayer).GeneralScreenShakePower = 8f;
			}
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	private void HandleImpactFreeze(Player owner)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.localAI[1] += 1f;
		owner.itemTime = 2;
		owner.itemAnimation = 2;
		if (((ModProjectile)this).Projectile.localAI[1] % 12f == 0f && ((ModProjectile)this).Projectile.localAI[1] < 21f && CheckForGround(((Entity)((ModProjectile)this).Projectile).Center, out var ty))
		{
			int tx = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).Center).X;
			Tile tile = Framing.GetTileSafely(tx, ty);
			if (((Tile)(ref tile)).HasTile)
			{
				for (int i = 0; i < 2; i++)
				{
					int d = WorldGen.KillTile_MakeTileDust(tx, ty, tile);
					if (d >= 0 && d < 6000)
					{
						Main.dust[d].velocity = new Vector2(Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -3f, -0.5f));
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.localAI[1] >= 35f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	private static float GetTargetScale(int index, bool grounded)
	{
		float t = (float)index / 5f;
		float expT = MathF.Pow(t, 2.2f);
		float scale = MathHelper.Lerp(0.55f, 3.8f, expT);
		return grounded ? scale : (scale * (2f / 3f));
	}

	private void SpawnWaves(Player owner, bool grounded, int groundTileY)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		float[] scales = new float[6];
		float[] offsets = new float[6];
		for (int i = 0; i < 6; i++)
		{
			scales[i] = GetTargetScale(i, grounded);
		}
		offsets[0] = 0f;
		for (int j = 1; j < 6; j++)
		{
			float prevWidth = 166f * scales[j - 1];
			float thisWidth = 166f * scales[j];
			float avgWidth = (prevWidth + thisWidth) / 2f;
			offsets[j] = offsets[j - 1] + avgWidth * 0.55f;
		}
		Vector2 pos = default(Vector2);
		for (int i2 = 5; i2 >= 0; i2--)
		{
			float xOff = (float)((Entity)owner).direction * offsets[i2];
			if (grounded)
			{
				((Vector2)(ref pos))._002Ector(((Entity)owner).Center.X + xOff, (float)groundTileY * 16f);
			}
			else
			{
				pos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(xOff, 0f);
			}
			Projectile.NewProjectileDirect(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), pos, Vector2.Zero, ModContent.ProjectileType<GlacialWave>(), (int)((float)((ModProjectile)this).Projectile.damage * (grounded ? 1.5f : 1f)), ((ModProjectile)this).Projectile.knockBack + (float)(grounded ? 4 : (-6)), ((ModProjectile)this).Projectile.owner, (float)i2, (float)((Entity)owner).direction, scales[i2]);
		}
	}

	private static bool CheckForGround(Vector2 position, out int groundTileY)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Point tile = Utils.ToTileCoordinates(position);
		for (int y = 0; y <= 6; y++)
		{
			if (IsSolidOrPlatform(tile.X, tile.Y + y))
			{
				groundTileY = tile.Y + y;
				return true;
			}
		}
		groundTileY = 0;
		return false;
	}

	private static bool IsSolidOrPlatform(int x, int y)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(x, y);
		return ((Tile)(ref tile)).HasTile && (Main.tileSolid[((Tile)(ref tile)).TileType] || Main.tileSolidTop[((Tile)(ref tile)).TileType]);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Owner;
		SpriteBatch sb = Main.spriteBatch;
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Vector2 origin = Utils.Size(tex) / 2f;
		SpriteEffects fx = (SpriteEffects)(((Entity)owner).direction == -1);
		Color trailColor = default(Color);
		((Color)(ref trailColor))._002Ector(66, 189, 181);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			if (!(((ModProjectile)this).Projectile.oldPos[i] == Vector2.Zero))
			{
				float fade = 1f - (float)i / (float)((ModProjectile)this).Projectile.oldPos.Length;
				Vector2 trailPos = ((ModProjectile)this).Projectile.oldPos[i] + ((Entity)((ModProjectile)this).Projectile).Size / 2f - Main.screenPosition;
				sb.Draw(tex, trailPos, (Rectangle?)null, trailColor * fade * 0.4f, ((ModProjectile)this).Projectile.oldRot[i], origin, 1.5f, fx, 0f);
			}
		}
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, owner.gfxOffY);
		if (IsFrozen)
		{
			float shake = MathHelper.Max(0f, 1f - ((ModProjectile)this).Projectile.localAI[1] / 14f);
			drawPos += new Vector2(Utils.NextFloat(Main.rand, -2f, 2f) * shake, Utils.NextFloat(Main.rand, -1f, 1f) * shake);
		}
		sb.Draw(tex, drawPos, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation, origin, 1.5f, fx, 0f);
		return false;
	}
}
