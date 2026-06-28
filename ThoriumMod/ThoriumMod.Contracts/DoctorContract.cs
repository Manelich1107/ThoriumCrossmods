using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class DoctorContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 52 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<Whip>(), 5)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Doctor", (AssetRequestMode)1);

	public override float Difficulty => 6f;
}
