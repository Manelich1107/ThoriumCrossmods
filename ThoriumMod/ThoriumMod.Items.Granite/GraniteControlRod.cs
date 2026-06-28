using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Items.Granite;

public class GraniteControlRod : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(2291);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GraniteControlRodBobber>();
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.fishingPole = 35;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.shootSpeed = 15f;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<GraniteEnergyCore>(), 10);
		obj.AddTile(16);
		obj.Register();
	}

	public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		lineOriginOffset = new Vector2(42f, -32f);
		lineColor = new Color(33, 192, 252, 100);
	}
}
