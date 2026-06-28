using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ThoriumMod.Tiles;

public class RelicTile : ModTile
{
	public const int FrameWidth = 54;

	public const int FrameHeight = 72;

	public const int HorizontalFrames = 1;

	public const int VerticalFrames = 14;

	public Asset<Texture2D> RelicTexture;

	public virtual string RelicTextureName => "ThoriumMod/Tiles/RelicTile";

	public override string Texture => "ThoriumMod/Tiles/RelicPedestal";

	public override void Load()
	{
		if (!Main.dedServ)
		{
			RelicTexture = ModContent.Request<Texture2D>(RelicTextureName, (AssetRequestMode)2);
		}
	}

	public override void Unload()
	{
		RelicTexture = null;
	}

	public override void SetStaticDefaults()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Main.tileShine[((ModBlockType)this).Type] = 400;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Sets.InteractibleByNPCs[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.Direction = (TileObjectDirection)1;
		TileObjectData.newTile.StyleHorizontal = false;
		TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
		TileObjectData.newTile.StyleMultiplier = 2;
		TileObjectData.newTile.StyleWrapLimit = 2;
		TileObjectData.newTile.styleLineSkipVisualOverride = 0;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.Direction = (TileObjectDirection)2;
		TileObjectData.addAlternate(1);
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(233, 207, 94), Language.GetText("MapObject.Relic"));
	}

	public override bool CreateDust(int i, int j, ref int type)
	{
		return false;
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		tileFrameX %= 54;
		tileFrameY %= 144;
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		if (drawData.tileFrameX % 54 == 0 && drawData.tileFrameY % 72 == 0)
		{
			Main.instance.TilesRenderer.AddSpecialPoint(i, j, (TileCounterType)13);
		}
	}

	public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		Point p = default(Point);
		((Point)(ref p))._002Ector(i, j);
		Tile tile = ((Tilemap)(ref Main.tile))[p.X, p.Y];
		if (((Tile)(ref tile)).HasTile)
		{
			Texture2D texture = RelicTexture.Value;
			int frameY = ((Tile)(ref tile)).TileFrameX / 54;
			Rectangle frame = Utils.Frame(texture, 1, 14, 0, frameY, 0, 0);
			Vector2 origin = Utils.Size(frame) / 2f;
			Vector2 val = Utils.ToWorldCoordinates(p, 24f, 64f);
			Color color = Lighting.GetColor(p.X, p.Y);
			SpriteEffects effects = (SpriteEffects)((((Tile)(ref tile)).TileFrameY / 72 != 0) ? 1 : 0);
			float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / 5f);
			Vector2 drawPos = val - Main.screenPosition + new Vector2(0f, -40f) + new Vector2(0f, offset * 4f);
			spriteBatch.Draw(texture, drawPos, (Rectangle?)frame, color, 0f, origin, 1f, effects, 0f);
			float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / 2f) * 0.3f + 0.7f;
			Color effectColor = color;
			((Color)(ref effectColor)).A = 0;
			effectColor = effectColor * 0.1f * scale;
			for (float num5 = 0f; num5 < 1f; num5 += 1f / 6f)
			{
				spriteBatch.Draw(texture, drawPos + Utils.ToRotationVector2((float)Math.PI * 2f * num5) * (6f + offset * 2f), (Rectangle?)frame, effectColor, 0f, origin, 1f, effects, 0f);
			}
		}
	}
}
