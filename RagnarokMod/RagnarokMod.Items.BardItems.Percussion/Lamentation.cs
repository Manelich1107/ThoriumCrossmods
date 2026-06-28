using CalamityMod.Items;
using CalamityMod.Rarities;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Percussion;

public class Lamentation : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<MovementSpeed>((byte)4, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 1350;
		((BardItem)this).InspirationCost = 3;
		((Entity)((ModItem)this).Item).width = 60;
		((Entity)((ModItem)this).Item).height = 60;
		((ModItem)this).Item.useTime = 50;
		((ModItem)this).Item.useAnimation = 50;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CalamityRed>();
		((ModItem)this).Item.UseSound = RagnarokModSounds.calamitybell;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<LamentationPro>();
		((ModItem)this).Item.shootSpeed = 24f;
	}
}
