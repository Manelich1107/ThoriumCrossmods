using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossLich;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class LichCowl : ThoriumItem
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
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.defense = 10;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.1f;
		player.ThrownCost33 = true;
		player.GetThoriumPlayer().techPointsMax += 2;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<LichCarapace>())
		{
			return legs.type == ModContent.ItemType<LichTalon>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = "Killing an enemy will release a soul fragment\nTouching a soul fragment greatly increases your movement and throwing speed briefly";
		player.GetThoriumPlayer().setLich = true;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawOutlines = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<CursedCloth>(), 8);
		obj.AddTile(134);
		obj.Register();
	}
}
