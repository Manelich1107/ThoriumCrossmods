using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class BoreanStriderAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	private short fangtimer = 0;

	private bool jump = false;

	private short jumptimer;

	private float lockedDirection = 0f;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("BoreanStrider").Type || npc.type == thorium.Find<ModNPC>("BoreanStriderPopped").Type;
	}

	private void shootAdditionalBlizzardFang(NPC npc, Player target, float velocity, short timermax)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		fangtimer++;
		if (fangtimer < timermax)
		{
			return;
		}
		if (fangtimer >= 8000)
		{
			fangtimer = timermax;
		}
		if (Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
		{
			if (Main.netMode != 1)
			{
				Vector2 vector = ((Entity)npc).DirectionTo(((Entity)target).Center);
				Projectile.NewProjectile(((Entity)npc).GetSource_FromAI((string)null), ((Entity)npc).Center, vector * velocity, ModContent.ProjectileType<BlizzardFang>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			fangtimer = 0;
		}
	}

	public override void PostAI(NPC npc)
	{
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().strider))
		{
			return;
		}
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (OtherModsCompat.tbr_loaded || ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return;
			}
			if (((Entity)npc).velocity.Y == 0f && npc.collideY && !jump)
			{
				jump = true;
				jumptimer = 0;
				((Entity)npc).velocity.Y = 0f - Utils.NextFloat(Main.rand, 10f, 18f);
				lockedDirection = (Utils.NextBool(Main.rand) ? Utils.NextFloat(Main.rand, 10f, 20f) : (0f - Utils.NextFloat(Main.rand, 10f, 20f)));
				((Entity)npc).velocity.X = lockedDirection;
			}
			if (jump)
			{
				jumptimer++;
				if (jumptimer < 45)
				{
					((Entity)npc).velocity.Y -= 0.3f;
					((Entity)npc).velocity.X = lockedDirection;
				}
				else if (jumptimer < 200)
				{
					((Entity)npc).velocity.Y += Utils.NextFloat(Main.rand, -0.2f, 0.4f);
					((Entity)npc).velocity.X = lockedDirection;
				}
				else
				{
					jump = false;
					jumptimer = 0;
				}
			}
			Player player = Main.player[npc.target];
			if ((float)npc.life < (float)npc.lifeMax * 0.75f)
			{
				shootAdditionalBlizzardFang(npc, player, 10f, 450);
			}
			else
			{
				shootAdditionalBlizzardFang(npc, player, 10f, 600);
			}
		}
		else if (CalamityGamemodeCheck.isDeath)
		{
			Player player2 = Main.player[npc.target];
			if ((float)npc.life < (float)npc.lifeMax * 0.75f)
			{
				shootAdditionalBlizzardFang(npc, player2, 10f, 1000);
			}
			else
			{
				shootAdditionalBlizzardFang(npc, player2, 10f, 1250);
			}
		}
		else if (CalamityGamemodeCheck.isRevengeance)
		{
			Player player3 = Main.player[npc.target];
			if ((float)npc.life < (float)npc.lifeMax * 0.75f)
			{
				shootAdditionalBlizzardFang(npc, player3, 10f, 1200);
			}
			else
			{
				shootAdditionalBlizzardFang(npc, player3, 10f, 1500);
			}
		}
	}
}
