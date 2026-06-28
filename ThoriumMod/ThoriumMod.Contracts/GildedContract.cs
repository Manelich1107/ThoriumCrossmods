using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.NPCs;

namespace ThoriumMod.Contracts;

public class GildedContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int>
	{
		ModContent.NPCType<GildedBat>(),
		ModContent.NPCType<GildedLycan>(),
		ModContent.NPCType<GildedSlime>()
	};

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<GlitteringChalice>(), 5)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Gilded", (AssetRequestMode)1);

	public override float Difficulty => 2f;
}
