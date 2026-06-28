using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Projectiles.LightPets;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "JonesLockBox" })]
public class DavyJonesLockBox : PetItemBase
{
	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<DavyJonesLockBoxPro>(), ModContent.BuffType<DavyJonesLockBoxBuff>());
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		base.ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		modPlayer.AddCoinTooltip(list, modPlayer.petDavyJonesLockBoxMoney);
	}
}
