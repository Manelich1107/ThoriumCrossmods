using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBoreanStrider;

[AutoloadBossHead]
public class BoreanStriderPopped : BoreanStriderBase
{
	public int babySpawn;

	public override bool CrashVisuals => false;

	public override int FangTimerMax
	{
		get
		{
			int attackRage = 0;
			if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.3)
			{
				attackRage = 60;
			}
			else if ((double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.45)
			{
				attackRage = 30;
			}
			return base.FangTimerMax + attackRage;
		}
	}

	public override LocalizedText DisplayName => ((ModNPC)ModContent.GetInstance<BoreanStrider>()).DisplayName;

	public override void SetStaticDefaults()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Hide = true;
		nPCBestiaryDrawOffset[type] = value;
		SharedBossLootSystem.ByType.Remove(((ModNPC)this).NPC.type);
	}

	public override void SetDefaults()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.SetDefaults();
		((ModNPC)this).NPC.defense = 8;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit19;
		((ModNPC)this).AIType = 305;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/BossBoreanStrider/BoreanStrider_Glow3", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Lighting.GetColor((int)(((Entity)((ModNPC)this).NPC).Center.X / 16f), (int)(((Entity)((ModNPC)this).NPC).Center.Y / 16f)) * ((ModNPC)this).NPC.Opacity, ((ModNPC)this).NPC.rotation, new Vector2(57f, 54f), 1.3f, (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0), 0f);
	}

	public override void SafeAI(Player player, bool canHit)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		babySpawn++;
		base.JumpTimer += 2f;
		if (babySpawn != 150 && babySpawn < 300)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.Item20, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		int minionCount = 0;
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			if (((Entity)target).active && (target.type == ModContent.NPCType<BoreanMyte>() || target.type == ModContent.NPCType<BoreanHopper>()))
			{
				minionCount++;
			}
		}
		bool secondSpawn = babySpawn >= 300;
		if (minionCount < 8 && Main.netMode != 1)
		{
			int type = (secondSpawn ? ModContent.NPCType<BoreanMyte>() : ModContent.NPCType<BoreanHopper>());
			NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, type, 0, 0f, 0f, 0f, 0f, 255);
		}
		if (secondSpawn)
		{
			babySpawn = 0;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 35; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 111, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.8f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.5f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderGore1").Type, 1.3f);
			for (int i = 0; i < 2; i++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderGore2").Type, 1.3f);
			}
			for (int j = 0; j < 2; j++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderGore3").Type, 1.3f);
			}
			for (int l = 0; l < 4; l++)
			{
				Gore.NewGore(source, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderGore4").Type, 1.3f);
			}
		}
		else
		{
			for (int m = 0; (double)m < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; m++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)hit.HitDirection, -1f, 0, default(Color), 0.5f);
			}
		}
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 499;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		BoreanStriderBase.SetCommonLoot(npcLoot);
	}

	public override void OnKill()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedBoreanStrider)
		{
			MiscHelper.ThoriumChatMessage("SpiderWarning", new Color(55, 231, 90));
		}
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedBoreanStrider, -1);
	}
}
