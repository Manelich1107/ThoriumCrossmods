using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class BloodyHighClaws : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 60;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 8;
		((ModItem)this).Item.useAnimation = 8;
		((ModItem)this).Item.scale = 1.2f;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (hit.Crit)
		{
			target.AddBuff(ModContent.BuffType<Gouge>(), 60, false);
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBloodyHighClaw, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(3013, 1);
		donatorRecipe.AddRecipeGroup(ThoriumRecipes.AnyAdamantiteBarGroup, 10);
		donatorRecipe.AddIngredient(521, 20);
		donatorRecipe.AddIngredient(547, 5);
		donatorRecipe.AddTile(134);
		donatorRecipe.Register();
	}
}
