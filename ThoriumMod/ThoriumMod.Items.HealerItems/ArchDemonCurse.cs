using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.HealerItems;

public class ArchDemonCurse : ThoriumItem
{
	public static readonly int MaxLife = 20;

	public static readonly int AttackSpeed = 10;

	public static readonly int Damage = 20;

	public static readonly int CritChance = 12;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { MaxLife, AttackSpeed, Damage, CritChance });

	public override void SetDefaults()
	{
		isDarkHealer = true;
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 8, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.darkAura = true;
		thoriumPlayer.accArchDemonCurse = true;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += (float)Damage / 100f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += (float)AttackSpeed / 100f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += CritChance;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(ModContent.ItemType<ClericEmblem>(), 1);
		obj.AddIngredient(ModContent.ItemType<DarkGlaze>(), 1);
		obj.AddIngredient(ModContent.ItemType<SeraphimIdol>(), 1);
		obj.AddIngredient(548, 5);
		obj.AddIngredient(549, 5);
		obj.AddIngredient(547, 5);
		obj.AddTile(114);
		obj.Register();
	}
}
