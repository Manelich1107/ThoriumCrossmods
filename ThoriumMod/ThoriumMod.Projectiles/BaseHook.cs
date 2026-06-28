using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class BaseHook : ModProjectile
{
	public const int State_Extending = 0;

	public const int State_Retracting = 1;

	public const int State_Hooked = 2;

	public int OldState { get; set; }

	public int State
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public virtual string ChainTexture => ((ModProjectile)this).Texture + "_Chain";

	public sealed override void SetStaticDefaults()
	{
		Main.projHook[((ModProjectile)this).Projectile.type] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.aiStyle = 7;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.timeLeft *= 10;
		SetHookDefaults();
	}

	public virtual void SetHookDefaults()
	{
	}

	public sealed override bool PreAI()
	{
		OldState = State;
		return SafePreAI();
	}

	public virtual bool SafePreAI()
	{
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(ChainTexture, (AssetRequestMode)2).Value;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 mountedCenter = Main.player[((ModProjectile)this).Projectile.owner].MountedCenter;
		Vector2 toGrapple = mountedCenter - position;
		if (!Utils.HasNaNs(position) && !Utils.HasNaNs(toGrapple))
		{
			float step = texture.Height;
			float rotation = Utils.ToRotation(toGrapple) - (float)Math.PI / 2f;
			while (((Vector2)(ref toGrapple)).Length() >= step + 1f)
			{
				position += Vector2.Normalize(toGrapple) * step;
				toGrapple = mountedCenter - position;
				Color color = ((ModProjectile)this).Projectile.GetAlpha(Lighting.GetColor((int)position.X / 16, (int)((double)position.Y / 16.0)));
				Main.EntitySpriteDraw(texture, position - Main.screenPosition, (Rectangle?)null, color, rotation, Utils.Size(texture) * 0.5f, 1f, (SpriteEffects)0, 0f);
			}
		}
	}

	protected bool DoesGrappleLatchToAnythingInRange(Player player, Vector2 direction, float range, out float distanceTravelled)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		distanceTravelled = 0f;
		float num = range;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - player.MountedCenter;
		range = num - ((Vector2)(ref val)).Length();
		while (distanceTravelled < range)
		{
			distanceTravelled += 16f;
			if (distanceTravelled > range)
			{
				distanceTravelled = range;
			}
			Vector2 destination = ((Entity)((ModProjectile)this).Projectile).Center + direction * distanceTravelled;
			if (WouldLatchAtPos(destination))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Returns true if the grappling hook would latch to that location
	/// </summary>
	protected bool WouldLatchAtPos(Vector2 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector3 = position - new Vector2(5f);
		Vector2 vector4 = position + new Vector2(5f);
		Point val = Utils.ToTileCoordinates(vector3 - new Vector2(16f));
		Point point2 = Utils.ToTileCoordinates(vector4 + new Vector2(32f));
		int num10 = Utils.Clamp<int>(val.X, 0, Main.maxTilesX);
		int num11 = Utils.Clamp<int>(point2.X, 0, Main.maxTilesX);
		int num12 = Utils.Clamp<int>(val.Y, 0, Main.maxTilesY);
		int num13 = Utils.Clamp<int>(point2.Y, 0, Main.maxTilesY);
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		List<Point> list = new List<Point>();
		Point point3 = default(Point);
		for (int i = 0; i < player.grapCount; i++)
		{
			Projectile projectile = Main.projectile[player.grappling[i]];
			if (projectile.aiStyle != 7 || projectile.ai[0] != 2f)
			{
				continue;
			}
			Point pt = Utils.ToTileCoordinates(((Entity)projectile).Center);
			Tile tileSafely = Framing.GetTileSafely(pt);
			if (((Tile)(ref tileSafely)).TileType != 314 && !Sets.Platforms[((Tile)(ref tileSafely)).TileType])
			{
				continue;
			}
			for (int j = -2; j <= 2; j++)
			{
				for (int k = -2; k <= 2; k++)
				{
					((Point)(ref point3))._002Ector(pt.X + j, pt.Y + k);
					Tile tileSafely2 = Framing.GetTileSafely(point3);
					if (((Tile)(ref tileSafely2)).TileType == 314 || Sets.Platforms[((Tile)(ref tileSafely2)).TileType])
					{
						list.Add(point3);
					}
				}
			}
		}
		Vector2 vector5 = default(Vector2);
		for (int l = num10; l < num11; l++)
		{
			for (int m = num12; m < num13; m++)
			{
				vector5.X = l * 16;
				vector5.Y = m * 16;
				if (vector3.X + 10f > vector5.X && vector3.X < vector5.X + 16f && vector3.Y + 10f > vector5.Y && vector3.Y < vector5.Y + 16f && AI_007_GrapplingHooks_CanTileBeLatchedOnTo(l, m) && !list.Contains(new Point(l, m)) && !player.IsBlacklistedForGrappling(new Point(l, m)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool AI_007_GrapplingHooks_CanTileBeLatchedOnTo(int x, int y)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile theTile = ((Tilemap)(ref Main.tile))[x, y];
		bool vanilla = Main.tileSolid[((Tile)(ref theTile)).TileType] || ((Tile)(ref theTile)).TileType == 314;
		vanilla &= ((Tile)(ref theTile)).HasUnactuatedTile;
		return ProjectileLoader.GrappleCanLatchOnTo(((ModProjectile)this).Projectile, Main.player[((ModProjectile)this).Projectile.owner], x, y) ?? vanilla;
	}
}
