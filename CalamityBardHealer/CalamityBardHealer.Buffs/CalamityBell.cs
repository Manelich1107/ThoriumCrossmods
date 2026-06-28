using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace CalamityBardHealer.Buffs;

public class CalamityBell : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (player.ownedProjectileCounts[ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.CalamityBell>()] == 0 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile(((Entity)player).GetSource_Misc("God Slayer Deathsinger's Cowl"), player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.CalamityBell>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
