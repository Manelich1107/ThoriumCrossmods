using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "StriderMouthguardCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class StriderMouthguard : SoulsItem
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
		Sets.UseHairColor[((ModItem)this).Item.beardSlot] = false;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 26;
		((ModItem)this).Item.value = Item.sellPrice(0, 5, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.buffImmune[46] = true;
		player.buffImmune[47] = true;
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.StriderMouthguard>(player, ((ModItem)this).Item);
		AccessoryEffectLoader.AddEffect<StriderMouthguard2>(player, ((ModItem)this).Item);
	}
}
