using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class DeadTree : ModTree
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
		return ModContent.TileType<DeadwoodSapling>();
	}

	public override void SetStaticDefaults()
	{
		((ModTree)this).GrowsOnTileId = new int[1] { ModContent.TileType<GrimAstroturf>() };
	}

	public override int DropWood()
	{
		return ModContent.ItemType<global::ThoriumMod.Items.Misc.Deadwood>();
	}

	public static bool CustomShake(int x, int y)
	{
		return false;
	}

	public override bool Shake(int x, int y, ref bool createLeaves)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		TileHelper.ShakeForestTree(x, y, new int[2]
		{
			ModContent.ItemType<Fig>(),
			ModContent.ItemType<Tamarind>()
		}, CustomShake);
		for (int k = 0; k < 15; k++)
		{
			Dust.NewDustDirect(new Vector2((float)(x * 16), (float)(y * 16)), 30, 30, 22, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -3f, -2f), 150, default(Color), 1.25f);
		}
		return false;
	}

	public override int CreateDust()
	{
		return 191;
	}

	public override Asset<Texture2D> GetTexture()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/DeadwoodTree", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetTopTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/DeadwoodTree_Tops", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetBranchTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/DeadwoodTree_Branches", (AssetRequestMode)2);
	}

	public override void SetTreeFoliageSettings(int i, int j, Tile tile, int xoffset, ref int treeFrame, int floorY, ref int topTextureFrameWidth, ref int topTextureFrameHeight)
	{
	}
}
