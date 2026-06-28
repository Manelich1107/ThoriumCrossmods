using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.NPCs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class ThoriumGlobalTile : GlobalTile
{
	public static HashSet<int> MakesBottomAnchorsUnbreakable { get; private set; }

	public override void Load()
	{
		MakesBottomAnchorsUnbreakable = new HashSet<int>();
	}

	public override void Unload()
	{
		MakesBottomAnchorsUnbreakable = null;
	}

	public override void Drop(int i, int j, int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		switch (type)
		{
		case 192:
		case 384:
			if (Utils.NextBool(Main.rand, 3))
			{
				Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 16, ModContent.ItemType<LivingLeaf>(), 1, false, 0, false, false);
			}
			break;
		case 187:
			if (((Tile)(ref tile)).TileFrameY >= 0 && ((Tile)(ref tile)).TileFrameY < 36)
			{
				if (((Tile)(ref tile)).TileFrameX >= 1404 && ((Tile)(ref tile)).TileFrameX < 1458)
				{
					Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<AdventurersLantern>(), 1, false, 0, false, false);
				}
				else if (((Tile)(ref tile)).TileFrameX >= 702 && ((Tile)(ref tile)).TileFrameX < 756 && !Utils.NextBool(Main.rand, 3))
				{
					Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 48, ModContent.ItemType<IncubatedEgg>(), 1, false, -1, false, false);
				}
				else if ((((Tile)(ref tile)).TileFrameX >= 486 && ((Tile)(ref tile)).TileFrameX < 594) || (((Tile)(ref tile)).TileFrameX >= 648 && ((Tile)(ref tile)).TileFrameX < 702))
				{
					IEntitySource source = WorldGen.GetItemSource_FromTileBreak(i, j);
					for (int k = Main.rand.Next(1, 3); k > 0; k--)
					{
						NPC.NewNPC(source, Main.rand.Next(i * 16 + 8, i * 16 + 32), Main.rand.Next(j * 16 + 8, j * 16 + 24), ModContent.NPCType<BabySpider>(), 0, 0f, 0f, 0f, 0f, 255);
					}
				}
				break;
			}
			goto default;
		default:
			switch (type)
			{
			case 31:
				if (Utils.NextBool(Main.rand))
				{
					bool corrupt = ((Tile)(ref tile)).TileFrameX >= 0 && ((Tile)(ref tile)).TileFrameX < 36;
					Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 32, corrupt ? ModContent.ItemType<FanLetter2>() : ModContent.ItemType<FanLetter>(), 1, false, -1, false, false);
				}
				else
				{
					Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 32, ModContent.ItemType<DarkHeart>(), 1, false, -1, false, false);
				}
				break;
			case 233:
				if (((Tile)(ref tile)).TileFrameY >= 0 && ((Tile)(ref tile)).TileFrameY < 36 && ((Tile)(ref tile)).TileFrameX >= 108 && ((Tile)(ref tile)).TileFrameX < 162 && Utils.NextFloat(Main.rand) < 0.35f)
				{
					Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 32, 48, ModContent.ItemType<AloeLeaf>(), 1, false, -1, false, false);
				}
				break;
			}
			break;
		}
	}

	public override void RandomUpdate(int i, int j, int type)
	{
		RandomManaBerry(i, j, type);
		RandomJungleFlowerReplacement(i, j, type);
		RandomLivingLeafBushes(i, j, type);
		RandomLargeCoral(i, j, type);
	}

	private void RandomManaBerry(int i, int j, int type)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Tile aboveTile = ((Tilemap)(ref Main.tile))[i, j - 1];
		if (type == 109 && !((Tile)(ref aboveTile)).HasTile && Utils.NextBool(WorldGen.genRand, (ThoriumWorld.cook13 < 10) ? 400 : 1000))
		{
			WorldGen.PlaceTile(i, j - 1, ModContent.TileType<ManaBerry>(), true, false, -1, 0);
			if (Main.netMode != 0)
			{
				NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)i, (float)(j - 1), 0f, 0, 0, 0);
			}
		}
	}

	private void RandomJungleFlowerReplacement(int i, int j, int type)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Tile aboveTile = ((Tilemap)(ref Main.tile))[i, j - 1];
		if (type != 60 || !((Tile)(ref aboveTile)).HasTile || ((Tile)(ref aboveTile)).TileType != 61 || !((double)j > Main.worldSurface) || !Utils.NextBool(WorldGen.genRand, 10))
		{
			return;
		}
		int replaceY = j - 1;
		int replaceType = -1;
		switch (((Tile)(ref aboveTile)).TileFrameX / 18)
		{
		case 6:
			replaceType = ModContent.TileType<JungleFlower1>();
			break;
		case 7:
			replaceType = ModContent.TileType<JungleFlower2>();
			break;
		case 10:
			replaceType = ModContent.TileType<JungleFlower3>();
			break;
		case 11:
			replaceType = ModContent.TileType<JungleFlower4>();
			break;
		}
		if (replaceType != -1)
		{
			WorldGen.KillTile(i, replaceY, false, false, true);
			WorldGen.PlaceTile(i, replaceY, replaceType, true, false, -1, 0);
			if (Main.netMode != 0)
			{
				NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)i, (float)replaceY, 0f, 0, 0, 0);
			}
		}
	}

	private void RandomLivingLeafBushes(int i, int j, int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		Tile groundTile = ((Tilemap)(ref Main.tile))[i, j];
		if (!((Tile)(ref groundTile)).HasTile || (!Main.remixWorld && i <= Main.maxTilesX - 900 && i >= 900) || ((Tile)(ref groundTile)).TileType != 2 || !Utils.NextBool(WorldGen.genRand, 200))
		{
			return;
		}
		Tile tileAbove = ((Tilemap)(ref Main.tile))[i, j - 1];
		Tile tileAbove2 = ((Tilemap)(ref Main.tile))[i, j - 2];
		Tile tileAvoveRight = ((Tilemap)(ref Main.tile))[i - 1, j - 1];
		Tile tileAvoveRight2 = ((Tilemap)(ref Main.tile))[i - 1, j - 2];
		if ((((Tile)(ref tileAbove)).HasTile && ((Tile)(ref tileAbove)).TileType != 3 && ((Tile)(ref tileAbove)).TileType != 73) || (((Tile)(ref tileAvoveRight)).HasTile && ((Tile)(ref tileAvoveRight)).TileType != 3 && ((Tile)(ref tileAvoveRight)).TileType != 73) || (((Tile)(ref tileAvoveRight2)).HasTile && ((Tile)(ref tileAvoveRight2)).TileType != 3 && ((Tile)(ref tileAvoveRight2)).TileType != 73) || (((Tile)(ref tileAbove2)).HasTile && ((Tile)(ref tileAbove2)).TileType != 3 && ((Tile)(ref tileAbove2)).TileType != 73) || ((Tile)(ref tileAbove)).WallType != 0 || ((Tile)(ref tileAvoveRight)).WallType != 0 || ((Tile)(ref tileAvoveRight2)).WallType != 0 || ((Tile)(ref tileAbove2)).WallType != 0)
		{
			return;
		}
		int bushType = ModContent.TileType<LivingLeafBush>();
		if (!TileHelper.SurroundingsContain(i, j, 12, (Tile t) => ((Tile)(ref t)).TileType == bushType, 3, 2, 2))
		{
			Point placeCoords = default(Point);
			((Point)(ref placeCoords))._002Ector(i, j - 1);
			int style = ((!Utils.NextBool(WorldGen.genRand, 8)) ? WorldGen.genRand.Next(6) : (6 + WorldGen.genRand.Next(3)));
			WorldGen.PlaceObject(placeCoords.X, placeCoords.Y, bushType, true, style, 0, -1, -1);
			if (Main.netMode == 2)
			{
				NetMessage.SendObjectPlacement(-1, placeCoords.X, placeCoords.Y, bushType, style, 0, -1, -1);
			}
		}
	}

	private void RandomLargeCoral(int i, int j, int type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Tile groundTile = ((Tilemap)(ref Main.tile))[i, j];
		if (!((Tile)(ref groundTile)).HasTile || (i <= Main.maxTilesX - 300 && i >= 300) || ((Tile)(ref groundTile)).TileType != 53 || !Utils.NextBool(WorldGen.genRand, 200))
		{
			return;
		}
		Tile tileAbove = ((Tilemap)(ref Main.tile))[i, j - 1];
		Tile tileAbove2 = ((Tilemap)(ref Main.tile))[i, j - 2];
		Tile tileAbove3 = ((Tilemap)(ref Main.tile))[i, j - 3];
		Tile tileAbove4 = ((Tilemap)(ref Main.tile))[i, j - 4];
		Tile tileAboveRight = ((Tilemap)(ref Main.tile))[i - 1, j - 1];
		Tile tileAboveRight2 = ((Tilemap)(ref Main.tile))[i - 1, j - 2];
		Tile tileAboveRight3 = ((Tilemap)(ref Main.tile))[i - 1, j - 3];
		Tile tileAboveRight4 = ((Tilemap)(ref Main.tile))[i - 1, j - 4];
		if (((Tile)(ref tileAbove)).HasTile || ((Tile)(ref tileAbove)).WallType != 0 || ((Tile)(ref tileAbove2)).LiquidAmount != byte.MaxValue || ((Tile)(ref tileAbove3)).LiquidAmount != byte.MaxValue || ((Tile)(ref tileAbove4)).LiquidAmount != byte.MaxValue || ((Tile)(ref tileAboveRight)).HasTile || ((Tile)(ref tileAboveRight2)).HasTile || ((Tile)(ref tileAbove2)).HasTile || ((Tile)(ref tileAboveRight2)).LiquidAmount != byte.MaxValue || ((Tile)(ref tileAboveRight3)).LiquidAmount != byte.MaxValue || ((Tile)(ref tileAboveRight4)).LiquidAmount != byte.MaxValue)
		{
			return;
		}
		Point placeCoords = default(Point);
		((Point)(ref placeCoords))._002Ector(i, j - 1);
		int coralType = ModContent.TileType<LargeCoral>();
		if (!TileHelper.SurroundingsContain(i, j, 12, (Tile t) => ((Tile)(ref t)).TileType == coralType, 3, 2, 2))
		{
			int style = WorldGen.genRand.Next(12);
			WorldGen.PlaceObject(placeCoords.X, placeCoords.Y, coralType, true, style, 0, -1, -1);
			if (Main.netMode == 2)
			{
				NetMessage.SendObjectPlacement(-1, placeCoords.X, placeCoords.Y, coralType, style, 0, -1, -1);
			}
		}
	}

	public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (MiscHelper.SolidOrSolidTopTile(i, j) && WorldGen.InWorld(i, j - 1, 0))
		{
			HashSet<int> makesBottomAnchorsUnbreakable = MakesBottomAnchorsUnbreakable;
			Tile val = ((Tilemap)(ref Main.tile))[i, j - 1];
			if (makesBottomAnchorsUnbreakable.Contains(((Tile)(ref val)).TileType))
			{
				return false;
			}
		}
		return ((GlobalTile)this).CanKillTile(i, j, type, ref blockDamaged);
	}

	public override bool CanExplode(int i, int j, int type)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (MiscHelper.SolidOrSolidTopTile(i, j) && WorldGen.InWorld(i, j - 1, 0))
		{
			HashSet<int> makesBottomAnchorsUnbreakable = MakesBottomAnchorsUnbreakable;
			Tile val = ((Tilemap)(ref Main.tile))[i, j - 1];
			if (makesBottomAnchorsUnbreakable.Contains(((Tile)(ref val)).TileType))
			{
				return false;
			}
		}
		return ((GlobalBlockType)this).CanExplode(i, j, type);
	}

	private bool FindNearestPlayerToTile(int tileX, int tileY, out Player foundPlayer, Func<Player, bool> condition = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		foundPlayer = null;
		if (Main.netMode == 0)
		{
			Player player = Main.LocalPlayer;
			if (condition == null || condition(player))
			{
				foundPlayer = player;
			}
		}
		else
		{
			Vector2 center = Utils.ToWorldCoordinates(new Point(tileX, tileY), 8f, 8f);
			float maxDistSQ = float.MaxValue;
			for (int i = 0; i < 255; i++)
			{
				Player player2 = Main.player[i];
				if (((Entity)player2).active && !player2.dead)
				{
					float distSQ = ((Entity)player2).DistanceSQ(center);
					if (distSQ < maxDistSQ && (condition == null || condition(player2)))
					{
						maxDistSQ = distSQ;
						foundPlayer = player2;
					}
				}
			}
		}
		return foundPlayer != null;
	}

	private static bool LocalPlayerHasVampirePickaxe(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			return player.GetThoriumPlayer().itemVampirePickaxe;
		}
		return false;
	}

	private static bool LocalPlayerHasGeodePickaxe(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			return player.GetThoriumPlayer().itemGeodePickaxe;
		}
		return false;
	}

	private static bool LocalPlayerHasCoralPickaxe(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			return player.GetThoriumPlayer().coralPickaxe;
		}
		return false;
	}

	public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (!fail && (type == 53 || type == 112 || type == 116 || type == 234) && !WorldGen.gen && FindNearestPlayerToTile(i, j, out var foundPlayer) && LocalPlayerHasCoralPickaxe(foundPlayer) && Utils.NextBool(Main.rand, 4))
		{
			int sandBlock = type switch
			{
				112 => 370, 
				116 => 408, 
				234 => 1246, 
				_ => 169, 
			};
			SoundEngine.PlaySound(ref SoundID.Coins, (Vector2?)new Vector2((float)(i * 16), (float)(j * 16)), (SoundUpdateCallback)null);
			int item = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, sandBlock, 1, false, 0, false, false);
			if (Main.netMode == 1 && item >= 0)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
			}
		}
		if (!fail && (Sets.Ore[type] || ThoriumCacheHandler.GemStoneTiles.Contains(type)) && !WorldGen.gen && FindNearestPlayerToTile(i, j, out var foundPlayer2) && LocalPlayerHasVampirePickaxe(foundPlayer2))
		{
			Player player = foundPlayer2;
			player.HealLife(Math.Max(1, (int)((float)player.statLifeMax2 * 0.01f)));
			SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int k = 0; k < 15; k++)
			{
				int index = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 5, 0f, 0f, 100, default(Color), 1.5f);
				Dust obj = Main.dust[index];
				obj.noGravity = true;
				obj.velocity *= 0.75f;
				int x = Main.rand.Next(-50, 51);
				int y = Main.rand.Next(-50, 51);
				obj.position.X += x;
				obj.position.Y += y;
				obj.velocity.X = (float)(-x) * 0.075f;
				obj.velocity.Y = (float)(-y) * 0.075f;
			}
		}
		if (fail || (!Sets.Ore[type] && !ThoriumCacheHandler.GemStoneTiles.Contains(type)) || WorldGen.gen || !FindNearestPlayerToTile(i, j, out var foundPlayer3) || !LocalPlayerHasGeodePickaxe(foundPlayer3))
		{
			return;
		}
		Player player2 = foundPlayer3;
		ThoriumPlayer thoriumTarget = player2.GetThoriumPlayer();
		int shieldAmount = 25;
		int shieldMaxAmount = 25;
		int amount = 0;
		if (thoriumTarget.shieldHealth >= shieldMaxAmount - shieldAmount && thoriumTarget.shieldHealth <= shieldMaxAmount)
		{
			amount = shieldMaxAmount - thoriumTarget.shieldHealth;
		}
		else if (thoriumTarget.shieldHealth < shieldMaxAmount)
		{
			amount = shieldAmount;
		}
		if (amount <= 0)
		{
			return;
		}
		CombatText.NewText(player2.getRect(), new Color(51, 255, 255), amount, false, false);
		thoriumTarget.shieldHealth += amount;
		player2.statLife += amount;
		if (amount >= 25)
		{
			SoundEngine.PlaySound(ref SoundID.Item27, (Vector2?)((Entity)player2).Center, (SoundUpdateCallback)null);
			for (int l = 0; l < 15; l++)
			{
				int index2 = Dust.NewDust(((Entity)player2).position, ((Entity)player2).width, ((Entity)player2).height, 234, 0f, 0f, 150, default(Color), 1f);
				Dust obj2 = Main.dust[index2];
				obj2.noGravity = true;
				obj2.velocity *= 0.75f;
				int x2 = Main.rand.Next(-50, 51);
				int y2 = Main.rand.Next(-50, 51);
				obj2.position.X += x2;
				obj2.position.Y += y2;
				obj2.velocity.X = (float)(-x2) * 0.075f;
				obj2.velocity.Y = (float)(-y2) * 0.075f;
			}
		}
	}

	public override bool TileFrame(int i, int j, int type, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (type == 380)
		{
			Tile leftTile = ((Tilemap)(ref Main.tile))[i - 1, j];
			Tile rightTile = ((Tilemap)(ref Main.tile))[i + 1, j];
			List<int> validTypes = new List<int>
			{
				ModContent.TileType<MarineKelpPlanterBox>(),
				380
			};
			int rightTileType = -1;
			int leftTileType = -1;
			if (((Tile)(ref leftTile)).HasTile)
			{
				leftTileType = (Main.tileStone[((Tile)(ref leftTile)).TileType] ? 1 : ((Tile)(ref leftTile)).TileType);
			}
			if (((Tile)(ref rightTile)).HasTile)
			{
				rightTileType = (Main.tileStone[((Tile)(ref rightTile)).TileType] ? 1 : ((Tile)(ref rightTile)).TileType);
			}
			if (rightTileType > 0 && !Main.tileSolid[rightTileType])
			{
				rightTileType = -1;
			}
			if (leftTileType > 0 && !Main.tileSolid[leftTileType])
			{
				leftTileType = -1;
			}
			Tile tile = ((Tilemap)(ref Main.tile))[i, j];
			if (validTypes.Contains(leftTileType) && validTypes.Contains(rightTileType))
			{
				((Tile)(ref tile)).TileFrameX = 18;
			}
			else if (validTypes.Contains(leftTileType) && !validTypes.Contains(rightTileType))
			{
				((Tile)(ref tile)).TileFrameX = 36;
			}
			else if (!validTypes.Contains(leftTileType) && validTypes.Contains(rightTileType))
			{
				((Tile)(ref tile)).TileFrameX = 0;
			}
			else
			{
				((Tile)(ref tile)).TileFrameX = 54;
			}
			return false;
		}
		return ((GlobalTile)this).TileFrame(i, j, type, ref resetFrame, ref noBreak);
	}
}
