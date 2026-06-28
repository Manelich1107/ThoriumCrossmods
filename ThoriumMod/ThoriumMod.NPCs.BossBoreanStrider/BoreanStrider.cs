using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBoreanStrider;

[AutoloadBossHead]
public class BoreanStrider : BoreanStriderBase
{
	public bool spawnMessage;

	public int noise;

	public const float firstCrack = 0.85f;

	public const float secondCrack = 0.65f;

	public const float transformCrack = 0.5f;

	public override bool CrashVisuals => true;

	public override void SetStaticDefaults()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 12f);
		value.PortraitPositionYOverride = 12f;
		nPCBestiaryDrawOffset[type] = value;
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		string tex = "_Glow0";
		if ((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.65f)
		{
			tex = "_Glow2";
		}
		else if ((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.85f)
		{
			tex = "_Glow1";
		}
		Vector2 offSetY = ((Entity)((ModNPC)this).NPC).Center;
		float scale = 1.3f;
		if (((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			((Vector2)(ref offSetY))._002Ector(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 12f);
			scale = 1f;
		}
		spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + tex, (AssetRequestMode)2).Value, offSetY - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, drawColor * ((ModNPC)this).NPC.Opacity, ((ModNPC)this).NPC.rotation, new Vector2(57f, 54f), scale, (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0), 0f);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<BoreanStriderPopped>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[4]
		{
			(IBestiaryInfoElement)Biomes.Snow,
			(IBestiaryInfoElement)Events.Rain,
			(IBestiaryInfoElement)Events.Blizzard,
			(IBestiaryInfoElement)new SearchAliasInfoElement("bs")
		});
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.AboveSurface(spawnInfo) || !Main.raining || !SpawnInfoUtils.NormalSpawn(spawnInfo) || !Main.hardMode || !spawnInfo.Player.ZoneSnow || BoreanStriderBase.AnyStriderAlive())
		{
			return 0f;
		}
		if (ThoriumWorld.downedBoreanStrider)
		{
			return 0f;
		}
		return 0.009f;
	}

	public override void SafeAI(Player player, bool canHit)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		if (!spawnMessage)
		{
			spawnMessage = true;
			if (!ThoriumWorld.downedBoreanStrider)
			{
				MiscHelper.ThoriumChatMessage("BoreanStriderAppear", new Color(55, 231, 90));
			}
		}
		base.JumpTimer++;
		if (((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.85f && noise == 0) || ((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.65f && noise == 1))
		{
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 0, default(Color), 1.25f);
			}
			SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			noise++;
		}
		if (!((Entity)((ModNPC)this).NPC).active || !((float)((ModNPC)this).NPC.life <= (float)((ModNPC)this).NPC.lifeMax * 0.5f))
		{
			return;
		}
		if (Main.netMode != 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item48, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			SoundEngine.PlaySound(ref SoundID.Item51, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 25; i++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 176, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, default(Color), 3f);
				Main.dust[dust].noGravity = true;
			}
			for (int j = 0; j < 20; j++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-15, 15), (float)Main.rand.Next(-15, 15), 0, default(Color), 3.5f);
				Main.dust[dust2].noGravity = true;
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			for (int l = 0; l < 2; l++)
			{
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderEggGore1").Type, 1.3f);
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderEggGore2").Type, 1.3f);
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderEggGore3").Type, 1.3f);
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BoreanStriderEggGore4").Type, 1.3f);
			}
		}
		if (Main.netMode != 1)
		{
			IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
			NPC.NewNPC(source_FromAI, (int)((Entity)((ModNPC)this).NPC).Center.X - 45, (int)((Entity)((ModNPC)this).NPC).Center.Y - 8, ModContent.NPCType<BoreanHopper>(), 0, 0f, 0f, 0f, 0f, 255);
			NPC.NewNPC(source_FromAI, (int)((Entity)((ModNPC)this).NPC).Center.X - 15, (int)((Entity)((ModNPC)this).NPC).Center.Y - 18, ModContent.NPCType<BoreanHopper>(), 0, 0f, 0f, 0f, 0f, 255);
			NPC.NewNPC(source_FromAI, (int)((Entity)((ModNPC)this).NPC).Center.X + 15, (int)((Entity)((ModNPC)this).NPC).Center.Y - 18, ModContent.NPCType<BoreanHopper>(), 0, 0f, 0f, 0f, 0f, 255);
			NPC.NewNPC(source_FromAI, (int)((Entity)((ModNPC)this).NPC).Center.X + 45, (int)((Entity)((ModNPC)this).NPC).Center.Y - 8, ModContent.NPCType<BoreanHopper>(), 0, 0f, 0f, 0f, 0f, 255);
		}
		int currentLife = ((ModNPC)this).NPC.life;
		((ModNPC)this).NPC.Transform(ModContent.NPCType<BoreanStriderPopped>());
		if (Main.netMode == 2)
		{
			((ModNPC)this).NPC.life = currentLife;
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)((ModNPC)this).NPC).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool CheckDead()
	{
		((ModNPC)this).NPC.life = 1;
		return false;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		BoreanStriderBase.SetCommonLoot(npcLoot, dummy: true);
	}
}
