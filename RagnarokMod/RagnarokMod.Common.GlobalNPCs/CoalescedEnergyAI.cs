using System;
using Microsoft.Xna.Framework;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class CoalescedEnergyAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int distance;

	public bool distanceShift;

	public float rot;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("CoalescedEnergy").Type;
	}

	public override bool PreAI(NPC npc)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().granite))
		{
			return true;
		}
		if (CalamityGamemodeCheck.isBossrush)
		{
			if (OtherModsCompat.tbr_loaded)
			{
				return true;
			}
			if (ModContent.GetInstance<BossConfig>().bossrush != ThoriumBossRework_selection_mode.Ragnarok)
			{
				return true;
			}
			if (npc.ai[2] >= 1300f)
			{
				Player player = Main.player[npc.target];
				if (Main.netMode != 1)
				{
					((Entity)npc).active = false;
					npc.life = 0;
					if (Main.netMode == 2)
					{
						NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
					}
				}
				float num = 50f;
				for (int i = 0; (float)i < num; i++)
				{
					Vector2 vector = Vector2.UnitX * 0f;
					vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num)), default(Vector2)) * new Vector2(10f, 10f);
					vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(((Entity)npc).velocity * 0.1f), default(Vector2));
					int num3 = Dust.NewDust(((Entity)npc).Center, 0, 0, 15, 0f, 0f, 75, default(Color), 1.25f);
					Main.dust[num3].noGravity = true;
					Main.dust[num3].position = ((Entity)npc).Center + vector;
					Main.dust[num3].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 4f;
				}
				if (!player.dead)
				{
					SoundEngine.PlaySound(ref SoundID.Item94, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1)
					{
						IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
						Vector2 vector2 = default(Vector2);
						((Vector2)(ref vector2))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 30f);
						Vector2 vector3 = ((Entity)player).DirectionFrom(vector2);
						Projectile.NewProjectile(source_FromAI, vector2, vector3 * 32f, ModContent.ProjectileType<GraniteCharge>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
				}
				npc.ai[2] = 0f;
				return false;
			}
			return true;
		}
		return true;
	}
}
