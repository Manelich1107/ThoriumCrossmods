using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ThoriumMod.Items.MagicItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class WhiteKnightTabard : ModItem
{
	public static readonly int Damage = 5;

	public static readonly int CritChance = 6;

	private int backSlot = -1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[2] { Damage, CritChance });

	public override void Load()
	{
		if (!Main.dedServ)
		{
			backSlot = EquipLoader.AddEquipTexture(((ModType)this).Mod, ((ModItem)this).Texture + "_Back", (EquipType)5, (ModItem)null, ((ModType)this).Name + "_Back", (EquipTexture)null);
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.IncludedCapeBack[((ModItem)this).Item.bodySlot] = backSlot;
		Sets.IncludedCapeBackFemale[((ModItem)this).Item.bodySlot] = backSlot;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 60, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.defense = 14;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)Damage / 100f;
		player.GetCritChance(DamageClass.Magic) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<HallowedCharm>(), 18);
		obj.AddTile(134);
		obj.Register();
	}
}
