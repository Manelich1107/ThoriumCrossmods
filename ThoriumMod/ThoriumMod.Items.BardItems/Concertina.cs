using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class Concertina : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<ResourceConsumptionChance>(2);
		Empowerments.AddInfo<ResourceRegen>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 30;
		base.InspirationCost = 5;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 15;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ConcertinaPro>();
		((ModItem)this).Item.shootSpeed = 5f;
	}
}
