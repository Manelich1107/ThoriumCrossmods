using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

public class CreativityPotion : BardItem
{
	public override bool CanChangePitch => false;

	public override void SetStaticDefaults()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.ResearchUnlockCount = 20;
		Sets.DrinkParticleColors[((ModItem)this).Item.type] = (Color[])(object)new Color[3]
		{
			new Color(5, 165, 60),
			new Color(50, 210, 40),
			new Color(115, 245, 80)
		};
		SpiritReforgedSupport.RegisterPotionVat(((ModItem)this).Type, new PotionVatInfo(((ModItem)this).Type, new Color(114, 244, 78), isDecorative: true));
	}

	public override void SetBardDefaults()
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
		((ModItem)this).Item.buffType = ModContent.BuffType<CreativityPotionBuff>();
		((ModItem)this).Item.buffTime = MiscHelper.ToTicks(8);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(126, 1);
		obj.AddIngredient(317, 1);
		obj.AddIngredient(ModContent.ItemType<CactusFruit>(), 1);
		obj.AddTile(13);
		obj.Register();
	}
}
