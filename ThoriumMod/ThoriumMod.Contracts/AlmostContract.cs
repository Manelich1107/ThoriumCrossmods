using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class AlmostContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int>();

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<VanquisherMedal>(), 1)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Almost", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode | ContractCriterion.AlmostAllKilled;

	public override bool CanModifyShop => false;

	public override float Difficulty => 19.5f;
}
