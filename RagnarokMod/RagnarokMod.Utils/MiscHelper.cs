using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Utils;

public static class MiscHelper
{
	public static bool SolidTile(int i, int j)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return WorldGen.InWorld(i, j, 0) && SolidTile(((Tilemap)(ref Main.tile))[i, j]);
	}

	public static bool SolidTile(Tile t)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (t == (ArgumentException)null)
		{
			return false;
		}
		return ((Tile)(ref t)).HasTile && !((Tile)(ref t)).IsActuated && (Main.tileSolid[((Tile)(ref t)).TileType] || !Main.tileSolidTop[((Tile)(ref t)).TileType]);
	}

	public static bool IsOnStandableGround(in float startX, float y, int width, bool onlySolid = false)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (width <= 0)
		{
			throw new ArgumentException("width cannot be negative");
		}
		float num = startX;
		while (true)
		{
			Point point = Utils.ToTileCoordinates(new Vector2(num, y + 0.01f));
			if ((onlySolid && SolidTile(point.X, point.Y)) || SolidOrSolidTopTile(point.X, point.Y))
			{
				break;
			}
			num += 16f;
			if (num >= startX + (float)width)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsOnStandableGround(this Entity entity, float yOffset = 0f, bool onlySolid = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Vector2 bottomLeft = entity.BottomLeft;
		return IsOnStandableGround(in bottomLeft.X, entity.BottomLeft.Y + yOffset, entity.width, onlySolid);
	}

	public static bool SolidOrSolidTopTile(int i, int j)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return WorldGen.InWorld(i, j, 0) && SolidOrSolidTopTile(((Tilemap)(ref Main.tile))[i, j]);
	}

	public static bool SolidOrSolidTopTile(Tile t)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (t == (ArgumentException)null)
		{
			return false;
		}
		return ((Tile)(ref t)).HasTile && !((Tile)(ref t)).IsActuated && (Main.tileSolid[((Tile)(ref t)).TileType] || Main.tileSolidTop[((Tile)(ref t)).TileType]);
	}

	public static bool MatchBardItem(Item item, BardInstrumentType type)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ModItem modItem = item.ModItem;
		BardItem bardItem = (BardItem)(object)((modItem is BardItem) ? modItem : null);
		return bardItem != null && bardItem.InstrumentType == type;
	}

	public static bool CanHitLine(this Entity start, Entity end)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return CanHitLine(Utils.ToTileCoordinates(start.Center), Utils.ToTileCoordinates(end.Center));
	}

	public static bool CanHitLine(Vector2 start, Vector2 end)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return CanHitLine(Utils.ToTileCoordinates(start), Utils.ToTileCoordinates(end));
	}

	public static bool CanHitLine(Point start, Point end)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.InWorld(start.X, start.Y, 0) || !WorldGen.InWorld(end.X, end.Y, 0) || WorldGen.SolidTile3(Framing.GetTileSafely(start)))
		{
			return false;
		}
		int distX = Math.Abs(end.X - start.X);
		int distY = Math.Abs(end.Y - start.Y);
		int sign_x = Math.Sign(end.X - start.X);
		int sign_y = Math.Sign(end.Y - start.Y);
		int ix = 0;
		int iy = 0;
		while (ix < distX || iy < distY)
		{
			int xyDiff = ((1 + 2 * ix) * distY).CompareTo((1 + 2 * iy) * distX);
			if (xyDiff == 0)
			{
				int nextX = start.X + sign_x;
				int nextY = start.Y + sign_y;
				if (WorldGen.SolidTile3(Framing.GetTileSafely(nextX, start.Y)) || WorldGen.SolidTile3(Framing.GetTileSafely(start.X, nextY)))
				{
					return false;
				}
				start.X = nextX;
				start.Y = nextY;
				ix++;
				iy++;
			}
			else if (xyDiff < 0)
			{
				start.X += sign_x;
				ix++;
			}
			else
			{
				start.Y += sign_y;
				iy++;
			}
			if (WorldGen.SolidTile3(Framing.GetTileSafely(start)))
			{
				return false;
			}
		}
		return true;
	}

	public static IEnumerable<Player> GetPlayersInRange(Player player, float range)
	{
		float rangeSQ = range * range;
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((Entity)target).active && !target.dead && target != player && ((Entity)target).DistanceSQ(((Entity)player).Center) <= rangeSQ)
			{
				yield return target;
			}
		}
	}

	public static string TenToRoman(int number)
	{
		return number switch
		{
			1 => "I", 
			2 => "II", 
			3 => "III", 
			4 => "IV", 
			5 => "V", 
			6 => "VI", 
			7 => "VII", 
			8 => "VIII", 
			9 => "IX", 
			10 => "X", 
			_ => string.Empty, 
		};
	}

	public static void FullTooltipOveride(List<TooltipLine> tooltips, string newTooltip)
	{
		for (int index = 0; index < tooltips.Count; index++)
		{
			if (tooltips[index].Mod == "Terraria")
			{
				if (tooltips[index].Name == "Tooltip0")
				{
					TooltipLine tooltip = tooltips[index];
					tooltip.Text = newTooltip ?? "";
				}
				else if (tooltips[index].Name.Contains("Tooltip"))
				{
					tooltips[index].Hide();
				}
			}
		}
	}
}
