using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace CalamityBardHealer.Items;

public class OmniSpeaker : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 46;
		((Entity)((ModItem)this).Item).height = 50;
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("CosmicPurple").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.value = Item.sellPrice(0, 28, 0, 0);
		((ModItem)this).Item.maxStack = 1;
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateEquip(Player player)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.15f;
		player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 15f;
		player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 0.15f;
		player.GetModPlayer<ThoriumPlayer>().accBrassMute2 = true;
		player.GetModPlayer<ThoriumPlayer>().accWindHoming = true;
		ThoriumPlayer modPlayer = player.GetModPlayer<ThoriumPlayer>();
		modPlayer.bardBounceBonus += 3;
		player.GetModPlayer<ThorlamityPlayer>().omniSpeaker = true;
		ThoriumPlayer modPlayer2 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer2.bardRangeBoost += 750;
		ThoriumPlayer modPlayer3 = player.GetModPlayer<ThoriumPlayer>();
		modPlayer3.bardBuffDuration += 120;
		player.GetModPlayer<ThoriumPlayer>().accPercussionTuner2 = true;
	}

	public override void AddRecipes()
	{
		Mod calamity = default(Mod);
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity) && ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("TerrariumSurroundSound").Type, 1).AddIngredient(ModContent.ItemType<TreeWhispererAmulet>(), 1)
				.AddIngredient(3467, 8)
				.AddIngredient(calamity.Find<ModItem>("AscendantSpiritEssence").Type, 4)
				.AddTile((int)((ModBlockType)calamity.Find<ModTile>("CosmicAnvil")).Type)
				.Register();
		}
	}
}
