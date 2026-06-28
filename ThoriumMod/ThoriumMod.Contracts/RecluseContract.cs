using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.NPCs;

namespace ThoriumMod.Contracts;

public class RecluseContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int>
	{
		ModContent.NPCType<BrownRecluse>(),
		ModContent.NPCType<BrownRecluseWall>()
	};

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<DridersGrace>(), 8)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Recluse", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.InHardmode;

	public override float Difficulty => 14f;
}
