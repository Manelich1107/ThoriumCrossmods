using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class MothContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 205 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<FlawlessChrysalis>(), 10)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Moth", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode;

	public override float Difficulty => 18f;
}
