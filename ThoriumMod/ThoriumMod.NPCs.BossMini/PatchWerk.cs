using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Scenes;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossMini;

[AutoloadBossHead]
public class PatchWerk : ModNPC
{
	public bool fissure;

	public bool casting;

	public int rage;

	public int counter;

	public float pulse;

	public float pulse2;

	public override void SetStaticDefaults()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.Zombies[((ModNPC)this).NPC.type] = true;
		ThoriumCacheHandler.MiniBosses.Add(((ModNPC)this).NPC.type);
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 8f);
		value.PortraitPositionYOverride = 0f;
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		EventSceneBase<MiniBossScene>.Instance.NPCs.Add(((ModNPC)this).NPC.type);
		SpiritReforgedSupport.RegisterUndeadNPC(((ModNPC)this).Type, new UndeadNPCInfo(((ModNPC)this).Type, excludeDeathAnim: false));
	}

	public override void SetDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 50;
		((ModNPC)this).NPC.damage = 30;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.rarity = 5;
		((ModNPC)this).NPC.lifeMax = 500;
		((ModNPC)this).NPC.HitSound = ThoriumSounds.PatchWerkHit;
		((ModNPC)this).NPC.DeathSound = ThoriumSounds.PatchWerkDeath;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 30, 0);
		((ModNPC)this).NPC.knockBackResist = 0.1f;
		((ModNPC)this).NPC.scale = 1.25f;
		((ModNPC)this).NPC.aiStyle = 3;
		((ModNPC)this).AIType = 3;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[((ModNPC)this).Type], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Events.BloodMoon });
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.25f;
		return null;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (casting)
		{
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.35f, ((ModNPC)this).NPC.rotation, new Vector2(33f, 34f), ((ModNPC)this).NPC.scale + pulse, (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0), 0f);
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (casting || ((ModNPC)this).NPC.IsABestiaryIconDummy)
		{
			counter = 3;
		}
		else
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 8.0)
			{
				counter++;
				if (counter >= 3)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (ThoriumWorld.downedPatchWerk || !SpawnInfoUtils.AboveSurface(spawnInfo) || spawnInfo.Sky || !Main.bloodMoon || NPC.npcsFoundForCheckActive[ModContent.NPCType<PatchWerk>()])
		{
			return 0f;
		}
		return 0.2f;
	}

	public override void AI()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		if (pulse2 == 0f)
		{
			pulse += 0.01f;
			if ((double)pulse >= 0.25)
			{
				pulse2 = 1f;
			}
		}
		else if (pulse2 == 1f)
		{
			pulse -= 0.01f;
			if (pulse <= 0f)
			{
				pulse2 = 0f;
			}
		}
		rage++;
		if (rage > 1110)
		{
			if (!fissure)
			{
				SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				if (Main.netMode != 1)
				{
					IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
					int fissureType = ModContent.ProjectileType<PatchFissure>();
					Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 12f, 3f, 0f, fissureType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source_FromAI, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y + 12f, -3f, 0f, fissureType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
				fissure = true;
			}
			for (int k = 0; k < 2; k++)
			{
				int DustID = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height + 10, 173, Utils.NextFloat(Main.rand, -2f, 2f), Utils.NextFloat(Main.rand, -5f, -2f), 0, default(Color), 1f);
				Main.dust[DustID].noGravity = true;
			}
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((ModNPC)this).NPC.aiStyle = -1;
			casting = true;
		}
		else
		{
			((ModNPC)this).NPC.aiStyle = 3;
		}
		if (rage >= 1200)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			fissure = false;
			casting = false;
			rage = 0;
		}
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 20; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 100, default(Color), 1.25f);
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore2").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore3").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore4").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore4").Type, ((ModNPC)this).NPC.scale);
			Gore.NewGore(source_Death, ((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("PatchGore5").Type, ((ModNPC)this).NPC.scale);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 100, default(Color), 1.25f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<PatchWerkRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<SuspiciousMoisturizerBottle>(), 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<GraveBuster>(), 1, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TheGoodBook>(), 1, 1, 1));
	}

	public override void OnKill()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumWorld.downedPatchWerk)
		{
			ThoriumWorld.downedPatchWerk = true;
			if (Main.netMode == 2)
			{
				NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		MiscHelper.ThoriumChatMessage("PatchWerkDefeat", new Color(175, 75, 225));
	}
}
