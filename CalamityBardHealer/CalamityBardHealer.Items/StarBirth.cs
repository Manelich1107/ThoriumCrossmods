using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class StarBirth : ThoriumItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CatalystMod");
	}

	public override void SetStaticDefaults()
	{
		Item.staff[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		base.healType = (HealType)3;
		base.healAmount = 13;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
		base.isHealer = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance;
		((ModItem)this).Item.mana = 25;
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 52;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			((ModItem)this).Item.rare = catalyst.Find<ModRarity>("SuperbossRarity").Type;
			((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.StarBirth>();
		}
		else
		{
			((ModItem)this).Item.rare = 10;
		}
		((ModItem)this).Item.UseSound = SoundID.Item20;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.shootSpeed = 10f;
	}

	public override void AddRecipes()
	{
		Mod catalyst = default(Mod);
		if (ModLoader.TryGetMod("CatalystMod", ref catalyst))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<GelatinTherapy>(), 1).AddIngredient(ModContent.ItemType<LostOasis>(), 1)
				.AddIngredient(catalyst.Find<ModItem>("MetanovaBar").Type, 5)
				.AddTile(412)
				.Register();
		}
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
