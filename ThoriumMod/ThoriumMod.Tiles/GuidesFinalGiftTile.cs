using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.Tiles;

[LegacyName(new string[] { "RecipeCatalog" })]
public class GuidesFinalGiftTile : ModTile
{
	public const int FrameCount = 4;

	public override void SetStaticDefaults()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileNoAttach[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.CoordinateHeights = new int[2] { 18, 18 };
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(51, 255, 153), ((ModItem)ModContent.GetInstance<GuidesFinalGift>()).DisplayName);
		((ModBlockType)this).DustType = 107;
		((ModTile)this).AnimationFrameHeight = 40;
		int[] obj = new int[20]
		{
			133, 17, 77, 18, 13, 355, 134, 16, 26, 14,
			15, 101, 114, 106, 283, 86, 0, 0, 0, 0
		};
		obj[16] = ModContent.TileType<ThoriumAnvil>();
		obj[17] = ModContent.TileType<ArcaneArmorFabricator>();
		obj[18] = ModContent.TileType<SoulForge>();
		obj[19] = ModContent.TileType<SoulForgeNew>();
		((ModTile)this).AdjTiles = obj;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.1f;
		g = 0.4f;
		b = 0.32f;
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (++frameCounter >= 12)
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
		num = (fail ? 5 : 3);
	}
}
