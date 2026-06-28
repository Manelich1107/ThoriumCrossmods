using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class BigBangCymbals : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override bool CanChangePitch => false;

	public override bool EmpowerOnUse => false;

	public override void SetStaticDefaults()
	{
		base.Empowerments.AddInfo<Damage>((byte)2, 0);
		base.Empowerments.AddInfo<JumpHeight>((byte)3, 0);
		base.Empowerments.AddInfo<FlightTime>((byte)4, 0);
		base.Empowerments.AddInfo<InvincibilityFrames>((byte)4, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 192;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((BardItem)this).InspirationCost = 6;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.reuseDelay = 15;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 22, 0, 0);
		((ModItem)this).Item.rare = 11;
		((ModItem)this).Item.UseSound = SoundID.Item43;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.BigBangCymbals>();
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("FrostwindCymbals").Type, 1).AddIngredient(3467, 5)
				.AddIngredient(calamity.Find<ModItem>("LifeAlloy").Type, 5)
				.AddIngredient(thorium.Find<ModItem>("ShootingStarFragment").Type, 5)
				.AddTile(412)
				.Register();
		}
	}
}
