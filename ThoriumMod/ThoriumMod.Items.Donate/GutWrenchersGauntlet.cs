using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class GutWrenchersGauntlet : ThoriumItem
{
	public static readonly int DamageMult = 25;

	public static readonly int HealthThreshold = 50;

	public static readonly int DamageBonus = 10;

	public static readonly int LifeSteal = 1;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[4] { DamageMult, HealthThreshold, DamageBonus, LifeSteal });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 7, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(8);
		((ModItem)this).Item.accessory = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		player.endurance -= (float)DamageMult / 100f;
		if ((float)player.statLife < (float)player.statLifeMax2 * ((float)HealthThreshold / 100f))
		{
			ref StatModifier damage = ref player.GetDamage(DamageClass.Generic);
			damage += (float)DamageBonus / 100f;
			player.GetThoriumPlayer().gutWrench = true;
			if (Utils.NextBool(Main.rand))
			{
				Dust obj = Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 90, 0f, 0f, 100, default(Color), 0.75f);
				obj.noGravity = true;
				Vector2 randOffset = default(Vector2);
				((Vector2)(ref randOffset))._002Ector((float)Main.rand.Next(-55, 56), (float)Main.rand.Next(-55, 56));
				obj.position += randOffset;
				obj.velocity = -randOffset * 0.075f;
			}
		}
	}
}
