using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Buffs;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.Tiles;

public class NinjaRack : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(155, 125, 100), (LocalizedText)null);
		((ModBlockType)this).DustType = 1;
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
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		SoundEngine.PlaySound(ref SoundID.Item53, (Vector2?)null, (SoundUpdateCallback)null);
		localPlayer.AddBuff(ModContent.BuffType<NinjaBuff>(), 108000, true, false);
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Player localPlayer = Main.LocalPlayer;
		_ = ((Tilemap)(ref Main.tile))[i, j];
		localPlayer.cursorItemIconID = ModContent.ItemType<global::ThoriumMod.Items.NPCItems.NinjaRack>();
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}
}
