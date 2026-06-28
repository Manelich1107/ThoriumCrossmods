using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class RopePro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 20;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 20;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int i = ((ModProjectile)this).Projectile.oldPos.Length - 1; i >= 0; i--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[i] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(Color.White * 0.5f) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - i) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color, ((ModProjectile)this).Projectile.oldRot[i], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return false;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).position = Main.MouseWorld;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y)) * (float)((Entity)((ModProjectile)this).Projectile).direction * 0.02f;
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		Vector2 vector28 = Collision.TileCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).velocity, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, true, true, 1);
		bool flag9 = false;
		Tile val;
		if (vector28 != ((Entity)((ModProjectile)this).Projectile).velocity)
		{
			flag9 = true;
		}
		else
		{
			int num362 = (int)(((Entity)((ModProjectile)this).Projectile).Center.X + ((Entity)((ModProjectile)this).Projectile).velocity.X) / 16;
			int num363 = (int)(((Entity)((ModProjectile)this).Projectile).Center.Y + ((Entity)((ModProjectile)this).Projectile).velocity.Y) / 16;
			val = ((Tilemap)(ref Main.tile))[num362, num363];
			if (((Tile)(ref val)).HasTile)
			{
				val = ((Tilemap)(ref Main.tile))[num362, num363];
				if (((Tile)(ref val)).BottomSlope)
				{
					flag9 = true;
					((Entity)((ModProjectile)this).Projectile).position.Y = num363 * 16 + 16 + 8;
					((Entity)((ModProjectile)this).Projectile).position.X = num362 * 16 + 8;
				}
			}
		}
		if (!flag9)
		{
			return;
		}
		int num364 = 213;
		if (((ModProjectile)this).Projectile.type == 475)
		{
			num364 = 353;
		}
		if (((ModProjectile)this).Projectile.type == 506)
		{
			num364 = 366;
		}
		if (((ModProjectile)this).Projectile.type == 505)
		{
			num364 = 365;
		}
		int num365 = (int)(((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2)) / 16;
		int i = (int)(((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2)) / 16;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).position = ((Entity)projectile2).position + vector28;
		int num367 = 10;
		if (!Main.sectionManager.TileLoaded(num365, i))
		{
			return;
		}
		for (; Main.sectionManager.TileLoaded(num365, i); i++)
		{
			val = ((Tilemap)(ref Main.tile))[num365, i];
			if (!((Tile)(ref val)).HasTile)
			{
				break;
			}
			bool[] tileRope = Main.tileRope;
			val = ((Tilemap)(ref Main.tile))[num365, i];
			if (!tileRope[((Tile)(ref val)).TileType])
			{
				break;
			}
		}
		while (num367 > 0)
		{
			num367--;
			if (!Main.sectionManager.TileLoaded(num365, i))
			{
				break;
			}
			val = ((Tilemap)(ref Main.tile))[num365, i];
			if (((Tile)(ref val)).HasTile)
			{
				bool[] tileCut = Main.tileCut;
				val = ((Tilemap)(ref Main.tile))[num365, i];
				if (!tileCut[((Tile)(ref val)).TileType])
				{
					val = ((Tilemap)(ref Main.tile))[num365, i];
					if (((Tile)(ref val)).TileType != 165)
					{
						goto IL_0335;
					}
				}
				WorldGen.KillTile(num365, i, false, false, false);
				NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)num365, (float)i, 0f, 0, 0, 0);
			}
			goto IL_0335;
			IL_0335:
			val = ((Tilemap)(ref Main.tile))[num365, i];
			if (!((Tile)(ref val)).HasTile)
			{
				WorldGen.PlaceTile(num365, i, num364, false, false, -1, 0);
				NetMessage.SendData(17, -1, -1, (NetworkText)null, 1, (float)num365, (float)i, (float)num364, 0, 0, 0);
				((ModProjectile)this).Projectile.ai[1] += 1f;
			}
			else
			{
				num367 = 0;
			}
			i++;
		}
		((ModProjectile)this).Projectile.Kill();
	}
}
