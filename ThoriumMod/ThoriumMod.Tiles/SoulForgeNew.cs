using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;

namespace ThoriumMod.Tiles;

public class SoulForgeNew : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(0, 102, 255), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.SoulForge>()).DisplayName);
		((ModBlockType)this).DustType = 37;
		((ModTile)this).AnimationFrameHeight = 54;
		int[] obj = new int[4] { 133, 17, 77, 0 };
		obj[3] = ModContent.TileType<SoulForge>();
		((ModTile)this).AdjTiles = obj;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX < 54)
		{
			r = 0.2f;
			g = 0.35f;
			b = 0.75f;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile))
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = ((((Tile)(ref tile)).TileFrameY == 36) ? 18 : 16);
			int animate = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, ((Tile)(ref tile)).TileFrameY + animate, 16, height), new Color(255, 255, 255, 100) * 0.5f, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = Main.tileFrame[215];
		frameCounter = Main.tileFrameCounter[215];
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 1 : 3);
	}
}
