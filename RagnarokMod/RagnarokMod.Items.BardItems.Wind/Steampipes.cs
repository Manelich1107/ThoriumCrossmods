using CalamityMod.Items;
using CalamityMod.Items.Materials;
using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.BardPro.Wind;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;

namespace RagnarokMod.Items.BardItems.Wind;

public class Steampipes : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<ResourceRegen>((byte)3, 0);
		base.Empowerments.AddInfo<ResourceMaximum>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 165;
		((BardItem)this).InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 56;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityYellowBuyPrice;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SteampipesPro>();
		((ModItem)this).Item.shootSpeed = 20f;
		((ModItem)this).Item.UseSound = RagnarokModSounds.Steampipes;
		((ModItem)this).Item.useStyle = 5;
		if (!ModLoader.HasMod("Look"))
		{
			((ModItem)this).Item.holdStyle = 3;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(4f, 6f);
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<ScoriaBar>(), 12);
		recipe.AddIngredient(ModContent.ItemType<Bagpipe>(), 1);
		recipe.AddTile(134);
		recipe.Register();
	}
}
