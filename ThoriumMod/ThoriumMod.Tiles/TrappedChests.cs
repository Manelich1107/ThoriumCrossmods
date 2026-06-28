using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class TrappedChests : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		Main.tileSpelunker[((ModBlockType)this).Type] = true;
		Main.tileShine2[((ModBlockType)this).Type] = true;
		Main.tileShine[((ModBlockType)this).Type] = 1200;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileOreFinderPriority[((ModBlockType)this).Type] = 500;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.IsAContainer[((ModBlockType)this).Type] = true;
		Sets.AvoidedByNPCs[((ModBlockType)this).Type] = true;
		Sets.InteractibleByNPCs[((ModBlockType)this).Type] = true;
		Sets.BasicChestFake[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 18 };
		TileObjectData.newTile.AnchorInvalidTiles = new int[1] { 127 };
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.AnchorBottom = new AnchorData((AnchorType)11, TileObjectData.newTile.Width, 0);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		Color color = default(Color);
		((Color)(ref color))._002Ector(174, 129, 92);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Depths.AquaticDepthsBiomeChest>()).DisplayName);
		((ModTile)this).AddMapEntry(new Color(58, 177, 236), ((ModItem)ModContent.GetInstance<DepthChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Misc.DesertBiomeChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.MarineChest>()).DisplayName);
		((ModTile)this).AddMapEntry(new Color(180, 0, 0), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ScarletChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ThoriumChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<UnderworldBiomeChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.YewChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.PermafrostChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.PlateChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.LodestoneChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.OrnateChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ValadiumChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.CursedChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ShadyChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.NagaChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.BloodstainedChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.EvergreenChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.GingerbreadChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.LivingMahoganyChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.FossilChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.WhiteDwarfChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ShootingStarChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.CelestialChest>()).DisplayName);
		((ModTile)this).AddMapEntry(color, ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.DeadwoodChest>()).DisplayName);
		((ModBlockType)this).DustType = -1;
		((ModTile)this).AdjTiles = new int[1] { 441 };
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override ushort GetMapOption(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return (ushort)(((Tile)(ref val)).TileFrameX / 36);
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref val)).TileFrameX / 36;
		int item = TileLoader.GetItemDropFromTypeAndStyle((int)((ModBlockType)this).Type, style);
		if (item > 0)
		{
			player.cursorItemIconID = item;
		}
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
	}

	public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		int newFrameYOffset = default(int);
		if (Animation.GetTemporaryFrame(left, top, ref newFrameYOffset))
		{
			frameYOffset = 38 * newFrameYOffset;
		}
	}

	public override bool RightClick(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		Main.mouseRightRelease = false;
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		Animation.NewTemporaryAnimation(2, ((Tile)(ref tile)).TileType, left, top);
		NetMessage.SendTemporaryAnimation(-1, 2, (int)((Tile)(ref tile)).TileType, left, top);
		Trigger(i, j);
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.TriggerTrappedChestSend(left, top);
		}
		return true;
	}

	public static void Trigger(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int left = i;
		int top = j;
		if (((Tile)(ref tile)).TileFrameX % 36 != 0)
		{
			left--;
		}
		if (((Tile)(ref tile)).TileFrameY != 0)
		{
			top--;
		}
		SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)new Vector2((float)(i * 16), (float)(j * 16)), (SoundUpdateCallback)null);
		Wiring.TripWire(left, top, 2, 2);
	}
}
