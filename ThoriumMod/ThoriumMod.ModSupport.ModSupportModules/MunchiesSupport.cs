using System;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Depths;
using ThoriumMod.Utilities;

namespace ThoriumMod.ModSupport.ModSupportModules;

[Autoload(/*Could not decode attribute arguments.*/)]
public class MunchiesSupport : ModSupportModule
{
	public static readonly Version version = new Version(1, 3);

	public MunchiesSupport()
		: base("Munchies")
	{
	}

	public override void PostSetupContent()
	{
		AddMultiUseItem((ModItem)(object)ModContent.GetInstance<CrystalWave>(), () => Main.LocalPlayer.GetThoriumPlayer().consumedCrystalWaveCount, () => 5);
		AddSingleUseItem((ModItem)(object)ModContent.GetInstance<AstralWave>(), () => Main.LocalPlayer.GetThoriumPlayer().consumedAstralWave);
		AddInspirationItem(ModContent.GetInstance<InspirationFragment>());
		AddInspirationItem(ModContent.GetInstance<InspirationShard>());
		AddInspirationItem(ModContent.GetInstance<InspirationCrystalNew>());
		AddSingleUseItem((ModItem)(object)ModContent.GetInstance<InspirationGem>(), () => Main.LocalPlayer.GetThoriumPlayer().consumedInspirationGem);
	}

	public void AddInspirationItem(InspirationConsumableBase modItem)
	{
		AddMultiUseItem((ModItem)(object)modItem, () => InspirationItem_GetCount(modItem), () => InspirationItem_GetTotalCount(modItem));
	}

	private static int InspirationItem_GetCount(InspirationConsumableBase modItem)
	{
		InspirationConsumableBase.GetConsumeParameters(modItem, Main.LocalPlayer, out var count, out var _);
		return count;
	}

	private static int InspirationItem_GetTotalCount(InspirationConsumableBase modItem)
	{
		InspirationConsumableBase.GetConsumeParameters(modItem, Main.LocalPlayer, out var _, out var total);
		return total;
	}

	public void AddMultiUseItem(ModItem modItem, Func<int> consumedCount, Func<int> totalCount)
	{
		base.OtherMod.Call(new object[7]
		{
			"AddMultiUseConsumable",
			((ModType)this).Mod,
			version.ToString(),
			modItem,
			"player",
			consumedCount,
			totalCount
		});
	}

	public static int One()
	{
		return 1;
	}

	public void AddSingleUseItem(ModItem modItem, Func<bool> consumed)
	{
		base.OtherMod.Call(new object[6]
		{
			"AddSingleConsumable",
			((ModType)this).Mod,
			version.ToString(),
			modItem,
			"player",
			consumed
		});
	}
}
