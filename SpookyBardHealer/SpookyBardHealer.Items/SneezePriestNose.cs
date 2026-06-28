using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace SpookyBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SneezePriestNose : ModItem
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 4;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
	}

	public override void UpdateArmorSet(Player player)
	{
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus++;
		player.setBonus = Language.GetTextValue("Mods.SpookyBardHealer.Items.SneezePriestNose.SetBonus");
		player.GetModPlayer<SpookiumPlayer>().SneezeSet = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.25f;
		ref StatModifier damage2 = ref player.GetDamage(DamageClass.Generic);
		damage2 -= 0.15f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus++;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spooky = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Spooky", ref spooky))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("EbonHood").Type, 1).AddIngredient(spooky.Find<ModItem>("SnotGlob").Type, 9)
				.AddTile(16)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.ModItem is SneezePriestRobe)
		{
			return legs.ModItem is SneezePriestGreaves;
		}
		return false;
	}
}
