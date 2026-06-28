using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Dusts;

namespace ThoriumMod.Projectiles;

public class BloodGloryPro6 : ModProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 12;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)target).Center.X >= ((Entity)player).Center.X);
	}

	public override void AI()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft == 11)
		{
			for (int k = 0; k < 15; k++)
			{
				Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-8, -4), 50, default(Color), 1f);
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft == 10)
		{
			((ModProjectile)this).Projectile.friendly = true;
			Point point = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).TopLeft);
			Point point2 = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).BottomRight);
			_ = point.X / 2;
			_ = point2.X / 2;
			int width = 4;
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 20f)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
			if (((ModProjectile)this).Projectile.ai[0] == 1f)
			{
				bool flag = false;
				int num3 = 2;
				for (int i = point.X; i <= point2.X; i++)
				{
					for (int j = point.Y; j <= point2.Y; j++)
					{
						if (!(((Entity)((ModProjectile)this).Projectile).DistanceSQ(new Vector2((float)i, (float)j) * 16f) <= (float)(width * width)))
						{
							continue;
						}
						Tile tileSafely = Framing.GetTileSafely(i, j);
						if (!((Tile)(ref tileSafely)).HasTile || !Main.tileSolid[((Tile)(ref tileSafely)).TileType] || Main.tileSolidTop[((Tile)(ref tileSafely)).TileType] || Main.tileFrameImportant[((Tile)(ref tileSafely)).TileType])
						{
							continue;
						}
						Tile tileSafely2 = Framing.GetTileSafely(i, j - 1);
						if (((Tile)(ref tileSafely2)).HasTile && Main.tileSolid[((Tile)(ref tileSafely2)).TileType] && !Main.tileSolidTop[((Tile)(ref tileSafely2)).TileType])
						{
							continue;
						}
						int num4 = WorldGen.KillTile_GetTileDustAmount(true, tileSafely, i, j) * 4;
						for (int l = 0; l < num4; l++)
						{
							Dust dust2;
							Dust obj = (dust2 = Main.dust[WorldGen.KillTile_MakeTileDust(i, j, tileSafely)]);
							dust2.velocity.Y = dust2.velocity.Y - (1f + (float)num3 * 1.5f);
							Dust dust3 = obj;
							dust3.velocity.Y = dust3.velocity.Y * Utils.NextFloat(Main.rand);
							obj.scale += (float)num3 * 0.03f;
						}
						if (num3 >= 2)
						{
							for (int m = 0; m < num4 - 1; m++)
							{
								Dust dust5;
								Dust obj2 = (dust5 = Main.dust[WorldGen.KillTile_MakeTileDust(i, j, tileSafely)]);
								dust5.velocity.Y = dust5.velocity.Y - (0.5f + (float)num3);
								Dust dust6 = obj2;
								dust6.velocity.Y = dust6.velocity.Y * Utils.NextFloat(Main.rand);
							}
						}
						if (num4 > 0)
						{
							flag = true;
						}
					}
				}
				Vector2 bottom = ((Entity)((ModProjectile)this).Projectile).Bottom;
				Vector2 spinningpoint = default(Vector2);
				((Vector2)(ref spinningpoint))._002Ector(7f, 0f);
				Vector2 value = default(Vector2);
				((Vector2)(ref value))._002Ector(1f, 0.7f);
				for (float num5 = 0f; num5 < 40f; num5 += 1f)
				{
					Vector2 value2 = Utils.RotatedBy(spinningpoint, (double)(num5 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
					Dust dust7 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 0, 0f, 0f, 0, default(Color), 1.25f);
					dust7.alpha = 0;
					if (!flag)
					{
						dust7.alpha = 50;
					}
					dust7.position = bottom + value2;
					Dust dust8 = dust7;
					dust8.velocity.Y = dust8.velocity.Y - 8f;
					Dust dust9 = dust7;
					dust9.velocity.X = dust9.velocity.X * 3f;
					dust7.noGravity = true;
				}
				if (!flag)
				{
					for (float num6 = 0f; num6 < 40f; num6 += 1f)
					{
						Vector2 value3 = Utils.RotatedBy(spinningpoint, (double)(num6 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
						Dust obj3 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 0, 0f, 0f, 0, default(Color), 1.25f);
						obj3.alpha = 100;
						obj3.position = bottom + value3;
						Dust dust11 = obj3;
						dust11.velocity.Y = dust11.velocity.Y - 4f;
						Dust dust12 = obj3;
						dust12.velocity.X = dust12.velocity.X * 5f;
						obj3.noGravity = true;
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 11)
		{
			((ModProjectile)this).Projectile.friendly = true;
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			((Entity)((ModProjectile)this).Projectile).width = 100;
			((Entity)((ModProjectile)this).Projectile).height = 100;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		}
	}
}
