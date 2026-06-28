using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.NPCs.Contracts;

namespace ThoriumMod.Contracts;

public class HagContract : MonsterContract
{
	public override List<int> RequiredMonsters => new List<int>
	{
		ModContent.NPCType<BlueHag>(),
		ModContent.NPCType<RedHag>(),
		ModContent.NPCType<GreenHag>(),
		ModContent.NPCType<CyanHag>()
	};

	public override ContractReward[] Rewards => new ContractReward[1]
	{
		new ContractReward(ModContent.ItemType<TotemCaller>(), 5)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Hag", (AssetRequestMode)1);

	public override float Difficulty => 8f;
}
