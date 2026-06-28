using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;

namespace ThoriumMod.Items.Sandstone;

public class aSandstonePickaxe : ModItem
{
	public override void SetDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 16;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.damage = 6;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.pick = 55;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 9, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
		((ModItem)this).Item.attackSpeedOnlyAffectsWeaponAnimation = true;
	}

	public override void HoldItem(Player player)
	{
		if (Utils.NextBool(Main.rand, 180))
		{
			player.AddBuff(ModContent.BuffType<WindBurst>(), 60, true, false);
		}
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SandstoneIngot>(), 9);
		obj.AddTile(16);
		obj.Register();
	}
}
