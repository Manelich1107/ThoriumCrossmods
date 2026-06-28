using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class AerospecHeadphones : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 80, 0);
		((ModItem)this).Item.defense = 3;
		((ModItem)this).Item.maxStack = 1;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.08f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.08f;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardHomingSpeedBonus += 0.1f;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.inspirationRegenBonus += 0.05f;
		player.GetModPlayer<CalamityPlayer>().aeroSet = true;
		player.noFallDmg = true;
		player.moveSpeed += 0.05f;
		player.GetModPlayer<ThoriumPlayer>().accWindHoming = true;
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.AerospecHeadphones.SetBonus") + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PreHardmode.AerospecBreastplate.CommonSetBonus", (object)25);
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("AerialiteBar").Type, 5).AddIngredient(824, 3)
				.AddIngredient(320, 1)
				.AddTile(16)
				.Register();
		}
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("AerospecBreastplate").Type)
		{
			return legs.type == calamity.Find<ModItem>("AerospecLeggings").Type;
		}
		return false;
	}
}
