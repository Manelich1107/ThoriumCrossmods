using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BardItems;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MaestroSuit : BardItem
{
	public static readonly int Damage = 14;

	public static readonly int CritChance = 4;

	public static readonly int NoteDropChance = 10;

	public static readonly int EmpowermentDuration = 3;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { Damage, CritChance, NoteDropChance, EmpowermentDuration });

	public override void SetStaticDefaults()
	{
		Sets.HidesHands[((ModItem)this).Item.bodySlot] = false;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.defense = 21;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += (float)Damage / 100f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += CritChance;
		thoriumPlayer.bardResourceDropBoost += (float)NoteDropChance / 100f;
		thoriumPlayer.bardBuffDuration += (short)(EmpowermentDuration * 60);
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<DarkMatter>(), 8);
		obj.AddIngredient(225, 12);
		obj.AddTile(134);
		obj.Register();
	}
}
