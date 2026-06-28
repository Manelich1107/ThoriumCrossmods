using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class NymphContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { 196, 195 };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(WorldGen.crimson ? ModContent.ItemType<GrimPedestalCrimson>() : ModContent.ItemType<GrimPedestal>(), 5)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Nymph", (AssetRequestMode)1);

	public override float Difficulty => 4f;
}
