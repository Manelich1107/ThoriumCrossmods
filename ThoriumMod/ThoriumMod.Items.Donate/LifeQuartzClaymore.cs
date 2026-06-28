using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class LifeQuartzClaymore : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 12;
		isHealer = true;
		healDisplay = true;
		healType = HealType.LifeSteal;
		healAmount = 1;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 50, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(2);
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		if (target.IsHostile())
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			player.HealLife(1 + thoriumPlayer.healBonus);
		}
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorWeapons.toggleLifeQuartzClaymore, ((ModItem)this).Type);
		donatorRecipe.AddIngredient(29, 1);
		donatorRecipe.AddIngredient(ModContent.ItemType<LifeQuartz>(), 10);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}
}
