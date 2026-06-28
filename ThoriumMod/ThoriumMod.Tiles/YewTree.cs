using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class YewTree : ModTree
{
	private static Mod Mod => (Mod)(object)ThoriumMod.mod;

	public override TreePaintingSettings TreeShaderSettings => new TreePaintingSettings
	{
		UseSpecialGroups = true,
		SpecialGroupMinimalHueValue = 11f / 72f,
		SpecialGroupMaximumHueValue = 0.25f,
		SpecialGroupMinimumSaturationValue = 0.88f,
		SpecialGroupMaximumSaturationValue = 1f
	};

	public override int SaplingGrowthType(ref int style)
	{
		style = 0;
		return ModContent.TileType<YewSapling>();
	}

	public override void SetStaticDefaults()
	{
		((ModTree)this).GrowsOnTileId = new int[1] { ModContent.TileType<MarshyAstroturf>() };
	}

	public override int DropWood()
	{
		return ModContent.ItemType<global::ThoriumMod.Items.ArcaneArmor.YewWood>();
	}

	public static bool CustomShake(int x, int y)
	{
		return false;
	}

	public override bool Shake(int x, int y, ref bool createLeaves)
	{
		TileHelper.ShakeForestTree(x, y, new int[2]
		{
			ModContent.ItemType<Aril>(),
			ModContent.ItemType<Lychee>()
		}, CustomShake);
		createLeaves = true;
		return false;
	}

	public override int CreateDust()
	{
		return 94;
	}

	public override int TreeLeaf()
	{
		ModGore gore = default(ModGore);
		if (!Mod.TryFind<ModGore>("YewLeaves", ref gore))
		{
			return ((ModTree)this).TreeLeaf();
		}
		return gore.Type;
	}

	public override Asset<Texture2D> GetTexture()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/YewTree", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetTopTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/YewTree_Tops", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetBranchTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/YewTree_Branches", (AssetRequestMode)2);
	}

	public override void SetTreeFoliageSettings(int i, int j, Tile tile, int xoffset, ref int treeFrame, int floorY, ref int topTextureFrameWidth, ref int topTextureFrameHeight)
	{
		topTextureFrameWidth = 116;
		topTextureFrameHeight = 96;
	}
}
