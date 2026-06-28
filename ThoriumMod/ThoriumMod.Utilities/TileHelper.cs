using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Utilities;

internal static class TileHelper
{
	/// <summary>
	/// Fills the tile at the given coordinates with a given liquid type and amount. Syncs on the server if necessary.
	/// <br>Should only be invoked on non-clientside context</br>
	/// </summary>
	/// <param name="i"></param>
	/// <param name="j"></param>
	/// <param name="liquidType"></param>
	/// <param name="liquidAmount"></param>
	public static void FillLiquid(int i, int j, int liquidType, byte liquidAmount = byte.MaxValue)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!WorldGen.InWorld(i, j, 0))
		{
			return;
		}
		Tile tile = Framing.GetTileSafely(i, j);
		int liquidType2 = ((Tile)(ref tile)).LiquidType;
		int oldLiquid = ((Tile)(ref tile)).LiquidAmount;
		((Tile)(ref tile)).LiquidType = liquidType;
		((Tile)(ref tile)).LiquidAmount = liquidAmount;
		if (liquidType2 != ((Tile)(ref tile)).LiquidType || oldLiquid != ((Tile)(ref tile)).LiquidAmount)
		{
			WorldGen.SquareTileFrame(i, j, false);
			if (!WorldGen.gen && Main.netMode == 2)
			{
				NetMessage.sendWater(i, j);
			}
		}
	}

	/// <summary>
	/// Returns true if atleast <paramref name="maxCount" /> tiles in the given range (<paramref name="i" /> and <paramref name="j" /> are center, <paramref name="range" /> is how many tiles in each direction it checks) fullfill <paramref name="match" />.
	/// </summary>
	public static bool SurroundingsContain(int i, int j, int range, Func<Tile, bool> match, int maxCount = 1, int stepHorizontal = 1, int stepVertical = 1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int count = 0;
		for (int k = i - range; k <= i + range; k += stepHorizontal)
		{
			for (int l = j - range; l <= j + range; l += stepVertical)
			{
				if (!WorldGen.InWorld(k, l, 0))
				{
					continue;
				}
				Tile tile = Framing.GetTileSafely(k, l);
				if (((Tile)(ref tile)).HasTile && match(tile))
				{
					count++;
					if (count >= maxCount)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	/// <summary>
	/// Suitable for 3xX tiles. Make sure to check for the topmost layer of the tile (and if it's turned on) before calling this
	/// </summary>
	public static void CampfireSmoke(int i, int j)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.gamePaused && ((Game)Main.instance).IsActive && (!Lighting.UpdateEveryFrame || Utils.NextBool(Main.rand, 4)) && (!Main.drawToScreen || Utils.NextBool(Main.rand, 4)) && Utils.NextBool(Main.rand, 3))
		{
			Tile tile = ((Tilemap)(ref Main.tile))[i, j];
			Dust dust = Dust.NewDustDirect(new Vector2((float)(i * 16 + 2), (float)(j * 16 - 4)), 4, 8, 31, 0f, 0f, 100, default(Color), 1f);
			if (((Tile)(ref tile)).TileFrameX == 0)
			{
				dust.position.X += Main.rand.Next(8);
			}
			if (((Tile)(ref tile)).TileFrameX == 36)
			{
				dust.position.X -= Main.rand.Next(8);
			}
			dust.alpha += Main.rand.Next(100);
			dust.velocity *= 0.2f;
			dust.velocity.Y -= 0.5f + (float)Main.rand.Next(10) * 0.1f;
			dust.fadeIn = 0.5f + (float)Main.rand.Next(10) * 0.1f;
		}
	}

	/// <summary>
	/// Adaptation of vanilla forest tree shake drops, with some insertions for custom stuff
	/// </summary>
	public static void ShakeForestTree(int x, int y, int[] fruits = null, Func<int, int, bool> custom = null)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		if (Main.getGoodWorld && Utils.NextBool(WorldGen.genRand, 17))
		{
			Projectile.NewProjectile(WorldGen.GetItemSource_FromTreeShake(x, y), (float)(x * 16), (float)(y * 16), (float)Main.rand.Next(-100, 101) * 0.002f, 0f, 28, 0, 0f, Main.myPlayer, 16f, 16f, 0f);
		}
		else if (Utils.NextBool(WorldGen.genRand, 300))
		{
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, 832, 1, false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 300))
		{
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, 933, 1, false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 1000))
		{
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, 4366, 1, false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 7))
		{
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, 27, WorldGen.genRand.Next(1, 3), false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 35) && Main.halloween)
		{
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, 1809, WorldGen.genRand.Next(1, 3), false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 12))
		{
			int dropItem = 0;
			Tile val = ((Tilemap)(ref Main.tile))[x, y];
			TileLoader.DropTreeWood((int)((Tile)(ref val)).TileType, ref dropItem);
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, dropItem, WorldGen.genRand.Next(1, 4), false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 20))
		{
			int type = 71;
			int num2 = WorldGen.genRand.Next(50, 100);
			if (Utils.NextBool(WorldGen.genRand, 30))
			{
				type = 73;
				num2 = 1;
				if (Utils.NextBool(WorldGen.genRand, 5))
				{
					num2++;
				}
				if (Utils.NextBool(WorldGen.genRand, 10))
				{
					num2++;
				}
			}
			else if (Utils.NextBool(WorldGen.genRand, 10))
			{
				type = 72;
				num2 = WorldGen.genRand.Next(1, 21);
				if (Utils.NextBool(WorldGen.genRand, 3))
				{
					num2 += WorldGen.genRand.Next(1, 21);
				}
				if (Utils.NextBool(WorldGen.genRand, 4))
				{
					num2 += WorldGen.genRand.Next(1, 21);
				}
			}
			Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, type, num2, false, 0, false, false);
		}
		else if (Utils.NextBool(WorldGen.genRand, 15))
		{
			int type2 = WorldGen.genRand.Next(5) switch
			{
				0 => 74, 
				1 => 297, 
				2 => 298, 
				3 => 299, 
				_ => 538, 
			};
			if (Player.GetClosestRollLuck(x, y, NPC.goldCritterChance) == 0f)
			{
				type2 = ((!Utils.NextBool(WorldGen.genRand, 2)) ? 539 : 442);
			}
			NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, type2, 0, 0f, 0f, 0f, 0f, 255);
		}
		else if (Utils.NextBool(WorldGen.genRand, 50) && !Main.dayTime)
		{
			NPC obj = Main.npc[NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 611, 0, 0f, 0f, 0f, 0f, 255)];
			((Entity)obj).velocity.Y = 1f;
			obj.netUpdate = true;
		}
		else if (Utils.NextBool(WorldGen.genRand, 40) && !Main.dayTime && Main.halloween)
		{
			NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 301, 0, 0f, 0f, 0f, 0f, 255);
		}
		else
		{
			if (custom != null && custom(x, y))
			{
				return;
			}
			if (Utils.NextBool(WorldGen.genRand, 20) && !Main.raining && !NPC.TooWindyForButterflies && Main.dayTime)
			{
				int type5 = 356;
				if (Player.GetClosestRollLuck(x, y, NPC.goldCritterChance) == 0f)
				{
					type5 = 444;
				}
				NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, type5, 0, 0f, 0f, 0f, 0f, 255);
			}
			else if (Utils.NextBool(WorldGen.genRand, 50))
			{
				Point point = default(Point);
				for (int l = 0; l < 5; l++)
				{
					((Point)(ref point))._002Ector(x + Main.rand.Next(-2, 2), y - 1 + Main.rand.Next(-2, 2));
					int type6 = ((Player.GetClosestRollLuck(x, y, NPC.goldCritterChance) != 0f) ? Utils.NextFromList<short>(Main.rand, new short[3] { 74, 297, 298 }) : 442);
					NPC obj2 = Main.npc[NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), point.X * 16, point.Y * 16, type6, 0, 0f, 0f, 0f, 0f, 255)];
					((Entity)obj2).velocity = Utils.NextVector2CircularEdge(Main.rand, 3f, 3f);
					obj2.netUpdate = true;
				}
			}
			else if (fruits != null && fruits.Length != 0 && Utils.NextBool(WorldGen.genRand, 12))
			{
				Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 16, 16, Utils.Next<int>(Main.rand, fruits), 1, false, 0, false, false);
			}
		}
	}

	/// <summary>
	/// Called in <see cref="M:Terraria.ModLoader.ModTile.PostSetupTileMerge" />, useful for mimicking the <see cref="F:Terraria.Main.tileMerge" /> of another tile.
	/// <br />This does not cover other merge related fields!
	/// </summary>
	/// <param name="type">The type of the tile</param>
	/// <param name="typeToInherit">The type of the tile to inherit merge behavior of</param>
	public static void InheritMerge(int type, int typeToInherit)
	{
		for (int i = 0; i < TileLoader.TileCount; i++)
		{
			if (Main.tileMerge[typeToInherit][i])
			{
				Main.tileMerge[type][i] = true;
			}
			if (Main.tileMerge[i][typeToInherit])
			{
				Main.tileMerge[i][type] = true;
			}
		}
	}

	/// <summary>
	/// Called in <see cref="M:Terraria.ModLoader.ModBlockType.SetStaticDefaults" />, sets <see cref="F:Terraria.Main.tileMerge" /> both ways
	/// </summary>
	/// <param name="type1"></param>
	/// <param name="type2"></param>
	public static void MergeTwoWay(int type1, int type2)
	{
		Main.tileMerge[type1][type2] = true;
		Main.tileMerge[type2][type1] = true;
	}

	/// <summary>
	/// Atttempts to find the top-left corner of a multitile at location (<paramref name="x" />, <paramref name="y" />)
	/// </summary>
	/// <param name="x">The tile X-coordinate</param>
	/// <param name="y">The tile Y-coordinate</param>
	/// <returns>The tile location of the multitile's top-left corner, or the input location if no tile is present or the tile is not part of a multitile</returns>
	public static Point16 GetTopLeftTileInMultitile(int x, int y)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[x, y];
		int frameX = 0;
		int frameY = 0;
		if (((Tile)(ref tile)).HasTile)
		{
			int style = 0;
			int alt = 0;
			TileObjectData.GetTileInfo(tile, ref style, ref alt);
			TileObjectData data = TileObjectData.GetTileData((int)((Tile)(ref tile)).TileType, style, alt);
			if (data != null)
			{
				int size = 16 + data.CoordinatePadding;
				frameX = ((Tile)(ref tile)).TileFrameX % (size * data.Width) / size;
				frameY = ((Tile)(ref tile)).TileFrameY % (size * data.Height) / size;
			}
		}
		return new Point16(x - frameX, y - frameY);
	}

	/// <summary>
	/// Uses <seealso cref="M:ThoriumMod.Utilities.TileHelper.GetTopLeftTileInMultitile(System.Int32,System.Int32)" /> to try to get the entity bound to the multitile at (<paramref name="i" />, <paramref name="j" />).
	/// </summary>
	/// <typeparam name="T">The type to get the entity as</typeparam>
	/// <param name="i">The tile X-coordinate</param>
	/// <param name="j">The tile Y-coordinate</param>
	/// <param name="entity">The found <typeparamref name="T" /> instance, if there was one.</param>
	/// <returns><see langword="true" /> if there was a <typeparamref name="T" /> instance, or <see langword="false" /> if there was no entity present OR the entity was not a <typeparamref name="T" /> instance.</returns>
	public static bool TryGetTileEntityAs<T>(int i, int j, out T entity) where T : TileEntity
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Point16 origin = GetTopLeftTileInMultitile(i, j);
		if (TileEntity.ByPosition.TryGetValue(origin, out var existing))
		{
			T existingAsT = (T)(object)((existing is T) ? existing : null);
			if (existingAsT != null)
			{
				entity = existingAsT;
				return true;
			}
		}
		entity = default(T);
		return false;
	}
}
