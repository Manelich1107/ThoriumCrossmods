using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Tiles;

namespace ThoriumMod.Items.BardItems;

[LegacyName(new string[] { "Lute" })]
public class YewWoodLute : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<LifeRegeneration>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 20;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 25;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 30, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = ThoriumSounds.Lute_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<YewWoodLutePro>();
		((ModItem)this).Item.shootSpeed = 3f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<global::ThoriumMod.Items.ArcaneArmor.YewWood>(), 20);
		obj.AddTile(ModContent.TileType<global::ThoriumMod.Tiles.ArcaneArmorFabricator>());
		obj.Register();
	}
}
