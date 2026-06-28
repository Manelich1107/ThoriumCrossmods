using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;

namespace ThoriumMod.Contracts;

public class BoneLeeContract : MonsterContract
{
	public override bool HasDescriptionCompleted => true;

	public override List<int> RequiredMonsters => new List<int> { 287 };

	public override ContractReward[] Rewards => new ContractReward[7]
	{
		new ContractReward(ModContent.ItemType<TheBlackBlade>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackBow>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackStaff>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackCane>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackDagger>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackScythe>(), 25),
		new ContractReward(ModContent.ItemType<TheBlackOtamatone>(), 25)
	};

	public override Asset<Texture2D> Image => ModContent.Request<Texture2D>("ThoriumMod/UI/Contracts/Lee", (AssetRequestMode)1);

	public override ContractCriterion Criterion => ContractCriterion.LastContract;

	public override float Difficulty => 20f;
}
