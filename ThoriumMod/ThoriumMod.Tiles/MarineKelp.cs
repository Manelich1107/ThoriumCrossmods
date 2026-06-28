using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Metadata;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Depths;
using ThoriumMod.ModSupport.ModSupportModules;

namespace ThoriumMod.Tiles;

/// <summary>
/// Marine Kelp that grows naturally
/// </summary>
public class MarineKelp : ModTile
{
	public static short GrowthSize = 18;

	public string GlowTexture => "Tiles/MarineKelp_Glow";

	public override void SetStaticDefaults()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileCut[((ModBlockType)this).Type] = true;
		Main.tileNoFail[((ModBlockType)this).Type] = true;
		Main.tileWaterDeath[((ModBlockType)this).Type] = false;
		Main.tileObsidianKill[((ModBlockType)this).Type] = true;
		Sets.ReplaceTileBreakUp[((ModBlockType)this).Type] = true;
		Sets.IgnoredInHouseScore[((ModBlockType)this).Type] = true;
		Sets.IgnoredByGrowingSaplings[((ModBlockType)this).Type] = true;
		TileMaterials.SetForTileId(((ModBlockType)this).Type, TileMaterials._materialsByName["Plant"]);
		((ModBlockType)this).DustType = 39;
		((ModBlockType)this).HitSound = SoundID.Grass;
		((ModTile)this).AddMapEntry(new Color(100, 210, 80), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.Depths.MarineKelp>()).DisplayName);
		TileObjectData.newTile.CopyFrom(TileObjectData.StyleAlch);
		TileObjectData.newTile.WaterPlacement = (LiquidPlacement)0;
		TileObjectData.newTile.AnchorValidTiles = new int[1] { ModContent.TileType<LeakyMossyMarineBlock>() };
		TileObjectData.newTile.AnchorAlternateTiles = new int[4]
		{
			ModContent.TileType<MarineKelpPlanterBox>(),
			ModContent.TileType<MossyMarineBlock>(),
			78,
			380
		};
		TileObjectData.addTile((int)((ModBlockType)this).Type);
	}

	public override bool CanPlace(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == ((ModBlockType)this).Type)
		{
			return false;
		}
		return true;
	}

	public override void SetSpriteEffects(int i, int j, ref SpriteEffects spriteEffects)
	{
		if (i % 2 == 1)
		{
			spriteEffects = (SpriteEffects)1;
		}
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		offsetY = -2;
	}

	public override bool IsTileSpelunkable(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		return ((Tile)(ref val)).TileFrameX / GrowthSize == 2;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).TileFrameX / GrowthSize == 2)
		{
			r = 0.1f;
			g = 0.15f;
			b = 0.2f;
		}
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		byte whoAmI = Player.FindClosest(new Vector2((float)(i * 16), (float)(j * 16)), 16, 16);
		Player player = Main.player[whoAmI];
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int stage = ((Tile)(ref val)).TileFrameX / GrowthSize;
		if (SpiritReforgedSupportHelper.IsPlayerBotanist(player) && stage != 0)
		{
			Tile tile = ((Tilemap)(ref Main.tile))[i, j];
			Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Tiles/MarineKelp", (AssetRequestMode)2).Value;
			float darkness = (1.2f - Lighting.Brightness(i, j)) / 1.2f;
			SpriteEffects effects = (SpriteEffects)0;
			TileLoader.SetSpriteEffects(i, j, (int)((ModBlockType)this).Type, ref effects);
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			Vector2 position = new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y - 2)) + zero;
			Rectangle src = default(Rectangle);
			((Rectangle)(ref src))._002Ector((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, 20);
			spriteBatch.Draw(texture, position, (Rectangle?)src, Color.Lerp(Lighting.GetColor(i, j), Color.Green, darkness), 0f, Vector2.Zero, 1f, effects, 0f);
			return false;
		}
		return true;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile) && ((Tile)(ref tile)).TileFrameX / GrowthSize == 2)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 20;
			int yOff = -2;
			SpriteEffects effects = (SpriteEffects)0;
			TileLoader.SetSpriteEffects(i, j, (int)((ModBlockType)this).Type, ref effects);
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>(GlowTexture, (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + yOff)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), Color.White * 0.65f, 0f, Vector2.Zero, 1f, effects, 0f);
		}
	}

	public override bool CanDrop(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref val)).TileFrameX / GrowthSize == 0)
		{
			return false;
		}
		return true;
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		Tile val = ((Tilemap)(ref Main.tile))[i, j];
		int stage = ((Tile)(ref val)).TileFrameX / GrowthSize;
		byte whoAmI = Player.FindClosest(new Vector2((float)(i * 16), (float)(j * 16)), 16, 16);
		Player obj = Main.player[whoAmI];
		bool bonusDrops = true;
		if (!((Entity)obj).active)
		{
			bonusDrops = false;
		}
		int kelp = ModContent.ItemType<global::ThoriumMod.Items.Depths.MarineKelp>();
		int kelpStack = 0;
		int seeds = ModContent.ItemType<MarineKelpSeeds>();
		int seedsStack = 0;
		Item item = obj.HeldItem;
		if (bonusDrops && (item.type == 213 || item.type == 5295))
		{
			if (stage == 1)
			{
				kelpStack++;
				seedsStack += Main.rand.Next(1, 3);
			}
			if (stage == 2)
			{
				kelpStack += Main.rand.Next(1, 3);
				seedsStack += Main.rand.Next(1, 6);
			}
		}
		else
		{
			if (stage == 1)
			{
				kelpStack++;
			}
			if (stage == 2)
			{
				kelpStack++;
				seedsStack += Main.rand.Next(1, 4);
			}
		}
		if (SpiritReforgedSupportHelper.IsPlayerBotanist(obj))
		{
			kelpStack++;
			seedsStack += 2;
		}
		yield return new Item(kelp, kelpStack, 0);
		yield return new Item(seeds, seedsStack, 0);
	}

	public override void RandomUpdate(int i, int j)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		short tileFrameX = ((Tile)(ref tile)).TileFrameX;
		if (((Tile)(ref tile)).TileFrameX == 0)
		{
			((Tile)(ref tile)).TileFrameX += GrowthSize;
		}
		else if (((Tile)(ref tile)).TileFrameX == GrowthSize)
		{
			((Tile)(ref tile)).TileFrameX += GrowthSize;
		}
		if (tileFrameX != ((Tile)(ref tile)).TileFrameX && Main.netMode != 0)
		{
			NetMessage.SendTileSquare(-1, i, j, 1, (TileChangeType)0);
		}
	}
}
