using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossLich;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class Phylactery : ThoriumItem
{
	public static readonly int HealAmountPercent = 25;

	public static readonly int CooldownMinutes = 4;

	public static readonly int LifeRecovery = 5;

	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[3] { HealAmountPercent, CooldownMinutes, LifeRecovery });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 6, 0, 0);
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.expert = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Vector2 balloonPosition = player.GetBalloonPosition();
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(0f, -16f);
		float intensity = 0.2f;
		Vector2 val = balloonPosition + offset;
		Color val2 = new Color(204, 255, 232);
		Lighting.AddLight(val, ((Color)(ref val2)).ToVector3() * intensity);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!thoriumPlayer.debuffRevivalExhaustion)
		{
			thoriumPlayer.lifeRecovery += LifeRecovery;
			player.AddBuff(ModContent.BuffType<PhylacteryBuff>(), 60, true, false);
		}
	}
}
