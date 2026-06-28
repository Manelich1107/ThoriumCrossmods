using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

public class BloomingSaintessStatue : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 52;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("Turquoise").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 24, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		player.statLifeMax2 += 20;
		player.statManaMax2 += 20;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerTool>.Instance) += 0.12f;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.healBonus += 2;
		player.GetModPlayer<ThorlamityPlayer>().saintessStatue = true;
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage += 0.14f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 0.06f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 8f;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("ArchangelHeart").Type, 1).AddIngredient(thorium.Find<ModItem>("ArchDemonCurse").Type, 1)
				.AddIngredient(calamity.Find<ModItem>("UelibloomBar").Type, 4)
				.AddTile(412)
				.Register();
		}
	}
}
