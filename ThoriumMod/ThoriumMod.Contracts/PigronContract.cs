using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class PigronContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 170, 171, 180 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<TheAlmightyRecipe>(), 5)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Pigron", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode;

	public override float Difficulty => 11f;
}
