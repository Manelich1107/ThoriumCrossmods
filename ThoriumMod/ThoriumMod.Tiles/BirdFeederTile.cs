using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Core.Handlers.HoverItemHandler;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.ZRemoved;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public abstract class BirdFeederTile : ModTile
{
	public const int StyleCount = 16;

	public Lazy<Asset<Texture2D>> colorOverlayAsset;

	public static HashSet<int> IsBirdFeeder { get; private set; }

	public static HashSet<int> IsBirdFeederTileEntity { get; private set; }

	public static Dictionary<int, Color> FruitToColorCache { get; private set; }

	public abstract BirdFeederTileEntity BaseTileEntity { get; }

	public abstract int ItemType { get; }

	public override void Load()
	{
		IsBirdFeeder = new HashSet<int>();
		IsBirdFeederTileEntity = new HashSet<int>();
		FruitToColorCache = new Dictionary<int, Color>();
		if (!Main.dedServ)
		{
			colorOverlayAsset = new Lazy<Asset<Texture2D>>(() => ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_ColorOverlay", (AssetRequestMode)2));
		}
		BirdFeederTileEntity.InitData();
	}

	public override void Unload()
	{
		IsBirdFeeder = null;
		IsBirdFeederTileEntity = null;
		FruitToColorCache = null;
		colorOverlayAsset = null;
		BirdFeederTileEntity.UnloadData();
	}

	public sealed override void SetStaticDefaults()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.PreventsSandfall[((ModBlockType)this).Type] = true;
		Sets.AvoidedByMeteorLanding[((ModBlockType)this).Type] = true;
		IsBirdFeeder.Add(((ModBlockType)this).Type);
		IsBirdFeederTileEntity.Add(((ModTileEntity)BaseTileEntity).Type);
		((ModTile)this).AddMapEntry(new Color(235, 175, 140), ((ModItem)ModContent.GetInstance<BirdFeederGrounded>()).DisplayName);
		((ModTile)this).RegisterItemDrop(ItemType, Array.Empty<int>());
		BirdFeederTileEntity.SetData();
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public static BirdFeederStage GetStageFromFrame(int frameX)
	{
		return (BirdFeederStage)Math.Min(frameX / 36, 3);
	}

	public static bool CanPlaceInWorld(int i, int j, int tileType)
	{
		if (!((double)j < Main.worldSurface) && (!Main.remixWorld || !((double)j > Main.rockLayer - 20.0) || j > Main.maxTilesY - 190))
		{
			return false;
		}
		if (Main.netMode != 2)
		{
			Player localPlayer = Main.LocalPlayer;
			Item item = Main.LocalPlayer.HeldItem;
			if (localPlayer.altFunctionUse == 2 && tileType == item.createTile && BirdFeeder.IsBirdFeeder.Contains(item.type))
			{
				return false;
			}
		}
		return true;
	}

	public override void KillMultiTile(int i, int j, int frameX, int frameY)
	{
		((ModTileEntity)BaseTileEntity).Kill(i, j);
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!TileDrawing.IsVisible(tile) || GetStageFromFrame(((Tile)(ref tile)).TileFrameX) != BirdFeederStage.ProcessingFruits || !TileHelper.TryGetTileEntityAs<BirdFeederTileEntity>(i, j, out BirdFeederTileEntity entity) || entity.stage != BirdFeederStage.ProcessingFruits)
		{
			return;
		}
		Vector2 zero = default(Vector2);
		((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
		if (Main.drawToScreen)
		{
			zero = Vector2.Zero;
		}
		int width = 16;
		int offsetY = 0;
		int height = 16;
		short frameX = ((Tile)(ref tile)).TileFrameX;
		short frameY = ((Tile)(ref tile)).TileFrameY;
		TileLoader.SetDrawPositions(i, j, ref width, ref offsetY, ref height, ref frameX, ref frameY);
		int fruit = entity.placedItem;
		Color fruitColor = default(Color);
		if (!FruitToColorCache.TryGetValue(fruit, out fruitColor))
		{
			Color[] colors = Sets.FoodParticleColors[fruit];
			if (colors != null)
			{
				Color[] array = colors.OrderBy((Color c) => (((Color)(ref c)).R + ((Color)(ref c)).G + ((Color)(ref c)).B) / 3).ToArray();
				fruitColor = array[0];
				if ((((Color)(ref fruitColor)).R + ((Color)(ref fruitColor)).G + ((Color)(ref fruitColor)).B) / 3 < 50)
				{
					fruitColor = array[array.Length / 2];
				}
				if ((((Color)(ref fruitColor)).R + ((Color)(ref fruitColor)).G + ((Color)(ref fruitColor)).B) / 3 < 50)
				{
					fruitColor = array[^1];
				}
				FruitToColorCache[fruit] = fruitColor;
			}
		}
		Color color = Lighting.GetColor(i, j);
		if (fruitColor != default(Color))
		{
			color = Utils.MultiplyRGB(color, fruitColor);
		}
		spriteBatch.Draw(colorOverlayAsset.Value.Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + offsetY)) + zero, (Rectangle?)new Rectangle((int)frameX, (int)frameY, width, height), color, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;
		if (!TileHelper.TryGetTileEntityAs<BirdFeederTileEntity>(i, j, out BirdFeederTileEntity entity))
		{
			return;
		}
		Item heldItem = player.HeldItem;
		bool isFruit = BirdFeederTileEntity.AllFruits.Contains(heldItem.type);
		bool isSeed = heldItem.type == 283;
		bool num = isFruit || isSeed;
		switch (entity.stage)
		{
		case BirdFeederStage.Empty:
			if (isFruit)
			{
				HoverItemSystem.QueueHoverItem(heldItem.type, 1);
			}
			else if (isSeed)
			{
				HoverItemSystem.QueueHoverItem(BirdFeederTileEntity.ItemConsumeTypeSeeds, 5);
			}
			break;
		case BirdFeederStage.ProcessingSeeds:
		case BirdFeederStage.ProcessingFruits:
			player.noThrow = 2;
			player.cursorItemIconText = ((object)BirdFeeder.TileMouseoverText).ToString();
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = -1;
			break;
		case BirdFeederStage.Finished:
			player.noThrow = 2;
			player.cursorItemIconID = ModContent.ItemType<LichRequirement3>();
			player.cursorItemIconText = "";
			player.cursorItemIconEnabled = true;
			break;
		}
		if (num)
		{
			player.noThrow = 2;
		}
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		TileObjectData data = TileObjectData.GetTileData(tile);
		int topLeftX = i - ((Tile)(ref tile)).TileFrameX / 18 % data.Width;
		int topLeftY = j - ((Tile)(ref tile)).TileFrameY / 18 % data.Height;
		if (!TileHelper.TryGetTileEntityAs<BirdFeederTileEntity>(i, j, out BirdFeederTileEntity entity))
		{
			return true;
		}
		switch (entity.stage)
		{
		case BirdFeederStage.Empty:
			HandleStart(player, topLeftX, topLeftY, entity);
			break;
		case BirdFeederStage.Finished:
			HandleFinish(topLeftX, topLeftY, entity);
			break;
		}
		return true;
	}

	private static void HandleStart(Player player, int topLeftX, int topLeftY, BirdFeederTileEntity entity)
	{
		Item heldItem = player.HeldItem;
		int checkSeed = BirdFeederTileEntity.ItemConsumeTypeSeeds;
		int checkFruit = heldItem.type;
		if ((!BirdFeederTileEntity.AllFruits.Contains(checkFruit) || !CheckConsumeAndProcessItem(player, topLeftX, topLeftY, checkFruit, 1, BirdFeederStage.ProcessingFruits, entity)) && heldItem.type == checkSeed)
		{
			CheckConsumeAndProcessItem(player, topLeftX, topLeftY, checkSeed, 5, BirdFeederStage.ProcessingSeeds, entity);
		}
	}

	private static bool CheckConsumeAndProcessItem(Player player, int topLeftX, int topLeftY, int itemType, int amount, BirdFeederStage newStage, BirdFeederTileEntity entity)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> items = player.CountInventoryItemIdxWithStack(itemType, amount);
		if (items != null && items.Count > 0)
		{
			player.ConsumeItemIdxWithStack(items);
			SoundEngine.PlaySound(ref SoundID.Grab, (Vector2?)null, (SoundUpdateCallback)null);
			entity.timer = 1.0;
			entity.stage = newStage;
			entity.placedItem = itemType;
			UpdateTileAndEntity(topLeftX, topLeftY, entity.stage, entity);
			return true;
		}
		return false;
	}

	private static void HandleFinish(int topLeftX, int topLeftY, BirdFeederTileEntity entity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Grass, (Vector2?)null, (SoundUpdateCallback)null);
		entity.timer = 0.0;
		entity.stage = BirdFeederStage.Empty;
		if (!BirdFeederTileEntity.TryGetBird(entity.placedItem, out var npcID))
		{
			BirdFeederTileEntity.TryGetBird(entity.resultItem, out npcID);
		}
		if (npcID > 0)
		{
			BirdFeederTileEntity.SpawnBird(topLeftX, topLeftY, npcID);
		}
		if (entity.resultItem > 0)
		{
			int item = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(topLeftX, topLeftY), topLeftX * 16, topLeftY * 16, 36, 36, entity.resultItem, 1, false, 0, false, false);
			if (Main.netMode == 1)
			{
				NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
			}
			entity.resultItem = 0;
		}
		entity.placedItem = 0;
		UpdateTileAndEntity(topLeftX, topLeftY, entity.stage, entity);
	}

	/// <summary>
	/// Performs frame setting and syncing. Can be called on any side
	/// </summary>
	/// <param name="topLeftX"></param>
	/// <param name="topLeftY"></param>
	/// <param name="stage"></param>
	/// <param name="entity">If not null, the TE will be synced</param>
	public static void UpdateTileAndEntity(int topLeftX, int topLeftY, BirdFeederStage stage, BirdFeederTileEntity entity = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[topLeftX, topLeftY];
		if (!IsBirdFeeder.Contains(((Tile)(ref tile)).TileType))
		{
			return;
		}
		TileObjectData data = TileObjectData.GetTileData(tile);
		for (int i = 0; i < data.Width; i++)
		{
			for (int j = 0; j < data.Height; j++)
			{
				int x = topLeftX + i;
				int y = topLeftY + j;
				Tile val = ((Tilemap)(ref Main.tile))[x, y];
				((Tile)(ref val)).TileFrameX = (short)((int)stage * 18 * 2 + 18 * i);
			}
		}
		NetMessage.SendTileSquare(-1, topLeftX, topLeftY + 1, 2, (TileChangeType)0);
		if (entity != null)
		{
			if (Main.netMode == 2)
			{
				NetMessage.SendData(86, -1, -1, (NetworkText)null, ((TileEntity)entity).ID, (float)((TileEntity)entity).Position.X, (float)((TileEntity)entity).Position.Y, 0f, 0, 0, 0);
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncTileEntitySend((TileEntity)(object)entity);
			}
		}
	}
}
