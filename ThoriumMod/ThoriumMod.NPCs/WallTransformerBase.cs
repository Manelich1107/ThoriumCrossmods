using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

/// <summary>
/// Provides barebones functionality for an NPC that has two types that transform between eachother based on if there is a wall behind them or not.
/// <para>Does not do any AI actions except transforming and targeting each tick.</para>
/// </summary>
public abstract class WallTransformerBase : ModNPC
{
	private bool mainTypeInitialized;

	private int mainType;

	private bool wallTypeInitialized;

	private int wallType;

	public int MainType
	{
		get
		{
			if (!mainTypeInitialized)
			{
				mainTypeInitialized = true;
				mainType = InitMainType();
			}
			return mainType;
		}
	}

	public int WallType
	{
		get
		{
			if (!wallTypeInitialized)
			{
				wallTypeInitialized = true;
				wallType = InitWallType();
			}
			return wallType;
		}
	}

	public override LocalizedText DisplayName
	{
		get
		{
			if (!IsWallBound)
			{
				return NPCLoader.GetNPC(WallType).DisplayName;
			}
			return ((ModNPC)this).DisplayName;
		}
	}

	public bool IsWallBound => ((ModNPC)this).NPC.type == WallType;

	public int TransformType
	{
		get
		{
			if (!IsWallBound)
			{
				return WallType;
			}
			return MainType;
		}
	}

	protected abstract int InitMainType();

	protected abstract int InitWallType();

	public sealed override void AI()
	{
		if (!((ModNPC)this).NPC.TransformWall(TransformType, IsWallBound))
		{
			((ModNPC)this).NPC.TargetClosest(true);
			Player player = Main.player[((ModNPC)this).NPC.target];
			SafeAI(player);
		}
	}

	public virtual void SafeAI(Player player)
	{
	}
}
