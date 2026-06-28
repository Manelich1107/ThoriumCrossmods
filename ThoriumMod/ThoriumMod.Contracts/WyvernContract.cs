using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class WyvernContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 87, 88, 89, 90, 91, 92 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<Nimbus>(), 15)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Wyvern", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode;

	public override float Difficulty => 15f;
}
