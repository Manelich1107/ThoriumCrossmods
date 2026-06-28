using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class SakuraTree : ModTree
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
		return ModContent.TileType<SakuraSapling>();
	}

	public override void SetStaticDefaults()
	{
		((ModTree)this).GrowsOnTileId = new int[1] { ModContent.TileType<CherryAstroturf>() };
	}

	public override int DropWood()
	{
		return 2260;
	}

	public static bool CustomShake(int x, int y)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(WorldGen.genRand, 20) && !Main.raining && !NPC.TooWindyForButterflies && Main.dayTime)
		{
			for (int l = 0; l < 3; l++)
			{
				((Entity)Main.npc[NPC.NewNPC(WorldGen.GetItemSource_FromTreeShake(x, y), x * 16, y * 16, 604, 0, 0f, 0f, 0f, 0f, 255)]).velocity = Utils.NextVector2CircularEdge(Main.rand, 2f, 2f);
			}
			return true;
		}
		return false;
	}

	public override bool Shake(int x, int y, ref bool createLeaves)
	{
		TileHelper.ShakeForestTree(x, y, new int[2]
		{
			ModContent.ItemType<Kumquat>(),
			ModContent.ItemType<Persimmon>()
		}, CustomShake);
		createLeaves = true;
		return false;
	}

	public override int CreateDust()
	{
		return 207;
	}

	public override int TreeLeaf()
	{
		ModGore gore = default(ModGore);
		if (!Mod.TryFind<ModGore>("SakuraLeaves", ref gore))
		{
			return ((ModTree)this).TreeLeaf();
		}
		return gore.Type;
	}

	public override Asset<Texture2D> GetTexture()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/SakuraTree", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetTopTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/SakuraTree_Tops", (AssetRequestMode)2);
	}

	public override Asset<Texture2D> GetBranchTextures()
	{
		return Mod.Assets.Request<Texture2D>("Tiles/SakuraTree_Branches", (AssetRequestMode)2);
	}

	public override void SetTreeFoliageSettings(int i, int j, Tile tile, int xoffset, ref int treeFrame, int floorY, ref int topTextureFrameWidth, ref int topTextureFrameHeight)
	{
		topTextureFrameWidth = 116;
		topTextureFrameHeight = 96;
	}
}
