using Microsoft.Xna.Framework;
using SOTSBardHealer.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SOTSBardHealer.Items;

public class GoopwoodSplit : ThoriumItem, VoidHybrid
{
	public int VoidCost => 12;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerTomahawk = true;
		((ModItem)this).Item.damage = 42;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 44;
		((Entity)((ModItem)this).Item).height = 44;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.knockBack = 3.5f;
		((ModItem)this).Item.useTime = 26;
		((ModItem)this).Item.useAnimation = 26;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SOTSBardHealer.Projectiles.GoopwoodSplit>();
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
			((ModItem)this).CreateRecipe(1).AddIngredient(sots.Find<ModItem>("CorrosiveGel").Type, 28).AddIngredient(sots.Find<ModItem>("Wormwood").Type, 24)
				.AddTile(16)
				.Register();
		}
	}

	public override bool RangedPrefix()
	{
		return true;
	}
}
