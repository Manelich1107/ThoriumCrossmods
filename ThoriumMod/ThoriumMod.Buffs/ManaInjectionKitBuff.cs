using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class ManaInjectionKitBuff : ModBuff
{
	public static LocalizedText DamageText { get; private set; }

	public override void SetStaticDefaults()
	{
		DamageText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Damage", (Func<string>)null);
	}

	public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
	{
		int timeLeft = Main.LocalPlayer.GetThoriumPlayer().accManaInjectionKitTimeLeft;
		tip = DamageText.Format(new object[1] { MathF.Ceiling((float)timeLeft / (float)ManaInjectionKit.TimeLeftScaleFactor) });
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		int timeLeft = (player.GetThoriumPlayer().accManaInjectionKitTimeLeft = player.buffTime[buffIndex]);
		ref StatModifier damage = ref player.GetDamage(DamageClass.Magic);
		damage += (float)timeLeft / (float)ManaInjectionKit.TimeLeftScaleFactor / 100f;
	}
}
