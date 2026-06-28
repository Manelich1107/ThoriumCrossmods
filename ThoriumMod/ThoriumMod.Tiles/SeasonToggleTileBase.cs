using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public abstract class SeasonToggleTileBase : ModTile
{
	public abstract bool XMas { get; }

	public virtual int DropItem => 0;

	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 54;
		((ModBlockType)this).DustType = 1;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (XMas ? Main.xMas : Main.halloween)
		{
			frameCounter++;
			if (frameCounter >= 10)
			{
				frame++;
				frameCounter = 0;
				if (frame >= 6)
				{
					frame = 1;
				}
			}
		}
		else
		{
			frame = 0;
		}
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 15 : 3);
	}

	public override bool RightClick(int i, int j)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Mech, (Vector2?)new Vector2((float)(i * 16), (float)(j * 16)), (SoundUpdateCallback)null);
		ThoriumWorld.ToggleSeason(XMas);
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		if (DropItem > 0)
		{
			Player localPlayer = Main.LocalPlayer;
			localPlayer.noThrow = 2;
			localPlayer.cursorItemIconID = DropItem;
			localPlayer.cursorItemIconText = "";
			localPlayer.cursorItemIconEnabled = true;
		}
	}
}
