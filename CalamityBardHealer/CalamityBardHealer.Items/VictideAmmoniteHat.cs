using CalamityMod.CalPlayer;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class VictideAmmoniteHat : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 34;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.defense = 4;
		((ModItem)this).Item.maxStack = 1;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.05f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.inspirationRegenBonus += 0.05f;
	}

	public override void UpdateArmorSet(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		player.GetModPlayer<CalamityPlayer>().victideSet = true;
		player.ignoreWater = true;
		if (Collision.DrownCollision(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, player.gravDir, false))
		{
			ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
			modPlayer.inspirationRegenBonus += 0.1f;
			player.lifeRegen += 3;
		}
		player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.Items.VictideAmmoniteHat.SetBonus") + "\n" + Language.GetTextValue("Mods.CalamityMod.Items.Armor.PreHardmode.VictideBreastplate.CommonSetBonus");
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(calamity.Find<ModItem>("SeaRemains").Type, 3).AddTile(16)
				.Register();
		}
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		Mod calamity = default(Mod);
		if (!ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			return false;
		}
		if (head.type == ((ModItem)this).Type && body.type == calamity.Find<ModItem>("VictideBreastplate").Type)
		{
			return legs.type == calamity.Find<ModItem>("VictideGreaves").Type;
		}
		return false;
	}
}
