using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;

namespace ThoriumMod.Items.ThrownItems;

public class WhiteDwarfFragment : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 25;
		Sets.ItemIconPulse[((ModItem)this).Item.type] = true;
		Sets.ItemNoGravity[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 20, 0);
		((ModItem)this).Item.rare = 9;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CelestialFragment>(), 1);
		obj.AddIngredient(ModContent.ItemType<ShootingStarFragment>(), 1);
		obj.AddTile(412);
		obj.DisableDecraft();
		obj.Register();
	}
}
