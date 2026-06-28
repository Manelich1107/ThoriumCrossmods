using Microsoft.Xna.Framework;
using Spooky.Core;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace SpookyBardHealer.Items;

public class GastricJuices : ThoriumItem, ICauldronOutput
{
	public override void SetDefaults()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 15;
		base.isHealer = true;
		base.healType = (HealType)3;
		base.healAmount = 3;
		base.healDisplay = true;
		((ModItem)this).Item.mana = 15;
		((Entity)((ModItem)this).Item).width = 48;
		((Entity)((ModItem)this).Item).height = 84;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.buyPrice(0, 20, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("Spooky").Find<ModRarity>("SentientRarity").Type;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.GastricJuices>();
		((ModItem)this).Item.shootSpeed = 14f;
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("PurifiedWater").Type, 500).AddIngredient(spooky.Find<ModItem>("SentientHeart").Type, 1)
				.AddTile((int)((ModBlockType)spooky.Find<ModTile>("Cauldron")).Type)
				.Register();
		}
	}
}
