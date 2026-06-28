using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Valadium;

public class ValadiumFoeBlaster : ModItem
{
	public override void SetDefaults()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 22;
		((ModItem)this).Item.DamageType = DamageClass.Ranged;
		((Entity)((ModItem)this).Item).width = 30;
		((Entity)((ModItem)this).Item).height = 30;
		((ModItem)this).Item.useTime = 4;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.reuseDelay = 22;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.UseSound = SoundID.Item11;
		((ModItem)this).Item.shoot = 14;
		((ModItem)this).Item.shootSpeed = 11f;
		((ModItem)this).Item.useAmmo = AmmoID.Bullet;
	}

	public override bool? UseItem(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref ((ModItem)this).Item.UseSound, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return ((ModItem)this).UseItem(player);
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2(-10f, 0f);
	}

	public override void HoldItem(Player player)
	{
		player.GetThoriumPlayer().itemValadiumRanged = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ValadiumIngot>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
