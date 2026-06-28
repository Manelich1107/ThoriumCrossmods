using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class BeholderTentacles : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<CrystallizedFinality>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.BeholderTentacles>();

	public override void OnHitNPCEither(Player player, NPC target, HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
	{
		int i = (AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)ModContent.GetInstance<StriderMouthguard>()) ? 323 : ModContent.BuffType<Singed>());
		if (!target.HasBuff(i))
		{
			target.AddBuff(i, 300, false);
		}
	}

	public override void ModifyHitNPCBoth(Player player, NPC target, ref HitModifiers modifiers, DamageClass damageClass)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (target.HasBuff(ModContent.BuffType<Singed>()) || ((target.HasBuff(24) || target.HasBuff(323)) && AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)ModContent.GetInstance<StriderMouthguard>())) || target.HasBuff(324))
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage += 0.2f;
		}
	}
}
