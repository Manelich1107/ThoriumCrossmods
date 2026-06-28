using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace RagnarokMod.Items.BardItems.Accessories;

public class SirenScale : BardItem
{
	public override void SetBardDefaults()
	{
		((Entity)((ModItem)this).Item).width = 28;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
		ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage += 0.15f;
		thoriumPlayer.inspirationRegenBonus *= 1.2f;
		RagnarokModPlayer ragPlayer = player.GetRagnarokModPlayer();
		ragPlayer.sirenScale = true;
		ragPlayer.sirenVisualHidden = hideVisual;
	}
}
