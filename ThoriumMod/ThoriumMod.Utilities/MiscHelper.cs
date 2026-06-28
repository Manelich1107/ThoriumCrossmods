using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.Items;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Utilities;

internal static class MiscHelper
{
	public static void SetDefaults(this Item item, int type, int stack, bool noMatCheck = false)
	{
		item.SetDefaults(type, noMatCheck, (ItemVariant)null);
		item.stack = stack;
	}

	/// <summary>
	/// Broadcasts a message associated with the given localization key (automatically prefixed with "Mods.ThoriumMod.Announcements.") in a given color.
	/// </summary>
	/// <param name="key">The localization key of the massage.</param>
	/// <param name="color">The color of the message.</param>
	/// <param name="substitutions">The args for formatting.</param>
	public static void ThoriumChatMessage(string key, Color color, params string[] substitutions)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		key = "Mods.ThoriumMod.Announcements." + key;
		if (Main.netMode == 2)
		{
			string text = key;
			object[] array = substitutions;
			ChatHelper.BroadcastChatMessage(NetworkText.FromKey(text, array), color, -1);
		}
		else if (Main.netMode == 0)
		{
			string text2 = key;
			object[] array = substitutions;
			Main.NewText((object)Language.GetTextValue(text2, array), (Color?)color);
		}
	}

	/// <inheritdoc cref="M:ThoriumMod.Utilities.MiscHelper.ThoriumChatMessage(System.String,Microsoft.Xna.Framework.Color,System.String[])" />
	public static void ThoriumChatMessage(string key, Color color)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		key = "Mods.ThoriumMod.Announcements." + key;
		if (Main.netMode == 2)
		{
			ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key, Array.Empty<object>()), color, -1);
		}
		else if (Main.netMode == 0)
		{
			Main.NewText((object)Language.GetTextValue(key), (Color?)color);
		}
	}

	/// <summary>
	/// Calculates the squared distance between a rectangle and a Vector2 point.
	/// </summary>
	/// <param name="rectangle">The rectangle.</param>
	/// <param name="point">The point to measure the distance to.</param>
	public static float DistanceSQ(this Rectangle rectangle, Vector2 point)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.FloatIntersect((float)((Rectangle)(ref rectangle)).Left, (float)((Rectangle)(ref rectangle)).Top, (float)rectangle.Width, (float)rectangle.Height, point.X, point.Y, 0f, 0f))
		{
			return 0f;
		}
		if (point.X >= (float)((Rectangle)(ref rectangle)).Left && point.X <= (float)((Rectangle)(ref rectangle)).Right)
		{
			if (!(point.Y < (float)((Rectangle)(ref rectangle)).Top))
			{
				return (point.Y - (float)((Rectangle)(ref rectangle)).Bottom) * (point.Y - (float)((Rectangle)(ref rectangle)).Bottom);
			}
			return ((float)((Rectangle)(ref rectangle)).Top - point.Y) * ((float)((Rectangle)(ref rectangle)).Top - point.Y);
		}
		if (point.Y >= (float)((Rectangle)(ref rectangle)).Top && point.Y <= (float)((Rectangle)(ref rectangle)).Bottom)
		{
			if (!(point.X < (float)((Rectangle)(ref rectangle)).Left))
			{
				return (point.X - (float)((Rectangle)(ref rectangle)).Right) * (point.X - (float)((Rectangle)(ref rectangle)).Right);
			}
			return ((float)((Rectangle)(ref rectangle)).Left - point.X) * ((float)((Rectangle)(ref rectangle)).Left - point.X);
		}
		if (point.X < (float)((Rectangle)(ref rectangle)).Left)
		{
			if (!(point.Y < (float)((Rectangle)(ref rectangle)).Top))
			{
				return Vector2.DistanceSquared(point, Utils.BottomLeft(rectangle));
			}
			return Vector2.DistanceSquared(point, Utils.TopLeft(rectangle));
		}
		if (!(point.Y < (float)((Rectangle)(ref rectangle)).Top))
		{
			return Vector2.DistanceSquared(point, Utils.BottomRight(rectangle));
		}
		return Vector2.DistanceSquared(point, Utils.TopRight(rectangle));
	}

	/// <summary>
	/// Checks if there is line of sight (no solid tiles) between two entities.
	/// Made because vanilla Collision.CanHit seems unreliable.
	/// </summary>
	/// <param name="start">The first entity.</param>
	/// <param name="end">The second entity.</param>
	public static bool CanHitLine(this Entity start, Entity end)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return CanHitLine(Utils.ToTileCoordinates(start.Center), Utils.ToTileCoordinates(end.Center));
	}

	/// <summary>
	/// Checks if there is line of sight (no solid tiles) between the start and end vector coordinates.
	/// Made because vanilla Collision.CanHit seems unreliable.
	/// </summary>
	/// <param name="start">The starting vector.</param>
	/// <param name="end">The end vector.</param>
	public static bool CanHitLine(Vector2 start, Vector2 end)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CanHitLine(Utils.ToTileCoordinates(start), Utils.ToTileCoordinates(end));
	}

	/// <summary>
	/// Checks if there is line of sight (no solid tiles) between the start and end point coordinates.
	/// Made because vanilla Collision.CanHit seems unreliable.
	/// </summary>
	/// <param name="start">The starting point.</param>
	/// <param name="end">The end point.</param>
	public static bool CanHitLine(Point start, Point end)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.InWorld(start.X, start.Y, 0) || !WorldGen.InWorld(end.X, end.Y, 0) || WorldGen.SolidTile3(Framing.GetTileSafely(start)))
		{
			return false;
		}
		int distX = Math.Abs(end.X - start.X);
		int distY = Math.Abs(end.Y - start.Y);
		int sign_x = ((end.X - start.X > 0) ? 1 : (-1));
		int sign_y = ((end.Y - start.Y > 0) ? 1 : (-1));
		int ix = 0;
		int iy = 0;
		while (ix < distX || iy < distY)
		{
			int xyDiff = ((1 + 2 * ix) * distY).CompareTo((1 + 2 * iy) * distX);
			if (xyDiff == 0)
			{
				if (WorldGen.SolidTile3(Framing.GetTileSafely(start.X + sign_x, start.Y)) || WorldGen.SolidTile3(Framing.GetTileSafely(start.X, start.Y + sign_y)))
				{
					return false;
				}
				start.X += sign_x;
				start.Y += sign_y;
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

	/// <summary>
	/// If any of the tiles right below this are standable, return true
	/// </summary>
	public static bool IsOnStandableGround(in float startX, float y, int width, bool onlySolid = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (width <= 0)
		{
			throw new ArgumentException("width cannot be negative");
		}
		float fx = startX;
		do
		{
			Point point = Utils.ToTileCoordinates(new Vector2(fx, y + 0.01f));
			if ((onlySolid && SolidTile(point.X, point.Y)) || SolidOrSolidTopTile(point.X, point.Y))
			{
				return true;
			}
			fx += 16f;
		}
		while (fx < startX + (float)width);
		return false;
	}

	/// <inheritdoc cref="M:ThoriumMod.Utilities.MiscHelper.IsOnStandableGround(System.Single@,System.Single,System.Int32,System.Boolean)" />
	public static bool IsOnStandableGround(this Entity entity, float yOffset = 0f, bool onlySolid = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 bottomLeft = entity.BottomLeft;
		return IsOnStandableGround(in bottomLeft.X, entity.BottomLeft.Y + yOffset, entity.width, onlySolid);
	}

	public static bool SolidTile(int i, int j)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (WorldGen.InWorld(i, j, 0))
		{
			return SolidTile(((Tilemap)(ref Main.tile))[i, j]);
		}
		return false;
	}

	public static bool SolidTile(Tile t)
	{
		if (!((Tile)(ref t)).HasTile || ((Tile)(ref t)).IsActuated)
		{
			return false;
		}
		if (Main.tileSolid[((Tile)(ref t)).TileType])
		{
			return !Main.tileSolidTop[((Tile)(ref t)).TileType];
		}
		return false;
	}

	public static bool SolidOrSolidTopTile(int i, int j)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (WorldGen.InWorld(i, j, 0))
		{
			return SolidOrSolidTopTile(((Tilemap)(ref Main.tile))[i, j]);
		}
		return false;
	}

	public static bool SolidOrSolidTopTile(Tile t)
	{
		if (!((Tile)(ref t)).HasTile || ((Tile)(ref t)).IsActuated)
		{
			return false;
		}
		if (!Main.tileSolid[((Tile)(ref t)).TileType])
		{
			return Main.tileSolidTop[((Tile)(ref t)).TileType];
		}
		return true;
	}

	/// <summary>
	/// Converts numbers from 1 to 10 into roman numbers. Will return an empty string if outside of that range
	/// </summary>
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

	/// <summary>
	/// Converts a knockback value into text like "Weak knockback"
	/// </summary>
	public static LocalizedText KnockbackToText(float knockback)
	{
		if (knockback == 0f)
		{
			return Lang.tip[14];
		}
		if (knockback <= 1.5f)
		{
			return Lang.tip[15];
		}
		if (knockback <= 3f)
		{
			return Lang.tip[16];
		}
		if (knockback <= 4f)
		{
			return Lang.tip[17];
		}
		if (knockback <= 6f)
		{
			return Lang.tip[18];
		}
		if (knockback <= 7f)
		{
			return Lang.tip[19];
		}
		if (knockback <= 9f)
		{
			return Lang.tip[20];
		}
		if (knockback <= 11f)
		{
			return Lang.tip[21];
		}
		return Lang.tip[22];
	}

	/// <summary>
	/// Logs a message in the respective log (client or server). Optionally, displays it in the respective output (chat or console)
	/// </summary>
	/// <param name="message">The message</param>
	/// <param name="chat">If true, displays the message in the respective output</param>
	public static void Log(object message, bool chat = false)
	{
		string msg = message.ToString();
		((Mod)ThoriumMod.mod).Logger.Info((object)msg);
		if (chat)
		{
			if (Main.netMode == 2)
			{
				Console.WriteLine(msg);
			}
			else
			{
				Main.NewText(msg, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			}
		}
	}

	/// <summary>
	/// Modify the velocity (that has the direction from position to targetPos) of something that is affected by gravity in a way that it will still reach targetPos
	/// <br>Note: This might increase the length of velocity depending on how much correction was needed, use offsetCap to limit it.</br>
	/// </summary>
	/// <param name="position">Starting location</param>
	/// <param name="targetPos">Target location</param>
	/// <param name="gravity">Gravity applied to velocity.Y</param>
	/// <param name="velocity">Starting velocity</param>
	/// <param name="ticksWithoutGravity">Amount of initial ticks that velocity should NOT be updated by gravity</param>
	/// <param name="terminalCap">Terminal velocity.Y</param>
	/// <param name="factor">Multiplier for final correction to velocity. 1f == perfect, 0f == none</param>
	public static void ModifyVelocityForGravity(Vector2 position, Vector2 targetPos, in float gravity, ref Vector2 velocity, int ticksWithoutGravity = 0, float terminalCap = 16f, float factor = 1f, float offsetCap = 2.5f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		int ticksToReachX = (int)((targetPos - position).X / velocity.X);
		float traversedDistanceY = 0f;
		float traversedDistanceYNoGravity = 0f;
		float velocityYWithGravity = velocity.Y;
		for (int i = 0; i < ticksToReachX; i++)
		{
			if (i >= ticksWithoutGravity)
			{
				velocityYWithGravity += gravity;
				if (velocityYWithGravity > terminalCap)
				{
					velocityYWithGravity = terminalCap;
				}
			}
			traversedDistanceY += velocityYWithGravity;
			traversedDistanceYNoGravity += velocity.Y;
		}
		float velocityYOffset = (traversedDistanceY - traversedDistanceYNoGravity) / (float)ticksToReachX;
		velocityYOffset = Math.Min(velocityYOffset, offsetCap);
		velocity.Y -= factor * velocityYOffset;
	}

	/// <summary>
	/// Call this to offset <paramref name="desiredPosition" /> towards <paramref name="origin" /> until the former is not obstructed by tiles
	/// </summary>
	/// <param name="origin">The starting position</param>
	/// <param name="desiredPosition">The final position that may be within tiles</param>
	public static void ModifyPositionForUnstuckTowardsOrigin(Vector2 origin, ref Vector2 desiredPosition)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		Vector2 directionToOrigin = Utils.SafeNormalize(origin - desiredPosition, Vector2.Zero);
		if (directionToOrigin == Vector2.Zero)
		{
			return;
		}
		Vector2 size = default(Vector2);
		((Vector2)(ref size))._002Ector(16f);
		Vector2 topLeft = desiredPosition - size / 2f;
		while (Collision.SolidCollision(topLeft, (int)size.X, (int)size.Y))
		{
			topLeft += directionToOrigin * 8f;
			Vector2 val = topLeft - origin;
			if (((Vector2)(ref val)).LengthSquared() < 256f)
			{
				desiredPosition = origin;
				return;
			}
		}
		desiredPosition = topLeft + size / 2f;
	}

	/// <summary>
	/// Returns all points (in tile coordinates) that represent a tile in a cluster of tiles ("vein") of the same tile (or wall) type as the tile at the specified coordinates
	/// </summary>
	/// <param name="point">The origin point, will be included in the final result</param>
	/// <param name="tileCountMax">The maximum amount of tiles to scan</param>
	/// <param name="count">The amount of tiles in the cluster</param>
	/// <param name="tileOrWallType">If tile type should be checked. false for wall type</param>
	public static IEnumerable<Point> GetClusterPositions(Point point, int tileCountMax, out int count, bool tileOrWallType = true)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Queue<Point> queue = new Queue<Point>();
		Queue<Point> filled = new Queue<Point>();
		queue.Enqueue(point);
		int[] xx = new int[4] { 0, 1, 0, -1 };
		int[] yy = new int[4] { -1, 0, 1, 0 };
		Tile originalPoint = ((Tilemap)(ref Main.tile))[point];
		int tileType = ((Tile)(ref originalPoint)).TileType;
		int wallType = ((Tile)(ref originalPoint)).WallType;
		Point checkPoint = default(Point);
		while (queue.Count > 0 && filled.Count < tileCountMax)
		{
			Point currentPoint = queue.Dequeue();
			if (filled.Contains(currentPoint))
			{
				continue;
			}
			filled.Enqueue(currentPoint);
			for (int i = 0; i < 4; i++)
			{
				int offX = xx[i];
				int offY = yy[i];
				((Point)(ref checkPoint))._002Ector(currentPoint.X + offX, currentPoint.Y + offY);
				int x = checkPoint.X;
				int y = checkPoint.Y;
				if (WorldGen.InWorld(x, y, 0) && !queue.Contains(checkPoint) && !filled.Contains(checkPoint))
				{
					Tile checkTile = ((Tilemap)(ref Main.tile))[checkPoint];
					if ((tileOrWallType && ((Tile)(ref checkTile)).HasTile && ((Tile)(ref checkTile)).TileType == tileType) || (!tileOrWallType && ((Tile)(ref checkTile)).WallType == wallType))
					{
						queue.Enqueue(checkPoint);
					}
				}
			}
		}
		count = filled.Count;
		return filled;
	}

	public static int ToTicks(int minutes = 0, int seconds = 0)
	{
		return minutes * 60 * 60 + seconds * 60;
	}

	public static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list)
	{
		return GetPermutations(list, list.Count());
	}

	public static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list, int length)
	{
		if (length == 1)
		{
			return list.Select((T t) => new T[1] { t });
		}
		return GetPermutations(list, length - 1).SelectMany((IEnumerable<T> t) => list.Where((T e) => !t.Contains(e)), (IEnumerable<T> t1, T t2) => t1.Concat(new T[1] { t2 }));
	}

	/// <summary>
	/// Cycles the given enum value incrementally. If a range is specified via <paramref name="start" /> and <paramref name="end" />, 
	/// cycling is constrained to that range. If no range is specified, the entire enum is cycled.
	/// </summary>
	/// <typeparam name="T">The enum type.</typeparam>
	/// <param name="enumValue">The current enum value to cycle.</param>
	/// <param name="start">Optional starting point for the cycle range.</param>
	/// <param name="end">Optional ending point for the cycle range.</param>
	/// <exception cref="T:System.ArgumentException">Thrown if <paramref name="start" /> or <paramref name="end" /> is not part of the enum.</exception>
	public static void CycleEnum<T>(ref T enumValue, T? start = null, T? end = null) where T : struct, Enum
	{
		T[] enumValues = Enum.GetValues<T>();
		int startIndex = (start.HasValue ? Array.IndexOf(enumValues, start.Value) : 0);
		int endIndex = (end.HasValue ? Array.IndexOf(enumValues, end.Value) : (enumValues.Length - 1));
		if (startIndex == -1 || endIndex == -1)
		{
			throw new ArgumentException("Start or end value is not a valid enum member.");
		}
		int currentIndex = Array.IndexOf(enumValues, enumValue);
		if (currentIndex == -1)
		{
			throw new ArgumentException("enumValue is not a valid enum member.");
		}
		currentIndex = ((currentIndex >= endIndex) ? startIndex : (currentIndex + 1));
		enumValue = enumValues[currentIndex];
	}

	/// <summary>
	/// Checks for the rarity assigned by <paramref name="attempt" /> with regards to the higher rarity tiers NOT being set.
	/// <br>This matches vanilla in most behaviors</br>
	/// </summary>
	/// <param name="attempt"></param>
	/// <param name="common"></param>
	/// <param name="uncommon"></param>
	/// <param name="rare"></param>
	/// <param name="veryrare"></param>
	/// <param name="legendary"></param>
	/// <returns></returns>
	public static bool FishingRarityExclusive(this FishingAttempt attempt, bool common = false, bool uncommon = false, bool rare = false, bool veryrare = false, bool legendary = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (legendary)
		{
			return attempt.legendary;
		}
		if (veryrare)
		{
			if (attempt.veryrare)
			{
				return !attempt.legendary;
			}
			return false;
		}
		if (rare)
		{
			if (attempt.rare && !attempt.veryrare)
			{
				return !attempt.legendary;
			}
			return false;
		}
		if (uncommon)
		{
			if (attempt.uncommon && !attempt.rare && !attempt.veryrare)
			{
				return !attempt.legendary;
			}
			return false;
		}
		if (common)
		{
			if (attempt.common && !attempt.uncommon && !attempt.rare && !attempt.veryrare)
			{
				return !attempt.legendary;
			}
			return false;
		}
		return false;
	}
}
