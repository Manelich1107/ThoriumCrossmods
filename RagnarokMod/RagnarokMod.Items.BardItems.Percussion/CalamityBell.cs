using CalamityMod.Items;
using RagnarokMod.Projectiles.BardPro.Percussion;
using RagnarokMod.Sounds;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Percussion;

public class CalamityBell : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<MovementSpeed>((byte)2, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)2, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)2, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 180;
		((BardItem)this).InspirationCost = 2;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityLimeBuyPrice;
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.UseSound = RagnarokModSounds.calamitybell;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<CalamityBellPro>();
		((ModItem)this).Item.shootSpeed = 20f;
	}
}
