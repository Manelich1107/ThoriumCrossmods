using Microsoft.Xna.Framework;
using RagnarokMod.Projectiles.Accessories;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Buffs;

public class LeviathanHeartBubble : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		player.endurance += 0.05f;
		EnsureBubbleProjectile(player, isCorrupted: false);
	}

	internal static void EnsureBubbleProjectile(Player player, bool isCorrupted)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			return;
		}
		float corruptedFlag = (isCorrupted ? 1f : 0f);
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.owner == ((Entity)player).whoAmI && p.ModProjectile is LeviathanHeartBubbleProj && p.ai[1] == corruptedFlag)
			{
				return;
			}
		}
		Projectile.NewProjectile(player.GetSource_Buff(0), ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<LeviathanHeartBubbleProj>(), 0, 0f, ((Entity)player).whoAmI, 0f, corruptedFlag, 0f);
	}
}
