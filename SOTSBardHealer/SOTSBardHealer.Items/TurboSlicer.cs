using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace SOTSBardHealer.Items;

public class TurboSlicer : ScytheItem, VoidHybrid
{
	internal int charge;

	public int VoidCost => 4;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 62;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ThoriumItem)this).isHealer = true;
		((Entity)((ModItem)this).Item).width = 68;
		((Entity)((ModItem)this).Item).height = 56;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 25, 0);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.TurboSlicer>();
		Item item = ((ModItem)this).Item;
		item.useTime /= 2;
		Item item2 = ((ModItem)this).Item;
		item2.useAnimation /= 2;
	}

	public override void HoldItem(Player player)
	{
		bool beingUsed = player.controlUseItem || player.itemAnimation > 0 || player.itemTime > 0 || player.ownedProjectileCounts[((ModItem)this).Item.shoot] > 0;
		if (beingUsed ? (charge >= 100) : (charge > 100))
		{
			charge = 100;
		}
		else if (beingUsed)
		{
			charge++;
		}
		else
		{
			charge -= 10;
		}
		if (charge < 0 || (charge >= 100 && player.ownedProjectileCounts[ModContent.ProjectileType<TurboSlicerThrown>()] > 0))
		{
			charge = 0;
		}
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("AbsoluteBar").Type, 10).AddIngredient(thorium.Find<ModItem>("IceShaver").Type, 1)
				.AddIngredient(thorium.Find<ModItem>("AquaiteScythe").Type, 1)
				.AddTile(134)
				.Register();
		}
	}
}
