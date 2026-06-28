using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Projectiles.Healer;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "TranquilLyre" })]
public class SacredLyre : ThoriumItem
{
	public override void SetDefaults()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 40;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		isHealer = true;
		healType = HealType.Ally;
		healAmount = 2;
		healDisplay = true;
		((ModItem)this).Item.mana = 12;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 6f;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 0, 0);
		((ModItem)this).Item.rare = 4;
		Item item = ((ModItem)this).Item;
		SoundStyle item2 = SoundID.Item26;
		((SoundStyle)(ref item2)).PitchVariance = 0.18f;
		item.UseSound = ((SoundStyle)(ref item2)).WithVolumeScale(0.5f);
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<SacredLyrePro>();
		((ModItem)this).Item.shootSpeed = 12f;
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(2f, 0f);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HallowedCharm>(), 10);
		obj.AddIngredient(ModContent.ItemType<PurifiedShards>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
