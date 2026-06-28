using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.FargoAccessoryEffects;

namespace ThoriumRework.Items;

[LegacyName(new string[] { "StarScoutReticleCosmetic" })]
[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class StarScoutReticle : SoulsItem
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
		Sets.DrawInFaceFlowerLayer[((ModItem)this).Item.faceSlot] = true;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.defense = 1;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 0, 0);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.nightVision = true;
		if (player.ZoneSkyHeight && player.suffocateDelay < 5)
		{
			player.buffImmune[68] = true;
		}
		AccessoryEffectLoader.AddEffect<global::ThoriumRework.FargoAccessoryEffects.StarScoutReticle>(player, ((ModItem)this).Item);
	}
}
