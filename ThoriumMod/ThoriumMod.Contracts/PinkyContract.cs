using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class PinkyContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { -4 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<RosySlimeStaff>(), 3)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Pinky", (AssetRequestMode)1);

	public override float Difficulty => 3f;
}
