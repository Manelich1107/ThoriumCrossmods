using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SpookyBardHealer.Buffs;

public class SerSemisonic : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int p = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.SerSemisonic>();
		if (((Entity)player).whoAmI == Main.myPlayer && player.ownedProjectileCounts[p] <= 0)
		{
			p = Projectile.NewProjectile(player.GetSource_Buff(buffIndex), ((Entity)player).Top, Vector2.Zero, p, 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
