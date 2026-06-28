using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class DangerContract : MonsterContract
{
	public override bool HasDescriptionCompleted => true;

	public override List<int> RequiredMonsters => new List<int>
	{
		494, 495, 496, 497, 498, 499, 500, 501, 502, 503,
		504, 505, 506
	};

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<TrackersSkinningBlade>(), 2)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Danger", (AssetRequestMode)1);

	public override float Difficulty => 1f;
}
