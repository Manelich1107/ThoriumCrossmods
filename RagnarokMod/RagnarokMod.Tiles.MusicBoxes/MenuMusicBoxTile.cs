using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Items.Placeables.MusicBoxes;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace RagnarokMod.Tiles.MusicBoxes;

public class MenuMusicBoxTile : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.StyleLineSkip = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		((ModTile)this).AddMapEntry(new Color(191, 142, 111), ((ModBlockType)this).CreateMapEntryName());
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.noThrow = 2;
		localPlayer.cursorItemIconEnabled = true;
		localPlayer.cursorItemIconID = ModContent.ItemType<MenuMusicBox>();
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		if (Main.gamePaused || !((Game)Main.instance).IsActive || (Lighting.UpdateEveryFrame && !Utils.NextBool(Main.rand, 4)))
		{
			return;
		}
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX == 36 && ((Tile)(ref tile)).TileFrameY % 36 == 0 && Main.timeForVisualEffects % 7.0 == 0.0 && Utils.NextBool(Main.rand, 3))
		{
			int goreType = Main.rand.Next(570, 573);
			Vector2 position = default(Vector2);
			((Vector2)(ref position))._002Ector((float)(i * 16 + 8), (float)(j * 16 - 8));
			Vector2 velocity = default(Vector2);
			((Vector2)(ref velocity))._002Ector(Main.WindForVisuals * 2f, -0.5f);
			velocity.X *= 1f + (float)Main.rand.Next(-50, 51) * 0.01f;
			velocity.Y *= 1f + (float)Main.rand.Next(-50, 51) * 0.01f;
			switch (goreType)
			{
			case 572:
				position.X -= 8f;
				break;
			case 571:
				position.X -= 4f;
				break;
			}
			int index = Gore.NewGore((IEntitySource)new EntitySource_TileUpdate(i, j, (string)null), position, velocity, goreType, 0.8f);
			Main.gore[index].timeLeft = 120;
		}
	}
}
