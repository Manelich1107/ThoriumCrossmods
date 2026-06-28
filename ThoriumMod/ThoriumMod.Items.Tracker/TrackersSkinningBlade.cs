using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

[LegacyName(new string[] { "TrackerBlade" })]
public class TrackersSkinningBlade : ModItem
{
	public override void SetDefaults()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 16;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.useTime = 18;
		((ModItem)this).Item.useAnimation = 18;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 5f;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 40, 0);
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTurn = true;
	}

	public override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (!target.boss)
		{
			modPlayer.DropCoins(((Entity)target).Center, target.value * 0.02f, ref modPlayer.itemTrackersSkinningBladeMoney);
		}
	}

	public override void ModifyTooltips(List<TooltipLine> list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).ModifyTooltips(list);
		ThoriumPlayer modPlayer = Main.LocalPlayer.GetThoriumPlayer();
		modPlayer.AddCoinTooltip(list, modPlayer.itemTrackersSkinningBladeMoney);
	}
}
