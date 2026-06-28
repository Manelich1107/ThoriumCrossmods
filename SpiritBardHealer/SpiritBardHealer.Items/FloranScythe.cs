using Microsoft.Xna.Framework;
using SpiritBardHealer.Projectiles;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace SpiritBardHealer.Items;

public class FloranScythe : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 11;
		base.scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.FloranScythe>();
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override void AddRecipes()
	{
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spirit.Find<ModItem>("FloranBar").Type, 10).AddIngredient(spirit.Find<ModItem>("EnchantedLeaf").Type, 4)
				.AddTile(16)
				.Register();
		}
	}
}
