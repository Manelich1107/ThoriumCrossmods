using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Common.Configs;
using RagnarokMod.Common.ModSystems;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Buffs;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Projectiles.Boss;

namespace RagnarokMod.Common.GlobalNPCs;

public class ViscountAI : GlobalNPC
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	public int counting;

	public int counter;

	public int rage;

	public int flux;

	public int dodgeTimer;

	public bool shift;

	public bool openMouth;

	public bool blood;

	public bool stomp;

	public bool stomped;

	public bool scream;

	public override bool InstancePerEntity => true;

	public string Texture_viscount => "ThoriumMod/NPCs/BossViscount/Viscount";

	public string Texture_viscountglow => "ThoriumMod/NPCs/BossViscount/Viscount_Glow";

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation)
	{
		return npc.type == thorium.Find<ModNPC>("Viscount").Type;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter writer)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
		{
			BitsByte bitsByte = default(BitsByte);
			((BitsByte)(ref bitsByte))[0] = npc.aiStyle == -1;
			((BitsByte)(ref bitsByte))[1] = openMouth;
			((BitsByte)(ref bitsByte))[2] = blood;
			((BitsByte)(ref bitsByte))[3] = stomp;
			((BitsByte)(ref bitsByte))[4] = stomped;
			((BitsByte)(ref bitsByte))[5] = scream;
			writer.Write(BitsByte.op_Implicit(bitsByte));
		}
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader reader)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
		{
			BitsByte bitsByte = BitsByte.op_Implicit(reader.ReadByte());
			npc.aiStyle = (((BitsByte)(ref bitsByte))[0] ? (-1) : (-2));
			openMouth = ((BitsByte)(ref bitsByte))[1];
			blood = ((BitsByte)(ref bitsByte))[2];
			stomp = ((BitsByte)(ref bitsByte))[3];
			stomped = ((BitsByte)(ref bitsByte))[4];
			scream = ((BitsByte)(ref bitsByte))[5];
		}
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if ((CalamityGamemodeCheck.isRevengeance || CalamityGamemodeCheck.isBossrush) && ModContent.GetInstance<BossConfig>().viscount == ThoriumBossRework_selection_mode.Ragnarok)
		{
			Vector2 vector = ((Entity)npc).Center - screenPos;
			Color color = Lighting.GetColor((int)(((Entity)npc).Center.X / 16f), (int)(((Entity)npc).Center.Y / 16f));
			Vector2 vector2 = Utils.Size(npc.frame) / 2f + new Vector2(0f, 4f);
			SpriteEffects spriteEffects = (SpriteEffects)(npc.spriteDirection >= 0);
			if (openMouth)
			{
				spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_viscountglow + "1", (AssetRequestMode)1).Value, vector, (Rectangle?)npc.frame, color, npc.rotation, vector2, npc.scale, spriteEffects, 0f);
			}
			if (blood)
			{
				spriteBatch.Draw(ModContent.Request<Texture2D>(Texture_viscountglow, (AssetRequestMode)1).Value, vector, (Rectangle?)npc.frame, color, npc.rotation, vector2, npc.scale, spriteEffects, 0f);
			}
			if (stomped)
			{
				spriteBatch.Draw(ModContent.Request<Texture2D>("ThoriumMod/Textures/Sword_Indicator", (AssetRequestMode)1).Value, vector, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 90f), 1f, (SpriteEffects)0, 0f);
			}
		}
	}

	public override void FindFrame(NPC npc, int frameHeight)
	{
		if ((!CalamityGamemodeCheck.isRevengeance && !CalamityGamemodeCheck.isBossrush) || !OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
		{
			return;
		}
		if (!stomp && !stomped && !scream)
		{
			counting++;
			int num = (scream ? 4 : 0);
			if (counting > 4 + num)
			{
				counter++;
				counting = 0;
			}
			if (counter >= 9)
			{
				counter = 0;
			}
		}
		if (scream)
		{
			counting++;
			if (counting > 10 && counter <= 22)
			{
				counter++;
				counting = 0;
			}
			if (counter > 22)
			{
				counter = 0;
				scream = false;
			}
		}
		if (stomp)
		{
			counting++;
			if (counting > 4 && counter < 13)
			{
				counter++;
				counting = 0;
			}
		}
		else if (stomped)
		{
			if (counter < 17)
			{
				counting++;
				if (counting > 6)
				{
					counter++;
					counting = 0;
				}
			}
			else
			{
				counting++;
				counter = 17;
				if (counting > 60)
				{
					counter = 0;
					stomped = false;
					npc.aiStyle = -1;
					if (counting == 61)
					{
						npc.netUpdate = true;
					}
				}
			}
		}
		npc.frame.Y = counter * frameHeight;
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (stomped)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 3f;
		}
	}

	public override bool PreAI(NPC npc)
	{
		//IL_2066: Unknown result type (might be due to invalid IL or missing references)
		//IL_2071: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_41ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_247f: Unknown result type (might be due to invalid IL or missing references)
		//IL_248a: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4674: Unknown result type (might be due to invalid IL or missing references)
		//IL_467f: Unknown result type (might be due to invalid IL or missing references)
		//IL_469a: Unknown result type (might be due to invalid IL or missing references)
		//IL_46a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_46a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_277e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2788: Unknown result type (might be due to invalid IL or missing references)
		//IL_278d: Unknown result type (might be due to invalid IL or missing references)
		//IL_278f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2791: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_27f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2809: Unknown result type (might be due to invalid IL or missing references)
		//IL_280f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2834: Unknown result type (might be due to invalid IL or missing references)
		//IL_2839: Unknown result type (might be due to invalid IL or missing references)
		//IL_283b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2840: Unknown result type (might be due to invalid IL or missing references)
		//IL_284e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2858: Unknown result type (might be due to invalid IL or missing references)
		//IL_285d: Unknown result type (might be due to invalid IL or missing references)
		//IL_285f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2864: Unknown result type (might be due to invalid IL or missing references)
		//IL_286e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2873: Unknown result type (might be due to invalid IL or missing references)
		//IL_2878: Unknown result type (might be due to invalid IL or missing references)
		//IL_287d: Unknown result type (might be due to invalid IL or missing references)
		//IL_24e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_46f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_470c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09af: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_50ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_5103: Unknown result type (might be due to invalid IL or missing references)
		//IL_364c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3657: Unknown result type (might be due to invalid IL or missing references)
		//IL_3088: Unknown result type (might be due to invalid IL or missing references)
		//IL_3093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_5551: Unknown result type (might be due to invalid IL or missing references)
		//IL_555c: Unknown result type (might be due to invalid IL or missing references)
		//IL_367d: Unknown result type (might be due to invalid IL or missing references)
		//IL_368c: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_36ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_3704: Unknown result type (might be due to invalid IL or missing references)
		//IL_3713: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2708: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_26cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2584: Unknown result type (might be due to invalid IL or missing references)
		//IL_2530: Unknown result type (might be due to invalid IL or missing references)
		//IL_2532: Unknown result type (might be due to invalid IL or missing references)
		//IL_2539: Unknown result type (might be due to invalid IL or missing references)
		//IL_1760: Unknown result type (might be due to invalid IL or missing references)
		//IL_176b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ca1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4999: Unknown result type (might be due to invalid IL or missing references)
		//IL_49a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4956: Unknown result type (might be due to invalid IL or missing references)
		//IL_495c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4967: Unknown result type (might be due to invalid IL or missing references)
		//IL_47c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4761: Unknown result type (might be due to invalid IL or missing references)
		//IL_4767: Unknown result type (might be due to invalid IL or missing references)
		//IL_4772: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_290a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2662: Unknown result type (might be due to invalid IL or missing references)
		//IL_266d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1789: Unknown result type (might be due to invalid IL or missing references)
		//IL_1798: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_1810: Unknown result type (might be due to invalid IL or missing references)
		//IL_181f: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_48d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3752: Unknown result type (might be due to invalid IL or missing references)
		//IL_3784: Unknown result type (might be due to invalid IL or missing references)
		//IL_378a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3386: Unknown result type (might be due to invalid IL or missing references)
		//IL_3390: Unknown result type (might be due to invalid IL or missing references)
		//IL_3395: Unknown result type (might be due to invalid IL or missing references)
		//IL_3397: Unknown result type (might be due to invalid IL or missing references)
		//IL_3399: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_33b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_33c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_33da: Unknown result type (might be due to invalid IL or missing references)
		//IL_33dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_33f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_33fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3411: Unknown result type (might be due to invalid IL or missing references)
		//IL_3417: Unknown result type (might be due to invalid IL or missing references)
		//IL_343c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3441: Unknown result type (might be due to invalid IL or missing references)
		//IL_3443: Unknown result type (might be due to invalid IL or missing references)
		//IL_3448: Unknown result type (might be due to invalid IL or missing references)
		//IL_3456: Unknown result type (might be due to invalid IL or missing references)
		//IL_3460: Unknown result type (might be due to invalid IL or missing references)
		//IL_3465: Unknown result type (might be due to invalid IL or missing references)
		//IL_3467: Unknown result type (might be due to invalid IL or missing references)
		//IL_346c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3476: Unknown result type (might be due to invalid IL or missing references)
		//IL_347b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3480: Unknown result type (might be due to invalid IL or missing references)
		//IL_30bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_30c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5906: Unknown result type (might be due to invalid IL or missing references)
		//IL_5910: Unknown result type (might be due to invalid IL or missing references)
		//IL_5915: Unknown result type (might be due to invalid IL or missing references)
		//IL_591b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5921: Unknown result type (might be due to invalid IL or missing references)
		//IL_593d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5943: Unknown result type (might be due to invalid IL or missing references)
		//IL_5945: Unknown result type (might be due to invalid IL or missing references)
		//IL_594a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5959: Unknown result type (might be due to invalid IL or missing references)
		//IL_595e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5963: Unknown result type (might be due to invalid IL or missing references)
		//IL_5968: Unknown result type (might be due to invalid IL or missing references)
		//IL_596e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5975: Unknown result type (might be due to invalid IL or missing references)
		//IL_5982: Unknown result type (might be due to invalid IL or missing references)
		//IL_5988: Unknown result type (might be due to invalid IL or missing references)
		//IL_598a: Unknown result type (might be due to invalid IL or missing references)
		//IL_598f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5996: Unknown result type (might be due to invalid IL or missing references)
		//IL_59ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_59b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_59e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_59e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_59ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_59f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_5596: Unknown result type (might be due to invalid IL or missing references)
		//IL_55a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_34df: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_34e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_34fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3502: Unknown result type (might be due to invalid IL or missing references)
		//IL_3504: Unknown result type (might be due to invalid IL or missing references)
		//IL_3509: Unknown result type (might be due to invalid IL or missing references)
		//IL_3518: Unknown result type (might be due to invalid IL or missing references)
		//IL_351d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3522: Unknown result type (might be due to invalid IL or missing references)
		//IL_3527: Unknown result type (might be due to invalid IL or missing references)
		//IL_3529: Unknown result type (might be due to invalid IL or missing references)
		//IL_352c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3539: Unknown result type (might be due to invalid IL or missing references)
		//IL_353f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3541: Unknown result type (might be due to invalid IL or missing references)
		//IL_3546: Unknown result type (might be due to invalid IL or missing references)
		//IL_3549: Unknown result type (might be due to invalid IL or missing references)
		//IL_3560: Unknown result type (might be due to invalid IL or missing references)
		//IL_3566: Unknown result type (might be due to invalid IL or missing references)
		//IL_358b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3590: Unknown result type (might be due to invalid IL or missing references)
		//IL_3592: Unknown result type (might be due to invalid IL or missing references)
		//IL_3597: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35af: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_35cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_25bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_185a: Unknown result type (might be due to invalid IL or missing references)
		//IL_188c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1892: Unknown result type (might be due to invalid IL or missing references)
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14de: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1501: Unknown result type (might be due to invalid IL or missing references)
		//IL_150e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1514: Unknown result type (might be due to invalid IL or missing references)
		//IL_1516: Unknown result type (might be due to invalid IL or missing references)
		//IL_151b: Unknown result type (might be due to invalid IL or missing references)
		//IL_151e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1535: Unknown result type (might be due to invalid IL or missing references)
		//IL_153b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1560: Unknown result type (might be due to invalid IL or missing references)
		//IL_1565: Unknown result type (might be due to invalid IL or missing references)
		//IL_1567: Unknown result type (might be due to invalid IL or missing references)
		//IL_156c: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1584: Unknown result type (might be due to invalid IL or missing references)
		//IL_1589: Unknown result type (might be due to invalid IL or missing references)
		//IL_158b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1590: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_159f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5acc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5236: Unknown result type (might be due to invalid IL or missing references)
		//IL_5246: Unknown result type (might be due to invalid IL or missing references)
		//IL_6169: Unknown result type (might be due to invalid IL or missing references)
		//IL_6174: Unknown result type (might be due to invalid IL or missing references)
		//IL_4808: Unknown result type (might be due to invalid IL or missing references)
		//IL_480e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4819: Unknown result type (might be due to invalid IL or missing references)
		//IL_323a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3244: Unknown result type (might be due to invalid IL or missing references)
		//IL_3249: Unknown result type (might be due to invalid IL or missing references)
		//IL_324b: Unknown result type (might be due to invalid IL or missing references)
		//IL_324d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3261: Unknown result type (might be due to invalid IL or missing references)
		//IL_3267: Unknown result type (might be due to invalid IL or missing references)
		//IL_3269: Unknown result type (might be due to invalid IL or missing references)
		//IL_326e: Unknown result type (might be due to invalid IL or missing references)
		//IL_327d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3282: Unknown result type (might be due to invalid IL or missing references)
		//IL_3287: Unknown result type (might be due to invalid IL or missing references)
		//IL_328c: Unknown result type (might be due to invalid IL or missing references)
		//IL_328e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3291: Unknown result type (might be due to invalid IL or missing references)
		//IL_329e: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_32ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_32c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_32cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_32f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_32fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_330a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3314: Unknown result type (might be due to invalid IL or missing references)
		//IL_3319: Unknown result type (might be due to invalid IL or missing references)
		//IL_331b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3320: Unknown result type (might be due to invalid IL or missing references)
		//IL_332a: Unknown result type (might be due to invalid IL or missing references)
		//IL_332f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3334: Unknown result type (might be due to invalid IL or missing references)
		//IL_311c: Unknown result type (might be due to invalid IL or missing references)
		//IL_313e: Unknown result type (might be due to invalid IL or missing references)
		//IL_29ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1603: Unknown result type (might be due to invalid IL or missing references)
		//IL_1608: Unknown result type (might be due to invalid IL or missing references)
		//IL_160a: Unknown result type (might be due to invalid IL or missing references)
		//IL_160c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1620: Unknown result type (might be due to invalid IL or missing references)
		//IL_1626: Unknown result type (might be due to invalid IL or missing references)
		//IL_1628: Unknown result type (might be due to invalid IL or missing references)
		//IL_162d: Unknown result type (might be due to invalid IL or missing references)
		//IL_163c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Unknown result type (might be due to invalid IL or missing references)
		//IL_1646: Unknown result type (might be due to invalid IL or missing references)
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_164d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1650: Unknown result type (might be due to invalid IL or missing references)
		//IL_165d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1663: Unknown result type (might be due to invalid IL or missing references)
		//IL_1665: Unknown result type (might be due to invalid IL or missing references)
		//IL_166a: Unknown result type (might be due to invalid IL or missing references)
		//IL_166d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1684: Unknown result type (might be due to invalid IL or missing references)
		//IL_168a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16af: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16da: Unknown result type (might be due to invalid IL or missing references)
		//IL_16df: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_575e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5768: Unknown result type (might be due to invalid IL or missing references)
		//IL_576d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5773: Unknown result type (might be due to invalid IL or missing references)
		//IL_5779: Unknown result type (might be due to invalid IL or missing references)
		//IL_5795: Unknown result type (might be due to invalid IL or missing references)
		//IL_579b: Unknown result type (might be due to invalid IL or missing references)
		//IL_579d: Unknown result type (might be due to invalid IL or missing references)
		//IL_57a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_57b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_57b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_57bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_57c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_57cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_57da: Unknown result type (might be due to invalid IL or missing references)
		//IL_57e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_57e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_57e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_5805: Unknown result type (might be due to invalid IL or missing references)
		//IL_580b: Unknown result type (might be due to invalid IL or missing references)
		//IL_583c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5841: Unknown result type (might be due to invalid IL or missing references)
		//IL_5847: Unknown result type (might be due to invalid IL or missing references)
		//IL_584c: Unknown result type (might be due to invalid IL or missing references)
		//IL_585e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5868: Unknown result type (might be due to invalid IL or missing references)
		//IL_586d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5873: Unknown result type (might be due to invalid IL or missing references)
		//IL_5878: Unknown result type (might be due to invalid IL or missing references)
		//IL_5882: Unknown result type (might be due to invalid IL or missing references)
		//IL_5887: Unknown result type (might be due to invalid IL or missing references)
		//IL_588c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5601: Unknown result type (might be due to invalid IL or missing references)
		//IL_5627: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_2619: Unknown result type (might be due to invalid IL or missing references)
		//IL_261b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2622: Unknown result type (might be due to invalid IL or missing references)
		//IL_135e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1368: Unknown result type (might be due to invalid IL or missing references)
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_136f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1371: Unknown result type (might be due to invalid IL or missing references)
		//IL_1385: Unknown result type (might be due to invalid IL or missing references)
		//IL_138b: Unknown result type (might be due to invalid IL or missing references)
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1392: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1414: Unknown result type (might be due to invalid IL or missing references)
		//IL_1419: Unknown result type (might be due to invalid IL or missing references)
		//IL_141b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1420: Unknown result type (might be due to invalid IL or missing references)
		//IL_142e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1438: Unknown result type (might be due to invalid IL or missing references)
		//IL_143d: Unknown result type (might be due to invalid IL or missing references)
		//IL_143f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1444: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1453: Unknown result type (might be due to invalid IL or missing references)
		//IL_1458: Unknown result type (might be due to invalid IL or missing references)
		//IL_1241: Unknown result type (might be due to invalid IL or missing references)
		//IL_1262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_52dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_52e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_6185: Unknown result type (might be due to invalid IL or missing references)
		//IL_61b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_61be: Unknown result type (might be due to invalid IL or missing references)
		//IL_4886: Unknown result type (might be due to invalid IL or missing references)
		//IL_488c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4897: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_31bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3926: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_56b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee9: Expected O, but got Unknown
		//IL_3bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12df: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_534f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5358: Expected O, but got Unknown
		//IL_6228: Unknown result type (might be due to invalid IL or missing references)
		//IL_6232: Unknown result type (might be due to invalid IL or missing references)
		//IL_6237: Unknown result type (might be due to invalid IL or missing references)
		//IL_623d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6243: Unknown result type (might be due to invalid IL or missing references)
		//IL_625f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6265: Unknown result type (might be due to invalid IL or missing references)
		//IL_6267: Unknown result type (might be due to invalid IL or missing references)
		//IL_626c: Unknown result type (might be due to invalid IL or missing references)
		//IL_627b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6280: Unknown result type (might be due to invalid IL or missing references)
		//IL_6285: Unknown result type (might be due to invalid IL or missing references)
		//IL_628a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6290: Unknown result type (might be due to invalid IL or missing references)
		//IL_6297: Unknown result type (might be due to invalid IL or missing references)
		//IL_62a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_62aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_62ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_62b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_62b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_62cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_62d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_6306: Unknown result type (might be due to invalid IL or missing references)
		//IL_630b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6311: Unknown result type (might be due to invalid IL or missing references)
		//IL_6316: Unknown result type (might be due to invalid IL or missing references)
		//IL_6328: Unknown result type (might be due to invalid IL or missing references)
		//IL_6332: Unknown result type (might be due to invalid IL or missing references)
		//IL_6337: Unknown result type (might be due to invalid IL or missing references)
		//IL_633d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6342: Unknown result type (might be due to invalid IL or missing references)
		//IL_634c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6351: Unknown result type (might be due to invalid IL or missing references)
		//IL_6356: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1013: Expected O, but got Unknown
		//IL_1c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3964: Unknown result type (might be due to invalid IL or missing references)
		//IL_396e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3973: Unknown result type (might be due to invalid IL or missing references)
		//IL_3979: Unknown result type (might be due to invalid IL or missing references)
		//IL_397f: Unknown result type (might be due to invalid IL or missing references)
		//IL_399b: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_39b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_39bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_39cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_39d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_39f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a13: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a91: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_537b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fed: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_6004: Unknown result type (might be due to invalid IL or missing references)
		//IL_6011: Unknown result type (might be due to invalid IL or missing references)
		//IL_6017: Unknown result type (might be due to invalid IL or missing references)
		//IL_6019: Unknown result type (might be due to invalid IL or missing references)
		//IL_601e: Unknown result type (might be due to invalid IL or missing references)
		//IL_602a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6041: Unknown result type (might be due to invalid IL or missing references)
		//IL_6047: Unknown result type (might be due to invalid IL or missing references)
		//IL_607d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6082: Unknown result type (might be due to invalid IL or missing references)
		//IL_6088: Unknown result type (might be due to invalid IL or missing references)
		//IL_608d: Unknown result type (might be due to invalid IL or missing references)
		//IL_60a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_60ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_60b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_60b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_60be: Unknown result type (might be due to invalid IL or missing references)
		//IL_60c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_60cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_60d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_60d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1028: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_53aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_53c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_500b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5010: Unknown result type (might be due to invalid IL or missing references)
		//IL_5016: Unknown result type (might be due to invalid IL or missing references)
		//IL_501b: Unknown result type (might be due to invalid IL or missing references)
		//IL_502d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5037: Unknown result type (might be due to invalid IL or missing references)
		//IL_503c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5042: Unknown result type (might be due to invalid IL or missing references)
		//IL_5047: Unknown result type (might be due to invalid IL or missing references)
		//IL_5051: Unknown result type (might be due to invalid IL or missing references)
		//IL_5056: Unknown result type (might be due to invalid IL or missing references)
		//IL_505b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1047: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_63d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e45: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_6451: Unknown result type (might be due to invalid IL or missing references)
		//IL_647b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6481: Unknown result type (might be due to invalid IL or missing references)
		//IL_64b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_64c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e04: Unknown result type (might be due to invalid IL or missing references)
		if (!OtherModsCompat.shouldRagnarokBossAILoad(ModContent.GetInstance<BossConfig>().viscount))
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
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc, 0, 3.5f);
			}
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player = Main.player[npc.target];
			if (!((Entity)player).active || player.dead)
			{
				shift = false;
				openMouth = false;
				blood = false;
				stomp = false;
				stomped = false;
				scream = false;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI = ((Entity)npc).GetSource_FromAI((string)null);
			if (!stomp && !stomped)
			{
				npc.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X <= ((Entity)npc).Center.X);
			}
			if (!stomp && !stomped && !scream)
			{
				if (!shift)
				{
					flux += 3;
				}
				else
				{
					flux -= 3;
				}
				if (flux > 66 && !shift)
				{
					shift = true;
				}
				if (flux <= -66)
				{
					shift = false;
				}
				dodgeTimer++;
				if (dodgeTimer > 60)
				{
					dodgeTimer = 0;
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + (float)(-1 * npc.spriteDirection);
				}
				if (((Entity)player).position.Y < ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.85f : 0.07f);
				}
				if (((Entity)player).position.Y > ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.85f : 0.07f);
				}
			}
			else
			{
				dodgeTimer = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 70;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 55;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 40;
			}
			else
			{
				rage = 20;
			}
			if (npc.aiStyle != -2)
			{
				npc.ai[1] -= 1f;
			}
			if (npc.ai[0] == 0f && Main.netMode != 1)
			{
				if ((double)npc.life < (double)npc.lifeMax * 0.6)
				{
					npc.ai[1] = Main.rand.Next(4);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.75)
				{
					npc.ai[1] = Main.rand.Next(3);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.9)
				{
					npc.ai[1] = Main.rand.Next(2);
				}
				else
				{
					npc.ai[1] = 0f;
				}
				if (npc.ai[1] == 1f)
				{
					npc.ai[1] = 2f;
				}
				npc.TargetClosest(true);
				npc.netUpdate = true;
			}
			if (!stomp && !stomped && !blood && !scream)
			{
				if (npc.ai[2] == 0f)
				{
					openMouth = false;
				}
				Vector2 vector = default(Vector2);
				((Vector2)(ref vector))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 10f);
				Vector2 vector2 = ((Entity)player).DirectionFrom(vector);
				if (npc.ai[2] >= (float)(100 - rage) && !player.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (!player.dead && !Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, vector, vector2 * 18f, ModContent.ProjectileType<ViscountRipple2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -10f;
					}
					else if (!player.dead && ((Entity)player).DistanceSQ(((Entity)npc).Center) > 250000f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, vector, vector2 * 18f, ModContent.ProjectileType<ViscountRipple3>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					else
					{
						if (!player.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI, vector, vector2 * 15f, ModContent.ProjectileType<ViscountRipple>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
				}
				else if (npc.ai[2] >= 0f && !player.dead && player.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, vector, vector2 * 9f, ModContent.ProjectileType<ViscountRipple2>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
					npc.ai[2] = -20f;
				}
			}
			else
			{
				openMouth = false;
				npc.ai[2] = -60f;
			}
			if (npc.ai[1] == 0f)
			{
				if (npc.ai[0] == 60f)
				{
					float num = 40f;
					for (int i = 0; (float)i < num; i++)
					{
						Vector2 vector3 = Vector2.UnitX * 0f;
						vector3 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num)), default(Vector2)) * new Vector2(50f, 50f);
						vector3 = Utils.RotatedBy(vector3, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num3 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num3].noGravity = true;
						Main.dust[num3].position = ((Entity)npc).Center + vector3;
						Main.dust[num3].velocity = -(((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector3, Vector2.UnitY) * 3.25f);
					}
				}
				if (npc.ai[0] > 60f)
				{
					blood = true;
					if (!player.dead && npc.ai[0] == (float)(140 - rage) && Main.netMode != 1)
					{
						for (int j = 0; j < 7; j++)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -3f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player.dead && npc.ai[0] == (float)(190 - rage) && Main.netMode != 1)
					{
						for (int k = 0; k < 12; k++)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -3.5f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player.dead && npc.ai[0] >= (float)(250 - rage))
					{
						if (Main.netMode != 1)
						{
							for (int l = 0; l < 15; l++)
							{
								Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -4f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						npc.ai[0] = -180 - rage;
					}
					if (npc.ai[0] == (float)(139 - rage) || npc.ai[0] == (float)(189 - rage) || npc.ai[0] == (float)(249 - rage))
					{
						SoundEngine.PlaySound(ref SoundID.Item87, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						float num4 = 30f;
						for (int m = 0; (float)m < num4; m++)
						{
							Vector2 vector4 = Vector2.UnitX * 0f;
							vector4 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)m * ((float)Math.PI * 2f / num4)), default(Vector2)) * new Vector2(20f, 20f);
							vector4 = Utils.RotatedBy(vector4, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
							int num6 = Dust.NewDust(((Entity)npc).Center, 0, 0, 5, 0f, 0f, 100, default(Color), 1.5f);
							Main.dust[num6].noGravity = true;
							Main.dust[num6].position = ((Entity)npc).Center + vector4;
							Main.dust[num6].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector4, Vector2.UnitY) * 5f;
						}
					}
				}
				else
				{
					blood = false;
				}
			}
			else if (npc.ai[1] == 1f)
			{
				if (npc.ai[0] >= 300f && !stomp && !player.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					stomp = true;
					counter = 9;
					((Entity)npc).velocity.Y = -5f;
					npc.aiStyle = -2;
					npc.ai[0] = 301f;
					npc.netUpdate = true;
				}
				if (stomp)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.32f;
					if (((Entity)npc).velocity.Y > 19f)
					{
						((Entity)npc).velocity.Y = 19f;
					}
					bool flag = npc.ai[0] >= 390f;
					if (npc.ai[0] >= 345f && (flag || (((Entity)(object)npc).IsOnStandableGround() && ((Entity)npc).Bottom.Y > ((Entity)player).Bottom.Y - 20f)))
					{
						stomp = false;
						((Entity)npc).velocity.Y = 0f;
						counter = 14;
						if (!flag)
						{
							if (Main.netMode != 1)
							{
								float num7 = 1f;
								Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 60f, 0f, 1f, ModContent.ProjectileType<ViscountStomp>(), 30, 0f, Main.myPlayer, num7, 0f, 0f);
								for (int n = 0; n < 255; n++)
								{
									Player player2 = Main.player[n];
									AttachedEntityEntitySource_Parent attachedEntityEntitySource_Parent = new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player2, (string)null);
									if (((Entity)player2).active && !player2.dead && ((Entity)player2).DistanceSQ(((Entity)npc).Center) < 250000f)
									{
										Projectile.NewProjectile((IEntitySource)(object)attachedEntityEntitySource_Parent, ((Entity)player2).Center, new Vector2(Utils.NextFloat(Main.rand, -0.25f, 0.25f), 0f), ModContent.ProjectileType<ViscountStomp2>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
								}
							}
							stomped = true;
							npc.ai[0] = -150 - rage;
						}
						else
						{
							npc.ai[0] = 0f;
						}
					}
				}
				if (stomped)
				{
					((Entity)npc).velocity.Y = 0f;
				}
			}
			else if (npc.ai[1] == 2f)
			{
				if (npc.ai[0] >= 60f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0.1f;
				}
				if (npc.ai[0] == (float)(160 - rage))
				{
					scream = true;
					counter = 19;
					counting = 0;
				}
				if (npc.ai[0] == (float)(180 - rage))
				{
					SoundEngine.PlaySound(ref SoundID.Zombie98, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (!player.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 20f, (float)npc.spriteDirection * 0.1f, 0f, ModContent.ProjectileType<CountScream>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						for (int num8 = 0; num8 < 19; num8++)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)player).Center.X + (float)Main.rand.Next(-600, 600), ((Entity)player).Center.Y + 16f, 0f, Utils.NextFloat(Main.rand, -17f, -14f), ModContent.ProjectileType<ViscountRockSummon>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						for (int num9 = 0; num9 < 24; num9++)
						{
							Projectile.NewProjectile(source_FromAI, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), ModContent.ProjectileType<ViscountRockSummon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					float num10 = 60f;
					for (int num11 = 0; (float)num11 < num10; num11++)
					{
						Vector2 vector5 = Vector2.UnitX * 0f;
						vector5 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num11 * ((float)Math.PI * 2f / num10)), default(Vector2)) * new Vector2(30f, 30f);
						vector5 = Utils.RotatedBy(vector5, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num12 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num12].noGravity = true;
						Main.dust[num12].position = ((Entity)npc).Center + vector5;
						Main.dust[num12].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector5, Vector2.UnitY) * 4f;
					}
				}
				if (npc.ai[0] == (float)(185 - rage))
				{
					float num13 = 60f;
					for (int num14 = 0; (float)num14 < num13; num14++)
					{
						Vector2 vector6 = Vector2.UnitX * 0f;
						vector6 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num14 * ((float)Math.PI * 2f / num13)), default(Vector2)) * new Vector2(30f, 30f);
						vector6 = Utils.RotatedBy(vector6, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num15 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num15].noGravity = true;
						Main.dust[num15].position = ((Entity)npc).Center + vector6;
						Main.dust[num15].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector6, Vector2.UnitY) * 6f;
					}
				}
				if (npc.ai[0] >= (float)(190 - rage))
				{
					float num16 = 60f;
					for (int num17 = 0; (float)num17 < num16; num17++)
					{
						Vector2 vector7 = Vector2.UnitX * 0f;
						vector7 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num17 * ((float)Math.PI * 2f / num16)), default(Vector2)) * new Vector2(30f, 30f);
						vector7 = Utils.RotatedBy(vector7, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num18 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num18].noGravity = true;
						Main.dust[num18].position = ((Entity)npc).Center + vector7;
						Main.dust[num18].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector7, Vector2.UnitY) * 8f;
					}
					npc.ai[0] = -120 - rage;
				}
			}
			else if (npc.ai[1] == 3f && npc.ai[0] >= 90f)
			{
				SoundEngine.PlaySound(ref SoundID.Zombie40, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X - 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 30, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI, (int)((Entity)npc).Center.X + 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
				}
				for (int num19 = 0; num19 < 25; num19++)
				{
					int num20 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1.5f);
					Main.dust[num20].noGravity = true;
				}
				npc.ai[0] = -180 - rage;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.33)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] == 1000f || npc.ai[3] == 1050f || npc.ai[3] == 1100f || npc.ai[3] == 1125f || npc.ai[3] == 1150f || npc.ai[3] == 1175f || npc.ai[3] == 1180f || npc.ai[3] == 1185f || npc.ai[3] == 1190f || npc.ai[3] == 1195f)
				{
					for (int num21 = 0; num21 < 255; num21++)
					{
						Player player3 = Main.player[num21];
						if (((Entity)player3).active && !player3.dead && ((Entity)player3).DistanceSQ(((Entity)npc).Center) < 1562500f)
						{
							float num22 = 30f;
							for (int num23 = 0; (float)num23 < num22; num23++)
							{
								Vector2 vector8 = Vector2.UnitX * 0f;
								vector8 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num23 * ((float)Math.PI * 2f / num22)), default(Vector2)) * new Vector2(50f, 50f);
								vector8 = Utils.RotatedBy(vector8, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
								int num24 = Dust.NewDust(((Entity)player).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
								Main.dust[num24].noGravity = true;
								Main.dust[num24].position = ((Entity)player).Center + vector8;
								Main.dust[num24].velocity = -(((Entity)player).velocity * 0f + Utils.SafeNormalize(vector8, Vector2.UnitY) * 3f);
							}
						}
					}
				}
				if (npc.ai[3] > 1200f)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie100, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int num25 = 0; num25 < 25; num25++)
					{
						int num26 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 90, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1f);
						Main.dust[num26].noGravity = true;
					}
					float num27 = 65f;
					for (int num28 = 0; (float)num28 < num27; num28++)
					{
						Vector2 vector9 = Vector2.UnitX * 0f;
						vector9 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num28 * ((float)Math.PI * 2f / num27)), default(Vector2)) * new Vector2(40f, 40f);
						vector9 = Utils.RotatedBy(vector9, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num29 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
						Main.dust[num29].noGravity = true;
						Main.dust[num29].position = ((Entity)npc).Center + vector9;
						Main.dust[num29].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector9, Vector2.UnitY) * 10f;
					}
					int num30 = ModContent.BuffType<VampiresCurseBuff>();
					for (int num31 = 0; num31 < 255; num31++)
					{
						Player player4 = Main.player[num31];
						if (((Entity)player4).active && !player4.dead && ((Entity)player4).DistanceSQ(((Entity)npc).Center) < 1562500f && !player4.HasBuff(156) && !player4.HasBuff(num30))
						{
							player4.AddBuff(num30, 600, true, false);
							for (int num32 = 0; num32 < 20; num32++)
							{
								int num33 = Dust.NewDust(((Entity)player4).position, ((Entity)player4).width, ((Entity)player4).height, 5, 0f, 0f, 75, default(Color), 1.25f);
								Main.dust[num33].noGravity = true;
								Dust val = Main.dust[num33];
								val.velocity *= 0.75f;
								int num34 = Main.rand.Next(-50, 51);
								int num35 = Main.rand.Next(-50, 51);
								Dust dust = Main.dust[num33];
								dust.position.X = dust.position.X + (float)num34;
								Dust dust2 = Main.dust[num33];
								dust2.position.Y = dust2.position.Y + (float)num35;
								Main.dust[num33].velocity.X = (0f - (float)num34) * 0.065f;
								Main.dust[num33].velocity.Y = (0f - (float)num35) * 0.065f;
							}
						}
					}
					if (npc.ai[1] != 1f)
					{
						npc.ai[0] = -300f;
					}
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
			}
			return false;
		}
		if (CalamityGamemodeCheck.isDeath)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
			}
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player5 = Main.player[npc.target];
			if (!((Entity)player5).active || player5.dead)
			{
				shift = false;
				openMouth = false;
				blood = false;
				stomp = false;
				stomped = false;
				scream = false;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI2 = ((Entity)npc).GetSource_FromAI((string)null);
			if (!stomp && !stomped)
			{
				npc.spriteDirection = Utils.ToDirectionInt(((Entity)player5).Center.X <= ((Entity)npc).Center.X);
			}
			if (!stomp && !stomped && !scream)
			{
				if (!shift)
				{
					flux += 3;
				}
				else
				{
					flux -= 3;
				}
				if (flux > 66 && !shift)
				{
					shift = true;
				}
				if (flux <= -66)
				{
					shift = false;
				}
				dodgeTimer++;
				if (dodgeTimer > 60)
				{
					dodgeTimer = 0;
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + (float)(-1 * npc.spriteDirection);
				}
				if (((Entity)player5).position.Y < ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.85f : 0.07f);
				}
				if (((Entity)player5).position.Y > ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.85f : 0.07f);
				}
			}
			else
			{
				dodgeTimer = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 70;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 60;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 50;
			}
			else
			{
				rage = 30;
			}
			if (npc.aiStyle != -2)
			{
				npc.ai[1] -= 1f;
			}
			if (npc.ai[0] == 0f && Main.netMode != 1)
			{
				if ((double)npc.life < (double)npc.lifeMax * 0.6)
				{
					npc.ai[1] = Main.rand.Next(4);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.75)
				{
					npc.ai[1] = Main.rand.Next(3);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.9)
				{
					npc.ai[1] = Main.rand.Next(2);
				}
				else
				{
					npc.ai[1] = 0f;
				}
				npc.TargetClosest(true);
				npc.netUpdate = true;
			}
			if (!stomp && !stomped && !blood && !scream)
			{
				if (npc.ai[2] == 0f)
				{
					openMouth = false;
				}
				Vector2 vector10 = default(Vector2);
				((Vector2)(ref vector10))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 10f);
				Vector2 vector11 = ((Entity)player5).DirectionFrom(vector10);
				if (npc.ai[2] >= (float)(100 - rage) && !player5.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (!player5.dead && !Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player5).position, ((Entity)player5).width, ((Entity)player5).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, vector10, vector11 * 12.5f, ModContent.ProjectileType<ViscountRipple2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -10f;
					}
					else if (!player5.dead && ((Entity)player5).DistanceSQ(((Entity)npc).Center) > 250000f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, vector10, vector11 * 12.5f, ModContent.ProjectileType<ViscountRipple3>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					else
					{
						if (!player5.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI2, vector10, vector11 * 8f, ModContent.ProjectileType<ViscountRipple>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
				}
				else if (npc.ai[2] >= 0f && !player5.dead && player5.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, vector10, vector11 * 7.5f, ModContent.ProjectileType<ViscountRipple2>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
					npc.ai[2] = -20f;
				}
			}
			else
			{
				openMouth = false;
				npc.ai[2] = -60f;
			}
			if (npc.ai[1] == 0f)
			{
				if (npc.ai[0] == 60f)
				{
					float num36 = 40f;
					for (int num37 = 0; (float)num37 < num36; num37++)
					{
						Vector2 vector12 = Vector2.UnitX * 0f;
						vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num37 * ((float)Math.PI * 2f / num36)), default(Vector2)) * new Vector2(50f, 50f);
						vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num38 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num38].noGravity = true;
						Main.dust[num38].position = ((Entity)npc).Center + vector12;
						Main.dust[num38].velocity = -(((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 3.25f);
					}
				}
				if (npc.ai[0] > 60f)
				{
					blood = true;
					if (!player5.dead && npc.ai[0] == (float)(140 - rage) && Main.netMode != 1)
					{
						for (int num39 = 0; num39 < 5; num39++)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player5.dead && npc.ai[0] == (float)(190 - rage) && Main.netMode != 1)
					{
						for (int num40 = 0; num40 < 10; num40++)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3.5f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player5.dead && npc.ai[0] >= (float)(250 - rage))
					{
						if (Main.netMode != 1)
						{
							for (int num41 = 0; num41 < 15; num41++)
							{
								Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -4f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						npc.ai[0] = -180 - rage;
					}
					if (npc.ai[0] == (float)(139 - rage) || npc.ai[0] == (float)(189 - rage) || npc.ai[0] == (float)(249 - rage))
					{
						SoundEngine.PlaySound(ref SoundID.Item87, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						float num42 = 30f;
						for (int num43 = 0; (float)num43 < num42; num43++)
						{
							Vector2 vector13 = Vector2.UnitX * 0f;
							vector13 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num43 * ((float)Math.PI * 2f / num42)), default(Vector2)) * new Vector2(20f, 20f);
							vector13 = Utils.RotatedBy(vector13, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
							int num44 = Dust.NewDust(((Entity)npc).Center, 0, 0, 5, 0f, 0f, 100, default(Color), 1.5f);
							Main.dust[num44].noGravity = true;
							Main.dust[num44].position = ((Entity)npc).Center + vector13;
							Main.dust[num44].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector13, Vector2.UnitY) * 5f;
						}
					}
				}
				else
				{
					blood = false;
				}
			}
			else if (npc.ai[1] == 1f)
			{
				if (npc.ai[0] >= 300f && !stomp && !player5.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player5).position, ((Entity)player5).width, ((Entity)player5).height))
				{
					stomp = true;
					counter = 9;
					((Entity)npc).velocity.Y = -5f;
					npc.aiStyle = -2;
					npc.ai[0] = 301f;
					npc.netUpdate = true;
				}
				if (stomp)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.35f;
					if (((Entity)npc).velocity.Y > 20f)
					{
						((Entity)npc).velocity.Y = 20f;
					}
					bool flag2 = npc.ai[0] >= 390f;
					if (npc.ai[0] >= 345f && (flag2 || (((Entity)(object)npc).IsOnStandableGround() && ((Entity)npc).Bottom.Y > ((Entity)player5).Bottom.Y - 20f)))
					{
						stomp = false;
						((Entity)npc).velocity.Y = 0f;
						counter = 14;
						if (!flag2)
						{
							if (Main.netMode != 1)
							{
								float num45 = 1f;
								Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 60f, 0f, 1f, ModContent.ProjectileType<ViscountStomp>(), 30, 0f, Main.myPlayer, num45, 0f, 0f);
								for (int num46 = 0; num46 < 255; num46++)
								{
									Player player6 = Main.player[num46];
									AttachedEntityEntitySource_Parent attachedEntityEntitySource_Parent2 = new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player6, (string)null);
									if (((Entity)player6).active && !player6.dead && ((Entity)player6).DistanceSQ(((Entity)npc).Center) < 250000f)
									{
										Projectile.NewProjectile((IEntitySource)(object)attachedEntityEntitySource_Parent2, ((Entity)player6).Center, new Vector2(Utils.NextFloat(Main.rand, -0.25f, 0.25f), 0f), ModContent.ProjectileType<ViscountStomp2>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
								}
							}
							stomped = true;
							npc.ai[0] = -150 - rage;
						}
						else
						{
							npc.ai[0] = 0f;
						}
					}
				}
				if (stomped)
				{
					((Entity)npc).velocity.Y = 0f;
				}
			}
			else if (npc.ai[1] == 2f)
			{
				if (npc.ai[0] >= 60f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0.1f;
				}
				if (npc.ai[0] == (float)(160 - rage))
				{
					scream = true;
					counter = 19;
					counting = 0;
				}
				if (npc.ai[0] == (float)(180 - rage))
				{
					SoundEngine.PlaySound(ref SoundID.Zombie98, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (!player5.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 20f, (float)npc.spriteDirection * 0.1f, 0f, ModContent.ProjectileType<CountScream>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						for (int num47 = 0; num47 < 12; num47++)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)player5).Center.X + (float)Main.rand.Next(-300, 300), ((Entity)player5).Center.Y + 16f, 0f, Utils.NextFloat(Main.rand, -12f, -8f), ModContent.ProjectileType<ViscountRockSummon>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						for (int num48 = 0; num48 < 24; num48++)
						{
							Projectile.NewProjectile(source_FromAI2, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), ModContent.ProjectileType<ViscountRockSummon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					float num49 = 60f;
					for (int num50 = 0; (float)num50 < num49; num50++)
					{
						Vector2 vector14 = Vector2.UnitX * 0f;
						vector14 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num50 * ((float)Math.PI * 2f / num49)), default(Vector2)) * new Vector2(30f, 30f);
						vector14 = Utils.RotatedBy(vector14, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num51 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num51].noGravity = true;
						Main.dust[num51].position = ((Entity)npc).Center + vector14;
						Main.dust[num51].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector14, Vector2.UnitY) * 4f;
					}
				}
				if (npc.ai[0] == (float)(185 - rage))
				{
					float num52 = 60f;
					for (int num53 = 0; (float)num53 < num52; num53++)
					{
						Vector2 vector15 = Vector2.UnitX * 0f;
						vector15 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num53 * ((float)Math.PI * 2f / num52)), default(Vector2)) * new Vector2(30f, 30f);
						vector15 = Utils.RotatedBy(vector15, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num54 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num54].noGravity = true;
						Main.dust[num54].position = ((Entity)npc).Center + vector15;
						Main.dust[num54].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector15, Vector2.UnitY) * 6f;
					}
				}
				if (npc.ai[0] >= (float)(190 - rage))
				{
					float num55 = 60f;
					for (int num56 = 0; (float)num56 < num55; num56++)
					{
						Vector2 vector16 = Vector2.UnitX * 0f;
						vector16 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num56 * ((float)Math.PI * 2f / num55)), default(Vector2)) * new Vector2(30f, 30f);
						vector16 = Utils.RotatedBy(vector16, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num57 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num57].noGravity = true;
						Main.dust[num57].position = ((Entity)npc).Center + vector16;
						Main.dust[num57].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector16, Vector2.UnitY) * 8f;
					}
					npc.ai[0] = -120 - rage;
				}
			}
			else if (npc.ai[1] == 3f && npc.ai[0] >= 90f)
			{
				SoundEngine.PlaySound(ref SoundID.Zombie40, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X - 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 30, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI2, (int)((Entity)npc).Center.X + 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
				}
				for (int num58 = 0; num58 < 25; num58++)
				{
					int num59 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1.5f);
					Main.dust[num59].noGravity = true;
				}
				npc.ai[0] = -180 - rage;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.33)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] == 1000f || npc.ai[3] == 1050f || npc.ai[3] == 1100f || npc.ai[3] == 1125f || npc.ai[3] == 1150f || npc.ai[3] == 1175f || npc.ai[3] == 1180f || npc.ai[3] == 1185f || npc.ai[3] == 1190f || npc.ai[3] == 1195f)
				{
					for (int num60 = 0; num60 < 255; num60++)
					{
						Player player7 = Main.player[num60];
						if (((Entity)player7).active && !player7.dead && ((Entity)player7).DistanceSQ(((Entity)npc).Center) < 1562500f)
						{
							float num61 = 30f;
							for (int num62 = 0; (float)num62 < num61; num62++)
							{
								Vector2 vector17 = Vector2.UnitX * 0f;
								vector17 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num62 * ((float)Math.PI * 2f / num61)), default(Vector2)) * new Vector2(50f, 50f);
								vector17 = Utils.RotatedBy(vector17, (double)Utils.ToRotation(((Entity)player5).velocity), default(Vector2));
								int num63 = Dust.NewDust(((Entity)player5).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
								Main.dust[num63].noGravity = true;
								Main.dust[num63].position = ((Entity)player5).Center + vector17;
								Main.dust[num63].velocity = -(((Entity)player5).velocity * 0f + Utils.SafeNormalize(vector17, Vector2.UnitY) * 3f);
							}
						}
					}
				}
				if (npc.ai[3] > 1200f)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie100, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int num64 = 0; num64 < 25; num64++)
					{
						int num65 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 90, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1f);
						Main.dust[num65].noGravity = true;
					}
					float num66 = 65f;
					for (int num67 = 0; (float)num67 < num66; num67++)
					{
						Vector2 vector18 = Vector2.UnitX * 0f;
						vector18 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num67 * ((float)Math.PI * 2f / num66)), default(Vector2)) * new Vector2(40f, 40f);
						vector18 = Utils.RotatedBy(vector18, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num68 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
						Main.dust[num68].noGravity = true;
						Main.dust[num68].position = ((Entity)npc).Center + vector18;
						Main.dust[num68].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector18, Vector2.UnitY) * 10f;
					}
					int vampirecurse = ModContent.BuffType<VampiresCurseBuff>();
					for (int num69 = 0; num69 < 255; num69++)
					{
						Player player8 = Main.player[num69];
						if (((Entity)player8).active && !player8.dead && ((Entity)player8).DistanceSQ(((Entity)npc).Center) < 1562500f && !player8.HasBuff(156) && !player8.HasBuff(vampirecurse))
						{
							player8.AddBuff(vampirecurse, 600, true, false);
							for (int num70 = 0; num70 < 20; num70++)
							{
								int num71 = Dust.NewDust(((Entity)player8).position, ((Entity)player8).width, ((Entity)player8).height, 5, 0f, 0f, 75, default(Color), 1.25f);
								Main.dust[num71].noGravity = true;
								Dust val = Main.dust[num71];
								val.velocity *= 0.75f;
								int num72 = Main.rand.Next(-50, 51);
								int num73 = Main.rand.Next(-50, 51);
								Dust dust3 = Main.dust[num71];
								dust3.position.X = dust3.position.X + (float)num72;
								Dust dust4 = Main.dust[num71];
								dust4.position.Y = dust4.position.Y + (float)num73;
								Main.dust[num71].velocity.X = (0f - (float)num72) * 0.065f;
								Main.dust[num71].velocity.Y = (0f - (float)num73) * 0.065f;
							}
						}
					}
					if (npc.ai[1] != 1f)
					{
						npc.ai[0] = -300f;
					}
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
			}
			return false;
		}
		if (CalamityGamemodeCheck.isRevengeance)
		{
			if (npc.aiStyle != -2)
			{
				NPCHelper.BatAI(npc);
			}
			if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !((Entity)Main.player[npc.target]).active)
			{
				npc.TargetClosest(true);
			}
			Player player9 = Main.player[npc.target];
			if (!((Entity)player9).active || player9.dead)
			{
				shift = false;
				openMouth = false;
				blood = false;
				stomp = false;
				stomped = false;
				scream = false;
				((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.1f;
				if (npc.timeLeft > 20)
				{
					npc.timeLeft = 20;
				}
				return false;
			}
			IEntitySource source_FromAI3 = ((Entity)npc).GetSource_FromAI((string)null);
			if (!stomp && !stomped)
			{
				npc.spriteDirection = Utils.ToDirectionInt(((Entity)player9).Center.X <= ((Entity)npc).Center.X);
			}
			if (!stomp && !stomped && !scream)
			{
				if (!shift)
				{
					flux += 3;
				}
				else
				{
					flux -= 3;
				}
				if (flux > 66 && !shift)
				{
					shift = true;
				}
				if (flux <= -66)
				{
					shift = false;
				}
				dodgeTimer++;
				if (dodgeTimer > 60)
				{
					dodgeTimer = 0;
					((Entity)npc).velocity.X = ((Entity)npc).velocity.X + (float)(-1 * npc.spriteDirection);
				}
				if (((Entity)player9).position.Y < ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y - ((((Entity)npc).velocity.Y > 0f) ? 0.85f : 0.07f);
				}
				if (((Entity)player9).position.Y > ((Entity)npc).position.Y + 250f + (float)flux)
				{
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + ((((Entity)npc).velocity.Y < 0f) ? 0.85f : 0.07f);
				}
			}
			else
			{
				dodgeTimer = 0;
			}
			npc.ai[0] += 1f;
			npc.ai[2] += 1f;
			if ((double)npc.life < (double)npc.lifeMax * 0.25)
			{
				rage = 65;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.5)
			{
				rage = 55;
			}
			else if ((double)npc.life < (double)npc.lifeMax * 0.75)
			{
				rage = 40;
			}
			else
			{
				rage = 20;
			}
			if (npc.aiStyle != -2)
			{
				npc.ai[1] -= 1f;
			}
			if (npc.ai[0] == 0f && Main.netMode != 1)
			{
				if ((double)npc.life < (double)npc.lifeMax * 0.6)
				{
					npc.ai[1] = Main.rand.Next(4);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.75)
				{
					npc.ai[1] = Main.rand.Next(3);
				}
				else if ((double)npc.life < (double)npc.lifeMax * 0.9)
				{
					npc.ai[1] = Main.rand.Next(2);
				}
				else
				{
					npc.ai[1] = 0f;
				}
				npc.TargetClosest(true);
				npc.netUpdate = true;
			}
			if (!stomp && !stomped && !blood && !scream)
			{
				if (npc.ai[2] == 0f)
				{
					openMouth = false;
				}
				Vector2 vector19 = default(Vector2);
				((Vector2)(ref vector19))._002Ector(((Entity)npc).Center.X, ((Entity)npc).Center.Y - 10f);
				Vector2 vector20 = ((Entity)player9).DirectionFrom(vector19);
				if (npc.ai[2] >= (float)(100 - rage) && !player9.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (!player9.dead && !Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player9).position, ((Entity)player9).width, ((Entity)player9).height))
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, vector19, vector20 * 12.5f, ModContent.ProjectileType<ViscountRipple2>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -10f;
					}
					else if (!player9.dead && ((Entity)player9).DistanceSQ(((Entity)npc).Center) > 250000f)
					{
						if (Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, vector19, vector20 * 12.5f, ModContent.ProjectileType<ViscountRipple3>(), 20, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					else
					{
						if (!player9.dead && Main.netMode != 1)
						{
							Projectile.NewProjectile(source_FromAI3, vector19, vector20 * 8f, ModContent.ProjectileType<ViscountRipple>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						npc.ai[2] = -20f;
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
				}
				else if (npc.ai[2] >= 0f && !player9.dead && player9.HasBuff(ModContent.BuffType<VampiresCurseBuff>()))
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, vector19, vector20 * 7.5f, ModContent.ProjectileType<ViscountRipple2>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					SoundEngine.PlaySound(ref SoundID.Zombie71, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					openMouth = true;
					npc.ai[2] = -20f;
				}
			}
			else
			{
				openMouth = false;
				npc.ai[2] = -60f;
			}
			if (npc.ai[1] == 0f)
			{
				if (npc.ai[0] == 60f)
				{
					float num74 = 40f;
					for (int num75 = 0; (float)num75 < num74; num75++)
					{
						Vector2 vector21 = Vector2.UnitX * 0f;
						vector21 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num75 * ((float)Math.PI * 2f / num74)), default(Vector2)) * new Vector2(50f, 50f);
						vector21 = Utils.RotatedBy(vector21, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num76 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.25f);
						Main.dust[num76].noGravity = true;
						Main.dust[num76].position = ((Entity)npc).Center + vector21;
						Main.dust[num76].velocity = -(((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector21, Vector2.UnitY) * 3.25f);
					}
				}
				if (npc.ai[0] > 60f)
				{
					blood = true;
					if (!player9.dead && npc.ai[0] == (float)(140 - rage) && Main.netMode != 1)
					{
						for (int num77 = 0; num77 < 5; num77++)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player9.dead && npc.ai[0] == (float)(190 - rage) && Main.netMode != 1)
					{
						for (int num78 = 0; num78 < 10; num78++)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3.5f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					if (!player9.dead && npc.ai[0] >= (float)(250 - rage))
					{
						if (Main.netMode != 1)
						{
							for (int num79 = 0; num79 < 15; num79++)
							{
								Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -4f, -2f), ModContent.ProjectileType<ViscountBlood>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
							}
						}
						npc.ai[0] = -180 - rage;
					}
					if (npc.ai[0] == (float)(139 - rage) || npc.ai[0] == (float)(189 - rage) || npc.ai[0] == (float)(249 - rage))
					{
						SoundEngine.PlaySound(ref SoundID.Item87, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
						float num80 = 30f;
						for (int num81 = 0; (float)num81 < num80; num81++)
						{
							Vector2 vector22 = Vector2.UnitX * 0f;
							vector22 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num81 * ((float)Math.PI * 2f / num80)), default(Vector2)) * new Vector2(20f, 20f);
							vector22 = Utils.RotatedBy(vector22, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
							int num82 = Dust.NewDust(((Entity)npc).Center, 0, 0, 5, 0f, 0f, 100, default(Color), 1.5f);
							Main.dust[num82].noGravity = true;
							Main.dust[num82].position = ((Entity)npc).Center + vector22;
							Main.dust[num82].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector22, Vector2.UnitY) * 5f;
						}
					}
				}
				else
				{
					blood = false;
				}
			}
			else if (npc.ai[1] == 1f)
			{
				if (npc.ai[0] >= 300f && !stomp && !player9.dead && Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player9).position, ((Entity)player9).width, ((Entity)player9).height))
				{
					stomp = true;
					counter = 9;
					((Entity)npc).velocity.Y = -5f;
					npc.aiStyle = -2;
					npc.ai[0] = 301f;
					npc.netUpdate = true;
				}
				if (stomp)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = ((Entity)npc).velocity.Y + 0.32f;
					if (((Entity)npc).velocity.Y > 19f)
					{
						((Entity)npc).velocity.Y = 19f;
					}
					bool flag3 = npc.ai[0] >= 390f;
					if (npc.ai[0] >= 345f && (flag3 || (((Entity)(object)npc).IsOnStandableGround() && ((Entity)npc).Bottom.Y > ((Entity)player9).Bottom.Y - 20f)))
					{
						stomp = false;
						((Entity)npc).velocity.Y = 0f;
						counter = 14;
						if (!flag3)
						{
							if (Main.netMode != 1)
							{
								float num83 = 1f;
								Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y + 60f, 0f, 1f, ModContent.ProjectileType<ViscountStomp>(), 30, 0f, Main.myPlayer, num83, 0f, 0f);
								for (int num84 = 0; num84 < 255; num84++)
								{
									Player player10 = Main.player[num84];
									AttachedEntityEntitySource_Parent attachedEntityEntitySource_Parent3 = new AttachedEntityEntitySource_Parent((Entity)(object)npc, (Entity)(object)player10, (string)null);
									if (((Entity)player10).active && !player10.dead && ((Entity)player10).DistanceSQ(((Entity)npc).Center) < 250000f)
									{
										Projectile.NewProjectile((IEntitySource)(object)attachedEntityEntitySource_Parent3, ((Entity)player10).Center, new Vector2(Utils.NextFloat(Main.rand, -0.25f, 0.25f), 0f), ModContent.ProjectileType<ViscountStomp2>(), 30, 0f, Main.myPlayer, 0f, 0f, 0f);
									}
								}
							}
							stomped = true;
							npc.ai[0] = -150 - rage;
						}
						else
						{
							npc.ai[0] = 0f;
						}
					}
				}
				if (stomped)
				{
					((Entity)npc).velocity.Y = 0f;
				}
			}
			else if (npc.ai[1] == 2f)
			{
				if (npc.ai[0] >= 60f)
				{
					((Entity)npc).velocity.X = 0f;
					((Entity)npc).velocity.Y = 0.1f;
				}
				if (npc.ai[0] == (float)(160 - rage))
				{
					scream = true;
					counter = 19;
					counting = 0;
				}
				if (npc.ai[0] == (float)(180 - rage))
				{
					SoundEngine.PlaySound(ref SoundID.Zombie98, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					if (!player9.dead && Main.netMode != 1)
					{
						Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 20f, (float)npc.spriteDirection * 0.1f, 0f, ModContent.ProjectileType<CountScream>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						for (int num85 = 0; num85 < 12; num85++)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)player9).Center.X + (float)Main.rand.Next(-300, 300), ((Entity)player9).Center.Y + 16f, 0f, Utils.NextFloat(Main.rand, -12f, -8f), ModContent.ProjectileType<ViscountRockSummon>(), 25, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						for (int num86 = 0; num86 < 24; num86++)
						{
							Projectile.NewProjectile(source_FromAI3, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), ModContent.ProjectileType<ViscountRockSummon2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
					}
					float num87 = 60f;
					for (int num88 = 0; (float)num88 < num87; num88++)
					{
						Vector2 vector23 = Vector2.UnitX * 0f;
						vector23 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num88 * ((float)Math.PI * 2f / num87)), default(Vector2)) * new Vector2(30f, 30f);
						vector23 = Utils.RotatedBy(vector23, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num89 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num89].noGravity = true;
						Main.dust[num89].position = ((Entity)npc).Center + vector23;
						Main.dust[num89].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector23, Vector2.UnitY) * 4f;
					}
				}
				if (npc.ai[0] == (float)(185 - rage))
				{
					float num90 = 60f;
					for (int num91 = 0; (float)num91 < num90; num91++)
					{
						Vector2 vector24 = Vector2.UnitX * 0f;
						vector24 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num91 * ((float)Math.PI * 2f / num90)), default(Vector2)) * new Vector2(30f, 30f);
						vector24 = Utils.RotatedBy(vector24, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num92 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num92].noGravity = true;
						Main.dust[num92].position = ((Entity)npc).Center + vector24;
						Main.dust[num92].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector24, Vector2.UnitY) * 6f;
					}
				}
				if (npc.ai[0] >= (float)(190 - rage))
				{
					float num93 = 60f;
					for (int num94 = 0; (float)num94 < num93; num94++)
					{
						Vector2 vector25 = Vector2.UnitX * 0f;
						vector25 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num94 * ((float)Math.PI * 2f / num93)), default(Vector2)) * new Vector2(30f, 30f);
						vector25 = Utils.RotatedBy(vector25, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num95 = Dust.NewDust(((Entity)npc).Center, 0, 0, 110, 0f, 0f, 100, default(Color), 1.5f);
						Main.dust[num95].noGravity = true;
						Main.dust[num95].position = ((Entity)npc).Center + vector25;
						Main.dust[num95].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector25, Vector2.UnitY) * 8f;
					}
					npc.ai[0] = -120 - rage;
				}
			}
			else if (npc.ai[1] == 3f && npc.ai[0] >= 90f)
			{
				SoundEngine.PlaySound(ref SoundID.Zombie40, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X - 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X, (int)((Entity)npc).Center.Y + 30, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
					NPC.NewNPC(source_FromAI3, (int)((Entity)npc).Center.X + 40, (int)((Entity)npc).Center.Y + 10, ModContent.NPCType<BiteyBaby>(), 0, 0f, 0f, 0f, 0f, 255);
				}
				for (int num96 = 0; num96 < 25; num96++)
				{
					int num97 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 5, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1.5f);
					Main.dust[num97].noGravity = true;
				}
				npc.ai[0] = -180 - rage;
			}
			if ((double)npc.life < (double)npc.lifeMax * 0.33)
			{
				npc.ai[3] += 1f;
				if (npc.ai[3] == 1000f || npc.ai[3] == 1050f || npc.ai[3] == 1100f || npc.ai[3] == 1125f || npc.ai[3] == 1150f || npc.ai[3] == 1175f || npc.ai[3] == 1180f || npc.ai[3] == 1185f || npc.ai[3] == 1190f || npc.ai[3] == 1195f)
				{
					for (int num98 = 0; num98 < 255; num98++)
					{
						Player player11 = Main.player[num98];
						if (((Entity)player11).active && !player11.dead && ((Entity)player11).DistanceSQ(((Entity)npc).Center) < 1562500f)
						{
							float num99 = 30f;
							for (int num100 = 0; (float)num100 < num99; num100++)
							{
								Vector2 vector26 = Vector2.UnitX * 0f;
								vector26 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num100 * ((float)Math.PI * 2f / num99)), default(Vector2)) * new Vector2(50f, 50f);
								vector26 = Utils.RotatedBy(vector26, (double)Utils.ToRotation(((Entity)player9).velocity), default(Vector2));
								int num101 = Dust.NewDust(((Entity)player9).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
								Main.dust[num101].noGravity = true;
								Main.dust[num101].position = ((Entity)player9).Center + vector26;
								Main.dust[num101].velocity = -(((Entity)player9).velocity * 0f + Utils.SafeNormalize(vector26, Vector2.UnitY) * 3f);
							}
						}
					}
				}
				if (npc.ai[3] > 1200f)
				{
					SoundEngine.PlaySound(ref SoundID.Zombie100, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
					for (int num102 = 0; num102 < 25; num102++)
					{
						int num103 = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 90, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 100, default(Color), 1f);
						Main.dust[num103].noGravity = true;
					}
					float num104 = 65f;
					for (int num105 = 0; (float)num105 < num104; num105++)
					{
						Vector2 vector27 = Vector2.UnitX * 0f;
						vector27 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num105 * ((float)Math.PI * 2f / num104)), default(Vector2)) * new Vector2(40f, 40f);
						vector27 = Utils.RotatedBy(vector27, (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
						int num106 = Dust.NewDust(((Entity)npc).Center, 0, 0, 90, 0f, 0f, 100, default(Color), 1.75f);
						Main.dust[num106].noGravity = true;
						Main.dust[num106].position = ((Entity)npc).Center + vector27;
						Main.dust[num106].velocity = ((Entity)npc).velocity * 0f + Utils.SafeNormalize(vector27, Vector2.UnitY) * 10f;
					}
					int num107 = ModContent.BuffType<VampiresCurseBuff>();
					for (int num108 = 0; num108 < 255; num108++)
					{
						Player player12 = Main.player[num108];
						if (((Entity)player12).active && !player12.dead && ((Entity)player12).DistanceSQ(((Entity)npc).Center) < 1562500f && !player12.HasBuff(156) && !player12.HasBuff(num107))
						{
							player12.AddBuff(num107, 600, true, false);
							for (int num109 = 0; num109 < 20; num109++)
							{
								int num110 = Dust.NewDust(((Entity)player12).position, ((Entity)player12).width, ((Entity)player12).height, 5, 0f, 0f, 75, default(Color), 1.25f);
								Main.dust[num110].noGravity = true;
								Dust val = Main.dust[num110];
								val.velocity *= 0.75f;
								int num111 = Main.rand.Next(-50, 51);
								int num112 = Main.rand.Next(-50, 51);
								Dust dust5 = Main.dust[num110];
								dust5.position.X = dust5.position.X + (float)num111;
								Dust dust6 = Main.dust[num110];
								dust6.position.Y = dust6.position.Y + (float)num112;
								Main.dust[num110].velocity.X = (0f - (float)num111) * 0.065f;
								Main.dust[num110].velocity.Y = (0f - (float)num112) * 0.065f;
							}
						}
					}
					if (npc.ai[1] != 1f)
					{
						npc.ai[0] = -300f;
					}
					npc.ai[2] = -60f;
					npc.ai[3] = -60f;
				}
			}
			return false;
		}
		return true;
	}
}
