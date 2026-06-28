using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public abstract class SawbladeItemBase : ThoriumItem
{
	public static LocalizedText CommonTooltipText { get; private set; }

	public virtual int PrimaryIngredientType => 0;

	public virtual int PrimaryIngredientAmount => 0;

	public sealed override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 99;
		string category = ((ModItem)this).LocalizationCategory + ".Sawblade.";
		if (CommonTooltipText == null)
		{
			CommonTooltipText = ((ModType)this).Mod.GetLocalization(category + "CommonTooltip", (Func<string>)null);
		}
		Sets.IsSpecialist[((ModItem)this).Item.ammo] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.ammo = ModContent.ItemType<Sawblade>();
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.damage = 16;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 0, 15);
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override void AddRecipes()
	{
		Recipe recipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleManHacker, ((ModItem)this).Type, 100);
		recipe.AddIngredient(ModContent.ItemType<Sawblade>(), 100);
		if (PrimaryIngredientType > 0 && PrimaryIngredientAmount > 0)
		{
			recipe.AddIngredient(PrimaryIngredientType, PrimaryIngredientAmount);
			recipe.AddTile(134);
			recipe.Register();
			return;
		}
		throw new Exception("PrimaryIngredientType or PrimaryIngredientAmount do not have proper values!");
	}
}
