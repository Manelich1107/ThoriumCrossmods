using SOTS;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;

namespace SOTSBardHealer.Items;

public class SerpentsTongue : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.15f;
		PlayerHelper.GetThoriumPlayer(player).darkAura = true;
		PlayerHelper.GetThoriumPlayer(player).radiantLifeCost = 2;
		SOTSPlayer.ModPlayer(player).HarvestersScythe = true;
		SOTSPlayer obj = SOTSPlayer.ModPlayer(player);
		obj.CritBonusMultiplier += 0.2f;
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("DemonTongue").Type, 1).AddIngredient(sots.Find<ModItem>("HarvestersScythe").Type, 1)
				.AddIngredient(sots.Find<ModItem>("SanguiteBar").Type, 8)
				.AddTile(134)
				.Register();
		}
	}
}
