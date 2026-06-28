using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Percussion;

public class ProfanedBell : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)3, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 600;
		((BardItem)this).InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 21;
		((ModItem)this).Item.useAnimation = 21;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.UseSound = RagnarokModSounds.calamitybell;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ProfanedBellBlast>();
		((ModItem)this).Item.shootSpeed = 13f;
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<UelibloomBar>(), 10);
		recipe.AddIngredient(ModContent.ItemType<DivineGeode>(), 4);
		recipe.AddTile(412);
		recipe.Register();
	}
}
