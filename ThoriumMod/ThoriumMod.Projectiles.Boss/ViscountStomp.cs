using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;

namespace ThoriumMod.Projectiles.Boss;

public class ViscountStomp : ModProjectile
{
	public bool Spawned
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0] == 1f;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = (value ? 1f : 0f);
		}
	}

	public int Timer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public bool DoShake => ((ModProjectile)this).Projectile.ai[0] == 1f;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		if (!Spawned)
		{
			Spawned = true;
			SoundEngine.PlaySound(ref SoundID.Item69, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((ModProjectile)this).Projectile.timeLeft == 18)
		{
			((ModProjectile)this).Projectile.hostile = true;
			Point point = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).TopLeft);
			Point point2 = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).BottomRight);
			int width = ((Entity)((ModProjectile)this).Projectile).width;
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
					for (int k = 0; k < num4; k++)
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
						for (int l = 0; l < num4 - 1; l++)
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
			SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 2 && DoShake)
			{
				ScreenShakeSystem.AddScreenShake(new ScreenShake(16, 8f, ((Entity)((ModProjectile)this).Projectile).Center));
			}
			for (float num5 = 0f; num5 < 40f; num5 += 1f)
			{
				Vector2 value2 = Utils.RotatedBy(spinningpoint, (double)(num5 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
				Dust dust7 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 191, 0f, 0f, 100, default(Color), 1.5f);
				dust7.alpha = 0;
				if (!flag)
				{
					dust7.alpha = 50;
				}
				dust7.position = bottom + value2;
				Dust dust8 = dust7;
				dust8.velocity.Y = dust8.velocity.Y - 10f;
				Dust dust9 = dust7;
				dust9.velocity.X = dust9.velocity.X * 6f;
				dust7.noGravity = true;
			}
			if (!flag)
			{
				for (float num6 = 0f; num6 < 40f; num6 += 1f)
				{
					Vector2 value3 = Utils.RotatedBy(spinningpoint, (double)(num6 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
					Dust obj3 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 191, 0f, 0f, 100, default(Color), 1.35f);
					obj3.alpha = 100;
					obj3.position = bottom + value3;
					Dust dust11 = obj3;
					dust11.velocity.Y = dust11.velocity.Y - 5f;
					Dust dust12 = obj3;
					dust12.velocity.X = dust12.velocity.X * 8f;
					obj3.noGravity = true;
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 18)
		{
			((ModProjectile)this).Projectile.hostile = true;
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			((Entity)((ModProjectile)this).Projectile).width = 200;
			((Entity)((ModProjectile)this).Projectile).height = 100;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		}
	}
}
