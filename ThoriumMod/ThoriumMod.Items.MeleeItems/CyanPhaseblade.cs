using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;

namespace ThoriumMod.Items.MeleeItems;

public class CyanPhaseblade : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.CloneDefaults(198);
	}

	public override void MeleeEffects(Player player, Rectangle hitbox)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = player.itemLocation + new Vector2(6f + ((Entity)player).velocity.X, 14f);
		Color cyan = Color.Cyan;
		Lighting.AddLight(val, ((Color)(ref cyan)).ToVector3() * 0.45f);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(117, 15);
		obj.AddIngredient(ModContent.ItemType<Aquamarine>(), 10);
		obj.AddTile(16);
		obj.Register();
	}
}
