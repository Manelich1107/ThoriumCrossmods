using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Buffs;

public class SoulBleed : ModBuff
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Sets.IsATagBuff[((ModBuff)this).Type] = true;
	}

	public override void Update(NPC npc, ref int buffIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (Main.netMode != 0)
		{
			if (npc.HasPlayerTarget)
			{
				player = Main.player[npc.target];
			}
			else
			{
				float maxDistance = 640f;
				Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Player p = enumerator.Current;
					if (((Entity)p).Distance(((Entity)npc).Center) < maxDistance)
					{
						maxDistance = ((Entity)p).Distance(((Entity)npc).Center);
						player = p;
					}
				}
			}
		}
		if (npc.buffTime[buffIndex] % 20 == 0 && Main.netMode != 1 && ((Entity)npc).Distance(((Entity)player).Center) < 640f && player.MinionAttackTargetNPC == ((Entity)npc).whoAmI)
		{
			Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, Vector2.Normalize(((Entity)player).Center - ((Entity)npc).Center) * 8f, ModContent.ProjectileType<global::ThoriumRework.Projectiles.SoulBleed>(), 0, 0f, Main.myPlayer, (float)npc.target, 0f, 0f);
		}
	}

	public override bool ReApply(NPC npc, int time, int buffIndex)
	{
		npc.buffTime[buffIndex] += (int)((float)time * 0.1f) * 10;
		if (npc.buffTime[buffIndex] > 300)
		{
			npc.buffTime[buffIndex] = 300;
		}
		return true;
	}
}
