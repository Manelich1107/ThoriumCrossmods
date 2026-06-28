using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Misc;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class HallowedGuise : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.defense = 8;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.25f;
		player.GetAttackSpeed(DamageClass.Throwing) += 0.08f;
		player.GetCritChance(DamageClass.Throwing) += 8f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == 551 || body.type == 4900)
		{
			if (legs.type != 552)
			{
				return legs.type == 4901;
			}
			return true;
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.GetThoriumPlayer();
		player.setBonus = "Become immune after striking an enemy,\nand increases your maximum technique points by 2";
		player.onHitDodge = true;
		player.GetThoriumPlayer().techPointsMax += 2;
	}

	public override void ArmorSetShadows(Player player)
	{
		player.armorEffectDrawShadow = true;
		player.armorEffectDrawShadowSubtle = true;
		player.armorEffectDrawOutlines = true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(1225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
