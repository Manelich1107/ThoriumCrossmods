using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class TerrariaEntertainmentSystem : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(180, 180, 180), (LocalizedText)null);
		((ModBlockType)this).DustType = 1;
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 10 : 3);
	}

	public override bool RightClick(int i, int j)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.LocalPlayer;
		SoundStyle val = default(SoundStyle);
		((SoundStyle)(ref val))._002Ector("Terraria/Sounds/Item_" + Main.rand.Next(1, 101), (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		SoundStyle style = val;
		SoundEngine.PlaySound(ref style, (Vector2?)null, (SoundUpdateCallback)null);
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		Player localPlayer = Main.LocalPlayer;
		localPlayer.cursorItemIconID = ModContent.ItemType<global::ThoriumMod.Items.Placeable.TerrariaEntertainmentSystem>();
		localPlayer.cursorItemIconText = "";
		localPlayer.cursorItemIconEnabled = true;
	}

	public override void HitWire(int i, int j)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = default(SoundStyle);
		((SoundStyle)(ref val))._002Ector("Terraria/Sounds/Item_" + Main.rand.Next(1, 101), (SoundType)0);
		((SoundStyle)(ref val)).PitchVariance = 0.5f;
		SoundStyle style = val;
		SoundEngine.PlaySound(ref style, (Vector2?)null, (SoundUpdateCallback)null);
	}
}
