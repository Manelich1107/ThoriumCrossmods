using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class BandofCratons : AccessoryEffect
{
	private static int[] shield = new int[255];

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<ValkyrienSkyStone>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.BandofCratons>();

	public override void PostUpdateEquips(Player player)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		int shieldHealth = PlayerHelper.GetThoriumPlayer(player).shieldHealth;
		if (shield[((Entity)player).whoAmI] == shieldHealth)
		{
			return;
		}
		int lost = shield[((Entity)player).whoAmI] - shieldHealth;
		if (lost > 0)
		{
			if (lost > 20 && Main.myPlayer == ((Entity)player).whoAmI)
			{
				int[] destroyable = new int[3];
				int pCount = 0;
				Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Projectile p = enumerator.Current;
					if (p.hostile)
					{
						if (pCount >= destroyable.Length)
						{
							break;
						}
						p.hostile = false;
						p.friendly = true;
						if (p.CanBeReflected())
						{
							destroyable[pCount] = ((Entity)p).whoAmI + 1;
							pCount++;
						}
						p.friendly = false;
						p.hostile = true;
					}
				}
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Center, ((Entity)player).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.BandofCratons>(), 0, 0f, ((Entity)player).whoAmI, (float)destroyable[0], (float)destroyable[1], (float)destroyable[2]), 0f, 0f, 0f, 0, 0, 0);
			}
			if (player.statMana < player.statManaMax2)
			{
				PlayerHelper.HealMana(player, lost * 3, true);
			}
			PlayerHelper.GetThoriumPlayer(player).HealInspiration(lost, false);
		}
		shield[((Entity)player).whoAmI] = shieldHealth;
	}

	public override void OnHitNPCEither(Player player, NPC target, HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
	{
		target.AddBuff(ModContent.BuffType<GraniteSurge>(), 300, false);
	}
}
