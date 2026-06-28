using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.Items.BossBuriedChampion;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Items.BossGraniteEnergyStorm;
using ThoriumMod.Items.BossQueenJellyfish;
using ThoriumMod.Items.BossStarScouter;
using ThoriumMod.Items.BossTheGrandThunderBird;
using ThoriumMod.Items.BossThePrimordials;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class FargosMutantModSupport : ModSupportModule
{
	public FargosMutantModSupport()
		: base("Fargowiltas")
	{
	}

	public override void PostSetupContent()
	{
		AddFargoSummon(0.9f, ModContent.ItemType<StormFlare>(), () => ThoriumWorld.downedTheGrandThunderBird, Item.buyPrice(0, 5, 0, 0));
		AddFargoSummon(3.1f, ModContent.ItemType<JellyfishResonator>(), () => ThoriumWorld.downedQueenJellyfish, Item.buyPrice(0, 10, 0, 0));
		AddFargoSummon(6.4f, ModContent.ItemType<UnstableCore>(), () => ThoriumWorld.downedGraniteEnergyStorm, Item.buyPrice(0, 15, 0, 0));
		AddFargoSummon(6.5f, ModContent.ItemType<AncientBlade>(), () => ThoriumWorld.downedBuriedChampion, Item.buyPrice(0, 15, 0, 0));
		AddFargoSummon(6.9f, ModContent.ItemType<StarCaller>(), () => ThoriumWorld.downedStarScouter, Item.buyPrice(0, 15, 0, 0));
		AddFargoSummon(7.2f, ModContent.ItemType<StriderTear>(), () => ThoriumWorld.downedBoreanStrider, Item.buyPrice(0, 25, 0, 0));
		AddFargoSummon(7.8f, ModContent.ItemType<VoidLens>(), () => ThoriumWorld.downedFallenBeholder, Item.buyPrice(0, 25, 0, 0));
		AddFargoSummon(13.8f, ModContent.ItemType<AbyssalShadow2>(), () => ThoriumWorld.downedForgottenOne, Item.buyPrice(0, 65, 0, 0));
		AddFargoSummon(19.5f, ModContent.ItemType<DoomSayersCoin>(), () => ThoriumWorld.downedThePrimordials, Item.buyPrice(1, 0, 0, 0));
	}

	private void AddFargoSummon(float weight, int itemType, Func<bool> flag, int value)
	{
		base.OtherMod.Call(new object[5] { "AddSummon", weight, itemType, flag, value });
	}
}
