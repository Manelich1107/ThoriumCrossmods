using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class FurnitureMusicBox : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.StyleLineSkip = 2;
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), Lang.GetItemName(576));
		((ModBlockType)this).DustType = -1;
		int frameY = 36;
		int musicBoxTile = ((ModBlockType)this).Type;
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Grand_Thunder_Bird"), ModContent.ItemType<TheGrandThunderBirdMusicBox>(), musicBoxTile, 0);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Bat_Ballad"), ModContent.ItemType<ViscountMusicBox>(), musicBoxTile, frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Lost_in_the_Blizzard"), ModContent.ItemType<BoreanStriderMusicBox>(), musicBoxTile, 2 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/A_Sight_To_Behold"), ModContent.ItemType<FallenBeholderMusicBox>(), musicBoxTile, 3 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Worlds_End"), ModContent.ItemType<ThePrimordialsMusicBox>(), musicBoxTile, 4 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Aqua_Depths"), ModContent.ItemType<AquaticDepthsMusicBox>(), musicBoxTile, 5 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Aqua_Palace"), ModContent.ItemType<SunkenPalaceMusicBox>(), musicBoxTile, 6 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Eye_of_the_Storm"), ModContent.ItemType<GraniteEnergyStormMusicBox>(), musicBoxTile, 7 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/A_Hero_No_More"), ModContent.ItemType<BuriedChampionMusicBox>(), musicBoxTile, 8 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Interplanetary_Harbinger"), ModContent.ItemType<StarScouterMusicBox>(), musicBoxTile, 9 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Beneath_the_Depths"), ModContent.ItemType<ForgottenOneMusicBox>(), musicBoxTile, 10 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Harvest_Night"), ModContent.ItemType<LichMusicBox>(), musicBoxTile, 11 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Stronger_Foe"), ModContent.ItemType<MiniBossMusicBox>(), musicBoxTile, 12 * frameY);
		MusicLoader.AddMusicBox(((ModType)this).Mod, MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/In_Over_Your_Head"), ModContent.ItemType<QueenJellyfishMusicBox>(), musicBoxTile, 13 * frameY);
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		int style = ((Tile)(ref tile)).TileFrameY / 36;
		int item = TileLoader.GetItemDropFromTypeAndStyle((int)((Tile)(ref tile)).TileType, style);
		if (item > 0)
		{
			player.cursorItemIconID = item;
		}
	}
}
