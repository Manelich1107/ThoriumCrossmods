using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SpookyBardHealer.Buffs;

public class InkLeaking : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI == Main.myPlayer && player.itemTimeMax > 1 && player.buffTime[buffIndex] % (player.itemTimeMax / 2) == 0 && player.HeldItem.ModItem is BardItem)
		{
			float shootSpeed = 4f + player.HeldItem.shootSpeed / 2f;
			int p = Projectile.NewProjectile(player.GetSource_Buff(buffIndex), (((Entity)player).direction < 0) ? ((Entity)player).Left : ((Entity)player).Right, ((Entity)player).velocity + new Vector2((float)((Entity)player).direction * (shootSpeed + (float)Main.rand.Next(4) - 2f), (shootSpeed + (float)Main.rand.Next(4) - 2f) * (0f - player.gravDir)), ModContent.ProjectileType<LeakingInk>(), player.HeldItem.damage, player.HeldItem.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}
}
