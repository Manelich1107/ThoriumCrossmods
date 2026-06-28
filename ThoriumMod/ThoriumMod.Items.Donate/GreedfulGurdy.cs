using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class GreedfulGurdy : BardItem
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.String;

	public override void SetStaticDefaults()
	{
		Empowerments.AddInfo<Defense>(2);
		Empowerments.AddInfo<DamageReduction>(2);
	}

	public override void SetBardDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 58;
		base.InspirationCost = 1;
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.holdStyle = 3;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = ThoriumSounds.HurdyGurdy_Sound;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GreedfulGurdyPro>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void BardHoldItem(Player player)
	{
		player.GetThoriumPlayer().itemGreedfulGurdy = true;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-6f, 2f);
	}
}
