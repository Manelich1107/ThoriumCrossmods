using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class BannerofWar : AccessoryEffect
{
	internal static int[] combatTime = new int[255];

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<ValkyrienSkyStone>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.BannerofWar>();

	public override void PostUpdateEquips(Player player)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		bool spawnHealing = false;
		if (player.miscCounter % 75 == 0 && combatTime[((Entity)player).whoAmI] > 200)
		{
			spawnHealing = true;
		}
		else if (player.miscCounter % 150 == 0 && combatTime[((Entity)player).whoAmI] > 100)
		{
			spawnHealing = true;
		}
		else if (player.miscCounter % 300 == 0 && combatTime[((Entity)player).whoAmI] > 0)
		{
			spawnHealing = true;
		}
		if (spawnHealing && Main.myPlayer == ((Entity)player).whoAmI)
		{
			NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Center, ((Entity)player).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.BannerofWar>(), 0, 0f, ((Entity)player).whoAmI, (float)PlayerHelper.GetThoriumPlayer(player).bardRangeBoost / 300f + 2f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
