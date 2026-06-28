using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.Tiles;

public class Altar : ModTile
{
	public const int FrameCount = 4;

	public override void SetStaticDefaults()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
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
		((ModTile)this).AddMapEntry(new Color(155, 125, 100), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.NPCItems.Altar>()).DisplayName);
		((ModBlockType)this).DustType = 1;
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (++frameCounter >= 7)
		{
			frameCounter = 0;
			if (++frame >= 4)
			{
				frame = 0;
			}
		}
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}

	public override bool RightClick(int i, int j)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		SoundEngine.PlaySound(ref SoundID.NPCDeath7, (Vector2?)null, (SoundUpdateCallback)null);
		localPlayer.AddBuff(ModContent.BuffType<AltarBuff>(), 108000, true, false);
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconID = ModContent.ItemType<global::ThoriumMod.Items.NPCItems.Altar>();
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}
}
