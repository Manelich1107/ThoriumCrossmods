using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Items.Misc;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Consumable;

public class ArtilleryPotion : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(250, 140, 30),
			new Color(140, 60, 0),
			new Color(80, 5, 10)
		};
		SpiritReforgedSupport.RegisterPotionVat(((ModItem)this).Type, new PotionVatInfo(((ModItem)this).Type, new Color(163, 85, 23), isDecorative: true));
	}

	public override void SetDefaults()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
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
		((ModItem)this).Item.buffType = ModContent.BuffType<ArtilleryBuff>();
		((ModItem)this).Item.buffTime = MiscHelper.ToTicks(8);
	}

	public override bool? UseItem(Player player)
	{
		player.ClearBuff(110);
		return ((ModItem)this).UseItem(player);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(126, 1);
		obj.AddIngredient(315, 1);
		obj.AddIngredient(ModContent.ItemType<FlamingCrackGut>(), 1);
		obj.AddTile(13);
		obj.Register();
	}
}
