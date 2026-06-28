using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.Donate;

public class CallofCthulhu : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<Defense>(3);
		Empowerments.AddInfo<LifeRegeneration>(2);
		Empowerments.AddInfo<DamageReduction>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 102;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.UseSound = ThoriumSounds.Nocturne_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CallofCthulhuPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-12f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleCallofCthulhu, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(ModContent.ItemType<SirensLyre>(), 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<AbyssalShadow2>(), 3);
		donatorRecipe.AddTile(412);
		donatorRecipe.Register();
	}
}
