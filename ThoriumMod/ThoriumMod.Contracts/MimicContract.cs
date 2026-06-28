using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class MimicContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 85, 629 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<SuspiciousGoldenKey>(), 2)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Mimic", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode;

	public override float Difficulty => 9f;
}
