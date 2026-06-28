using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class FurnitureDoorOpen : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileSolid[((ModBlockType)this).Type] = false;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Main.tileNoSunLight[((ModBlockType)this).Type] = true;
		Sets.DrawTileInSolidLayer[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.HousingWalls[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.CloseDoorID[((ModBlockType)this).Type] = ModContent.TileType<FurnitureDoorClosed>();
		TileObjectData.newTile.Width = 2;
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.Origin = new Point16(0, 0);
		TileObjectData.newTile.AnchorTop = new AnchorData((AnchorType)1, 1, 0);
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)1, 1, 0);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.newTile.LavaDeath = true;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 2;
		TileObjectData.newTile.StyleWrapLimit = 2;
		TileObjectData.newTile.Direction = (TileObjectDirection)2;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Origin = new Point16(0, 1);
		TileObjectData.addAlternate(0);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Origin = new Point16(0, 2);
		TileObjectData.addAlternate(0);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Origin = new Point16(1, 0);
		TileObjectData.newAlternate.AnchorTop = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.AnchorBottom = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)1;
		TileObjectData.addAlternate(1);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Origin = new Point16(1, 1);
		TileObjectData.newAlternate.AnchorTop = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.AnchorBottom = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)1;
		TileObjectData.addAlternate(1);
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Origin = new Point16(1, 2);
		TileObjectData.newAlternate.AnchorTop = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.AnchorBottom = new AnchorData((AnchorType)1, 1, 1);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)1;
		TileObjectData.addAlternate(1);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		for (int i = 0; i < 21; i++)
		{
			((ModTile)this).RegisterItemDrop(GetItemFromStyle(i), new int[1] { i });
		}
		((ModTile)this).AddToArray(ref RoomNeeds.CountsAsDoor);
		((ModTile)this).AddMapEntry(new Color(119, 105, 79), Language.GetText("MapObject.Door"));
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 11 };
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		localPlayer.cursorItemIconEnabled = true;
		localPlayer.cursorItemIconText = "";
		int style = ((Tile)(ref tile)).TileFrameY / 54;
		int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
		localPlayer.cursorItemIconID = item;
	}

	public int GetItemFromStyle(int style)
	{
		return style switch
		{
			0 => ModContent.ItemType<ThoriumDoor>(), 
			1 => ModContent.ItemType<YewDoor>(), 
			2 => ModContent.ItemType<MarineDoor>(), 
			3 => ModContent.ItemType<LodestoneDoor>(), 
			4 => ModContent.ItemType<PermafrostDoor>(), 
			5 => ModContent.ItemType<PlateDoor>(), 
			6 => ModContent.ItemType<ScarletDoor>(), 
			7 => ModContent.ItemType<OrnateDoor>(), 
			8 => ModContent.ItemType<ValadiumDoor>(), 
			9 => ModContent.ItemType<CursedDoor>(), 
			10 => ModContent.ItemType<ShadyDoor>(), 
			11 => ModContent.ItemType<NagaDoor>(), 
			12 => ModContent.ItemType<BloodstainedDoor>(), 
			13 => ModContent.ItemType<EvergreenDoor>(), 
			14 => ModContent.ItemType<GingerbreadDoor>(), 
			15 => ModContent.ItemType<LivingMahoganyDoor>(), 
			16 => ModContent.ItemType<FossilDoor>(), 
			17 => ModContent.ItemType<WhiteDwarfDoor>(), 
			18 => ModContent.ItemType<ShootingStarDoor>(), 
			19 => ModContent.ItemType<CelestialDoor>(), 
			20 => ModContent.ItemType<DeadwoodDoor>(), 
			_ => 0, 
		};
	}
}
