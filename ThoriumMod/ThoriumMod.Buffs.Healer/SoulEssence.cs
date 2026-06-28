using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Healer;

public class SoulEssence : ModBuff
{
	public static readonly int MaxStack = 5;

	public static LocalizedText StacksText { get; private set; }

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		StacksText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Stacks", (Func<string>)null);
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		tip = StacksText.Format(new object[3]
		{
			MaxStack,
			HealLife(thoriumPlayer.healBonus),
			HealMana(thoriumPlayer.healBonus)
		});
		rare = 3;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetThoriumPlayer().soulEssenceTimer = 5;
	}

	public static int HealLife(int healBonus)
	{
		return 1 + healBonus;
	}

	public static int HealMana(int healBonus)
	{
		return 4 * (1 + healBonus);
	}
}
