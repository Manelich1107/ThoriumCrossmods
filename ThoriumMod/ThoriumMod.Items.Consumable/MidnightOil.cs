using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Consumable;

public class MidnightOil : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 30;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(25, 20, 35),
			new Color(70, 60, 100),
			new Color(115, 100, 165)
		};
		ThoriumCacheHandler.ItemHealingPotionEffects[((ModItem)this).Item.type] = delegate(Player player)
		{
			player.AddBuff(ModContent.BuffType<MidnightOilBuff>(), 600, true, false);
		};
	}

	public override void SetDefaults()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.healLife = 75;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.potion = true;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.UseSound = SoundID.Item3;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(154, 4);
		obj.AddIngredient(28, 2);
		obj.AddTile(13);
		obj.Register();
	}
}
