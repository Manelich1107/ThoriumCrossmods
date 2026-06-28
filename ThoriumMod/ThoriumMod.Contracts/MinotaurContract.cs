using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.NPCs;

namespace ThoriumMod.Contracts;

public class MinotaurContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int> { ModContent.NPCType<RagingMinotaur>() };

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<TheseusThread>(), 10)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Minotaur", (AssetRequestMode)1);

	public override float Difficulty => 7f;
}
