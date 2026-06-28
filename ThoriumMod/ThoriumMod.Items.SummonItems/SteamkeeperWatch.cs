using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.SummonItems;

public class SteamkeeperWatch : ModItem
{
	public static readonly int DamageBuildupTimerMaxMinutes = 2;

	public static readonly int DamageBuildupTimerMax = DamageBuildupTimerMaxMinutes * 60 * 60;

	public static readonly int DamageBuildupIncrease = 15;

	public static readonly int DamageIncrease = 10;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { DamageIncrease, DamageBuildupIncrease, DamageBuildupTimerMaxMinutes });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Summon);
		damage += (float)DamageIncrease / 100f;
		player.GetThoriumPlayer().accSteamkeeperWatch = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(17, 1);
		obj.AddIngredient(1344, 25);
		obj.AddTile(134);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(709, 1);
		obj2.AddIngredient(1344, 25);
		obj2.AddTile(134);
		obj2.Register();
	}
}
