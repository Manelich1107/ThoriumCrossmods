using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class QueenJellyPin : AccessoryEffect
{
	public override bool MinionEffect => true;

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<SierraChimera>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.QueenJellyPin>();

	public override void PostUpdateMiscEffects(Player player)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			return;
		}
		int type = ModContent.ProjectileType<global::ThoriumRework.Projectiles.QueenJellyPin>();
		if (player.ownedProjectileCounts[type] < 6)
		{
			for (int i = 0; i < 6; i++)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((AccessoryEffect)this).GetSource_EffectItem(player), ((Entity)player).Center, Utils.NextVector2Circular(Main.rand, 16f, 16f), type, 1, 0f, ((Entity)player).whoAmI, (float)i / 6f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}
}
