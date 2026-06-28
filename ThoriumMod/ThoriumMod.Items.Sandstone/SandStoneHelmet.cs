using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Vanity;

namespace ThoriumMod.Items.Sandstone;

[LegacyName(new string[] { "hSandStoneHelmet" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class SandStoneHelmet : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		Sets.ShimmerTransformToItem[((ModItem)this).Type] = ModContent.ItemType<AncientSandstoneHelmet>();
		Sets.PreventBeardDraw[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		isThrower = true;
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 6, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.defense = 1;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		player.moveSpeed += 0.02f;
		ref StatModifier damage = ref player.GetDamage(DamageClass.Throwing);
		damage += 0.05f;
	}

	public override bool IsArmorSet(Item head, Item body, Item legs)
	{
		if (body.type == ModContent.ItemType<SandStoneMail>())
		{
			return legs.type == ModContent.ItemType<SandStoneGreaves>();
		}
		return false;
	}

	public override void UpdateArmorSet(Player player)
	{
		player.setBonus = "Desert winds have granted you a sandy double jump";
		((ExtraJumpState)(ref player.GetJumpState<ExtraJump>(ExtraJump.SandstormInABottle))).Enable();
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<SandstoneIngot>(), 6);
		obj.AddTile(16);
		obj.Register();
	}
}
