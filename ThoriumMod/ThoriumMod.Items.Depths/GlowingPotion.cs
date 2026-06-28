using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Depths;

public class GlowingPotion : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(110, 90, 0),
			new Color(220, 180, 0),
			new Color(255, 225, 80)
		};
		SpiritReforgedSupport.RegisterPotionVat(((ModItem)this).Type, new PotionVatInfo(((ModItem)this).Type, new Color(255, 223, 81), isDecorative: true));
	}

	public override void SetDefaults()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 17;
		((ModItem)this).Item.useAnimation = 17;
		((ModItem)this).Item.useStyle = 9;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 2, 0);
		((ModItem)this).Item.consumable = true;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item3;
		((ModItem)this).Item.buffType = ModContent.BuffType<GlowingPotionBuff>();
		((ModItem)this).Item.buffTime = MiscHelper.ToTicks(8);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(126, 1);
		obj.AddIngredient(313, 1);
		obj.AddIngredient(ModContent.ItemType<MarineKelp>(), 1);
		obj.AddIngredient(4412, 1);
		obj.AddTile(13);
		obj.Register();
	}
}
