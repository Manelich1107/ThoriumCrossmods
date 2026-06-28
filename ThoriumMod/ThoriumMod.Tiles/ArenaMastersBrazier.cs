using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class ArenaMastersBrazier : ModTile
{
	public override void SetStaticDefaults()
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLavaDeath[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[2] { 16, 16 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 36;
		((ModTile)this).AddMapEntry(new Color(155, 125, 100), GetMapEntry());
		((ModBlockType)this).DustType = 6;
	}

	public virtual LocalizedText GetMapEntry()
	{
		return ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Placeable.ArenaMastersBrazier>()).DisplayName;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		frame = Main.tileFrame[215];
		frameCounter = Main.tileFrameCounter[215];
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 3 : 5);
	}

	public sealed override void NearbyEffects(int i, int j, bool closer)
	{
		Player player = Main.LocalPlayer;
		if (!player.dead && !closer)
		{
			Main.SceneMetrics.HasSunflower = true;
			Main.SceneMetrics.HasCampfire = true;
			Main.SceneMetrics.HasStarInBottle = true;
			Main.SceneMetrics.HasHeartLantern = true;
			player.GetModPlayer<ArenaMastersBrazierPlayer>().honey = true;
			BonusNearbyEffects();
		}
	}

	public virtual void BonusNearbyEffects()
	{
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.75f + (float)Main.DiscoR * 0.0005f;
		g = 0.55f + (float)Main.DiscoR * 0.0005f;
		b = 0.3f + (float)Main.DiscoR * 0.0005f;
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameY % 36 == 0)
		{
			TileHelper.CampfireSmoke(i, j);
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile))
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			int animate = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, ((Tile)(ref tile)).TileFrameY + animate, 16, height), new Color(255, 255, 255, 100) * 0.75f, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}
}
