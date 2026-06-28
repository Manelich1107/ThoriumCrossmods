using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class GildedFlyingFlute : FlyingFlute
{
	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3]
	{
		EpicMouthpiece.Damage,
		EpicMouthpiece.AttackSpeed,
		EpicMouthpiece.WindHomingSpeed
	});

	public override void SetBardDefaults()
	{
		base.SetBardDefaults();
		((ThoriumItem)this).accDamage = "132 basic damage";
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.GildedFlyingFlute>();
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)EpicMouthpiece.Damage / 100f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)EpicMouthpiece.AttackSpeed / 100f;
		thoriumPlayer.bardHomingSpeedBonus += (float)EpicMouthpiece.WindHomingSpeed / 100f;
		thoriumPlayer.bardHomingRangeBonus += 0.3f;
		thoriumPlayer.accWindHoming = true;
		base.UpdateAccessory(player, hideVisual);
	}

	public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		return incomingItem.type != ModContent.ItemType<FlyingFlute>();
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient(ModContent.ItemType<FlyingFlute>(), 1).AddIngredient(ModContent.ItemType<EpicMouthpiece>(), 1)
			.AddTile(114)
			.Register();
	}
}
