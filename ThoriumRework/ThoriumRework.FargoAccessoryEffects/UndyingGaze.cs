using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items;
using ThoriumMod.Utilities;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class UndyingGaze : AccessoryEffect
{
	public override Header ToggleHeader => (Header)(object)Header.GetHeader<CrystallizedFinality>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.UndyingGaze>();

	public override void OnHitNPCEither(Player player, NPC target, HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(player);
		int t2 = 0;
		if (hitInfo.Crit)
		{
			t2++;
		}
		if (item != null)
		{
			ModItem modItem = item.ModItem;
			ThoriumItem tt = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
			if (tt != null && tt.radiantLifeCost > 0)
			{
				t2 += tt.radiantLifeCost;
				goto IL_006a;
			}
		}
		if (player.HeldItem != null)
		{
			ModItem modItem2 = player.HeldItem.ModItem;
			ThoriumItem tt2 = (ThoriumItem)(object)((modItem2 is ThoriumItem) ? modItem2 : null);
			if (tt2 != null && tt2.radiantLifeCost > 0)
			{
				t2 += tt2.radiantLifeCost;
			}
		}
		goto IL_006a;
		IL_006a:
		thoriumPlayer.soulEssence += t2;
		if (t2 > 0)
		{
			player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
		}
	}
}
