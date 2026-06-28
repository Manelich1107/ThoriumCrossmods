using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumMod.Items.BardItems;

public class JarOMayo : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Percussion;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<AquaticAbility>(1);
		Empowerments.AddInfo<JumpHeight>(1);
	}

	public override void SetBardDefaults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 22;
		base.InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item19;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<JarOMayoPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}
}
