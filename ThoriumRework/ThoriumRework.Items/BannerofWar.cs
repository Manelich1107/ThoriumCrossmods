using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "BannerofWarCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class BannerofWar : SoulsItem
{
	public override bool Eternity => true;

	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModLoader.HasMod("FargowiltasSouls") && ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			return ModContent.GetInstance<CompatConfig>().extraItems;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 1;
		((Entity)((ModItem)this).Item).width = 22;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		int combatTime = global::ThoriumRework.FargoAccessoryEffects.BannerofWar.combatTime[((Entity)player).whoAmI];
		global::ThoriumRework.FargoAccessoryEffects.BannerofWar.combatTime[((Entity)player).whoAmI] += ((!PlayerHelper.GetThoriumPlayer(player).OutOfCombat && player.miscCounter % 2 == 0 && combatTime < 300) ? 1 : ((PlayerHelper.GetThoriumPlayer(player).OutOfCombat && combatTime > 0) ? (-1) : 0));
		ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
		damage += (float)combatTime / 1500f;
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		thoriumPlayer.healBonus += (int)((float)combatTime / 60f);
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.BannerofWar>(player, ((ModItem)this).Item);
	}
}
