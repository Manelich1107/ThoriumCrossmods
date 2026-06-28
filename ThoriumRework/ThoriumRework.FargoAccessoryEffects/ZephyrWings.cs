using System;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class ZephyrWings : AccessoryEffect
{
	internal static int[] zephyrResetTimer = new int[255];

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<SierraChimera>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.ZephyrWings>();

	public override void PostUpdateEquips(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile p = enumerator.Current;
			if (p.owner == ((Entity)player).whoAmI && p.ModProjectile is ZephyrsGripHatchlingPro && p.ai[1] > 0f)
			{
				player.wingTime = player.wingTimeMax;
				zephyrResetTimer[((Entity)player).whoAmI] = 0;
				return;
			}
		}
		ThoriumPlayer t = PlayerHelper.GetThoriumPlayer(player);
		if (!t.zephyrsGripCanSpawnHatchling && ++zephyrResetTimer[((Entity)player).whoAmI] > 240)
		{
			t.zephyrsGripCanSpawnHatchling = true;
			zephyrResetTimer[((Entity)player).whoAmI] = 0;
		}
		else if (t.zephyrsGripCanSpawnHatchling)
		{
			zephyrResetTimer[((Entity)player).whoAmI] = 0;
		}
		if (zephyrResetTimer[((Entity)player).whoAmI] > 0)
		{
			CooldownBarManager.Activate("ZephyrHatchlingCooldown", ModContent.Request<Texture2D>("ThoriumRework/Items/ZephyrWings", (AssetRequestMode)2).Value, Color.Aquamarine, (Func<float>)(() => (zephyrResetTimer[((Entity)player).whoAmI] != 0) ? ((float)zephyrResetTimer[((Entity)player).whoAmI] / 240f) : 1f), false, 0, (Func<bool>)(() => AccessoryEffectLoader.HasEffect(player, (AccessoryEffect)(object)this)), 1);
		}
	}

	public override void OnHitNPCWithProj(Player player, Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		zephyrResetTimer[((Entity)player).whoAmI] += damageDone;
	}
}
