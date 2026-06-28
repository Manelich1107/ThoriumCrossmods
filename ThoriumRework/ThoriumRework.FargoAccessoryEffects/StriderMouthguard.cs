using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Utilities;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class StriderMouthguard : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<CrystallizedFinality>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.StriderMouthguard>();

	public override void OnHitNPCEither(Player player, NPC target, HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
	{
		bool tentacleSynergy = AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)ModContent.GetInstance<BeholderTentacles>());
		bool hellfire = tentacleSynergy && target.HasBuff(323);
		if (target.HasBuff(44) || hellfire || target.HasBuff(324))
		{
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
			thoriumPlayer.shieldHealth++;
		}
		else
		{
			target.AddBuff(tentacleSynergy ? 324 : 44, 300, false);
		}
		if (hellfire)
		{
			target.AddBuff(324, 300, false);
		}
	}
}
