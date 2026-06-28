using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

[LegacyName(new string[] { "SpiritFlame" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class InnerFlame : ThoriumItem
{
	public static readonly int Heal = 2;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { Heal });

	public override void SetDefaults()
	{
		isHealer = true;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetThoriumPlayer().innerFlame.Set(((ModItem)this).Item);
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Vector2 balloonPosition = player.GetBalloonPosition();
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(0f, -16f);
		float intensity = 0.4f;
		Vector2 val = balloonPosition + offset;
		Color val2 = new Color(0, 100, 255);
		Lighting.AddLight(val, ((Color)(ref val2)).ToVector3() * intensity);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(154, 30);
		obj.AddIngredient(ModContent.ItemType<SpiritDroplet>(), 15);
		obj.AddTile(114);
		obj.Register();
	}
}
