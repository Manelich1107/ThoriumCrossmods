using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossThePrimordials.Aqua;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class TideTurnersGaze : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 9, 0, 0);
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		((ModItem)this).Item.defense = 18;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.4f;
		player.ThrownCost50 = true;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.techPointsMax += 2;
		thoriumPlayer.tideOverflow = true;
		thoriumPlayer.armTideCrown = true;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<TideTurnerBreastplate>())
		{
			return legs.type == ModContent.ItemType<TideTurnerGreaves>();
		}
		return false;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
		player.armorEffectDrawShadowSubtle = true;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = "Throwing damage has a 20% chance to unleash aquatic homing daggers all around you";
		player.GetThoriumPlayer().setTideCrown = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<OceanEssence>(), 3);
		obj.AddTile(412);
		obj.Register();
	}
}
