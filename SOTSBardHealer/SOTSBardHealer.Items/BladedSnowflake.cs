using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class BladedSnowflake : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		((ModItem)this).Item.damage = 27;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 70;
		((Entity)((ModItem)this).Item).height = 70;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 36, 25);
		((ModItem)this).Item.rare = 7;
		((ModItem)this).Item.knockBack = 3.5f;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.maxStack = Item.CommonMaxStack;
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.BladedSnowflake>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod sots = default(Mod);
		if (ModLoader.TryGetMod("SOTS", ref sots))
		{
			((ModItem)this).CreateRecipe(200).AddIngredient(sots.Find<ModItem>("AbsoluteBar").Type, 1).AddTile(134)
				.Register();
		}
	}
}
