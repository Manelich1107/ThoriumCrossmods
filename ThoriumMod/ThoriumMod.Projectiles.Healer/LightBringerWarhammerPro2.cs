using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class LightBringerWarhammerPro2 : ThoriumProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 16;
		((Entity)((ModProjectile)this).Projectile).height = 16;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 35;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = Utils.ToDirectionInt(((Entity)target).Center.X >= ((Entity)player).Center.X);
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetThoriumPlayer().darkAura)
		{
			target.AddBuff(153, 180, false);
		}
		if (!target.IsHostile())
		{
			return;
		}
		for (int k = 0; k < 255; k++)
		{
			Player other = Main.player[k];
			if (((Entity)other).active && !other.dead && other != player && other.statLife < other.statLifeMax2 && ((Entity)other).DistanceSQ(((Entity)((ModProjectile)this).Projectile).Center) < 62500f)
			{
				other.GetThoriumPlayer().SetLifeRecoveryEffect(LifeRecoveryEffectType.Generic, 300, request: true);
			}
		}
	}

	public override void AI()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int dustColor = 87;
		float add = 0f;
		if (player.GetThoriumPlayer().darkAura)
		{
			dustColor = 173;
			add = 8f;
		}
		if (((ModProjectile)this).Projectile.timeLeft == 18)
		{
			((ModProjectile)this).Projectile.friendly = true;
			Point point = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).TopLeft);
			Point point2 = Utils.ToTileCoordinates(((Entity)((ModProjectile)this).Projectile).BottomRight);
			_ = point.X / 2;
			_ = point2.X / 2;
			int width = ((Entity)((ModProjectile)this).Projectile).width;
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
				SoundEngine.PlaySound(ref SoundID.Item14, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
				for (float num5 = 0f; num5 < 40f; num5 += 1f)
				{
					Vector2 value2 = Utils.RotatedBy(spinningpoint, (double)(num5 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
					Dust dust7 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustColor, 0f, 0f, 0, default(Color), 1.25f);
					dust7.alpha = 0;
					if (!flag)
					{
						dust7.alpha = 50;
					}
					dust7.position = bottom + value2;
					Dust dust8 = dust7;
					dust8.velocity.Y = dust8.velocity.Y - (9f + add);
					Dust dust9 = dust7;
					dust9.velocity.X = dust9.velocity.X * (5f + add);
					dust7.noGravity = true;
				}
				if (!flag)
				{
					for (float num6 = 0f; num6 < 40f; num6 += 1f)
					{
						Vector2 value3 = Utils.RotatedBy(spinningpoint, (double)(num6 * ((float)Math.PI * 2f) / 25f), default(Vector2)) * value;
						Dust obj3 = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustColor, 0f, 0f, 0, default(Color), 1.25f);
						obj3.alpha = 100;
						obj3.position = bottom + value3;
						Dust dust11 = obj3;
						dust11.velocity.Y = dust11.velocity.Y - (5f + add);
						Dust dust12 = obj3;
						dust12.velocity.X = dust12.velocity.X * (7f + add);
						obj3.noGravity = true;
					}
				}
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 18)
		{
			((ModProjectile)this).Projectile.friendly = true;
			((Entity)((ModProjectile)this).Projectile).velocity.X = 0f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 0f;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.alpha = 255;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X + (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y + (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
			((Entity)((ModProjectile)this).Projectile).width = 125;
			((Entity)((ModProjectile)this).Projectile).height = 125;
			((Entity)((ModProjectile)this).Projectile).position.X = ((Entity)((ModProjectile)this).Projectile).position.X - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
			((Entity)((ModProjectile)this).Projectile).position.Y = ((Entity)((ModProjectile)this).Projectile).position.Y - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		}
	}
}
