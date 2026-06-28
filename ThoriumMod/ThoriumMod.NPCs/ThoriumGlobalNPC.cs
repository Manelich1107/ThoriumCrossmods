using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Buffs.NPCBuff;
using ThoriumMod.Contracts;
using ThoriumMod.Dusts;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossBoreanStrider;
using ThoriumMod.Items.BossMini;
using ThoriumMod.Items.BossThePrimordials.Dream;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.RangedItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Items.TransformItems;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Items.Vanity.Contest;
using ThoriumMod.ModSupport.ModSupportModules;
using ThoriumMod.NPCs.Depths;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Projectiles.Enemy;
using ThoriumMod.Projectiles.Minions;
using ThoriumMod.Tiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class ThoriumGlobalNPC : GlobalNPC
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_DoDeathEvents _003C0_003E__NPC_DoDeathEvents;

		public static hook_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged _003C1_003E__On_NPC_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged;
	}

	public bool buffEnraged;

	public bool buffSnowSinga;

	public bool buffSeaShantySinger;

	public bool debuffMasterMarksmansScouter;

	public bool debuffTuned;

	public bool debuffSinged;

	public bool debuffGraniteSurge;

	public bool debuffLightCurse;

	public bool debuffSundered;

	public bool debuffCharmed;

	public bool debuffEnfeeble;

	public bool debuffSmitingHammer;

	public bool debuffMagickStaff;

	public bool debuffFreezing;

	public bool debuffParalyzed;

	public bool debuffLegacy;

	public bool debuffWither;

	public bool debuffPetrify;

	public bool debuffDecayingFlesh;

	public bool debuffFungalGrowth;

	public bool debuffSpored;

	public bool debuffOozed;

	public bool debuffCorrosion;

	public bool debuffBlight;

	public bool debuffNapalm;

	public bool debuffHolyGlare;

	public bool debuffStunned;

	public bool debuffGouged;

	public bool debuffTerrariumBacklash;

	public bool debuffDarkContagion;

	public bool debuffStrangeSkull;

	public bool debuffHoneyRecorder;

	public bool debuffIlluminated;

	public bool debuffDistortedTime;

	public bool debuffIncandescentSpark;

	public bool debuffMirroroftheBeholder;

	public bool debuffSlowed;

	public bool debuffCombatBanner;

	public bool debuffBountyBanner;

	public bool debuffPrecisionBanner;

	public bool debuffPowerBanner;

	public bool noMedalDrop;

	public int conductorStickBard;

	public int conductorStickAlly;

	public int conductorStickTimer;

	public const int insanityTimerMax = 20;

	public int insanityTimer;

	public int insanityBuffIndex = -1;

	public const int EnemyDigestValue = 20;

	public bool firstHitDigest;

	public int enemyDigest;

	public int holyGlareMode;

	public int swampRot;

	public int chill;

	public bool debuffSchmelze;

	public int schmelze;

	public bool debuffSpearmint;

	public int spearmint;

	public int bloodyWandStack;

	public int deathMark = -1;

	public int effectSoulstone = -1;

	public int effectSoulstoneFrame;

	public int effectSoulstoneFrameCounter;

	public int effectNecroticSkull = -1;

	public int debuffNPCMagmaLocket;

	public int debuffNPCHexingTalisman;

	public int debuffNPCNightshade;

	public int debuffNPCDarkIntent;

	private static bool mechsNotDefeatedThisTick;

	public override bool InstancePerEntity => true;

	/// <summary>
	/// For use in hooks that run during <see cref="M:Terraria.NPC.VanillaAI" /> where <see cref="P:Terraria.ModLoader.ModNPC.AIType" /> overwrites <see cref="F:Terraria.NPC.type" />
	/// </summary>
	public int OriginalType { get; private set; }

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__NPC_DoDeathEvents;
		if (obj == null)
		{
			hook_DoDeathEvents val = NPC_DoDeathEvents;
			_003C_003EO._003C0_003E__NPC_DoDeathEvents = val;
			obj = (object)val;
		}
		On_NPC.DoDeathEvents += (hook_DoDeathEvents)obj;
		object obj2 = _003C_003EO._003C1_003E__On_NPC_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged;
		if (obj2 == null)
		{
			hook_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged val2 = On_NPC_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged;
			_003C_003EO._003C1_003E__On_NPC_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged = val2;
			obj2 = (object)val2;
		}
		On_NPC.DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged += (hook_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged)obj2;
	}

	private static void NPC_DoDeathEvents(orig_DoDeathEvents orig, NPC self, Player closestPlayer)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		orig.Invoke(self, closestPlayer);
		if (!ThoriumWorld.downedAllMechs && !mechsNotDefeatedThisTick && NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
		{
			ThoriumWorld.downedAllMechs = true;
			MiscHelper.ThoriumChatMessage("LichWarning", new Color(55, 231, 90));
			if (Main.netMode == 2)
			{
				NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
			}
		}
	}

	private static bool On_NPC_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged(orig_DespawnEncouragement_AIStyle3_Fighters_NotDiscouraged orig, int npcID, Vector2 position, NPC npcInstance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bool ret = orig.Invoke(npcID, position, npcInstance);
		ThoriumGlobalNPC globalNPC = default(ThoriumGlobalNPC);
		if (npcInstance == null || !npcInstance.TryGetGlobalNPC<ThoriumGlobalNPC>(ref globalNPC) || !ThoriumCacheHandler.FighterAINPCDespawnCondition.TryGetValue(globalNPC.OriginalType, out var condition))
		{
			return ret;
		}
		return condition(npcInstance);
	}

	public override void ResetEffects(NPC npc)
	{
		buffEnraged = false;
		buffSnowSinga = false;
		buffSeaShantySinger = false;
		debuffMasterMarksmansScouter = false;
		debuffTuned = false;
		debuffSinged = false;
		debuffGraniteSurge = false;
		debuffLightCurse = false;
		debuffSundered = false;
		debuffCharmed = false;
		debuffEnfeeble = false;
		debuffSmitingHammer = false;
		debuffMagickStaff = false;
		debuffFreezing = false;
		debuffParalyzed = false;
		debuffLegacy = false;
		debuffWither = false;
		debuffPetrify = false;
		debuffDecayingFlesh = false;
		debuffFungalGrowth = false;
		debuffSpored = false;
		debuffOozed = false;
		debuffCorrosion = false;
		debuffBlight = false;
		debuffNapalm = false;
		debuffHolyGlare = false;
		debuffStunned = false;
		debuffGouged = false;
		debuffTerrariumBacklash = false;
		debuffDarkContagion = false;
		debuffStrangeSkull = false;
		debuffHoneyRecorder = false;
		debuffIlluminated = false;
		debuffDistortedTime = false;
		debuffMirroroftheBeholder = false;
		debuffSlowed = false;
		debuffCombatBanner = false;
		debuffBountyBanner = false;
		debuffPrecisionBanner = false;
		debuffPowerBanner = false;
		debuffSchmelze = false;
		debuffSpearmint = false;
		insanityBuffIndex = -1;
	}

	public override void SetDefaults(NPC npc)
	{
	}

	public override void AI(NPC npc)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (buffSeaShantySinger && npc.type >= 214 && npc.type <= 216)
		{
			npc.ai[1] -= 1f;
		}
		if (conductorStickBard > 0 && conductorStickAlly > 0 && conductorStickTimer <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item25, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
			Projectile.NewProjectile(((Entity)Main.LocalPlayer).GetSource_OnHit((Entity)(object)npc, (string)null), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<SymphonicDamage>(), (int)((float)ConductorsBaton.CombinedDamage / 100f * (float)(conductorStickAlly + conductorStickBard)), 0f, Main.myPlayer, 0f, 0f, 0f);
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDustDirect(((Entity)npc).Center, 10, 10, ModContent.DustType<HarbingerDust>(), Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1f).noGravity = true;
			}
			conductorStickBard = 0;
			conductorStickAlly = 0;
			conductorStickTimer = ConductorsBaton.CooldownSeconds * 60;
		}
		if (conductorStickTimer > 0)
		{
			conductorStickBard = 0;
			conductorStickAlly = 0;
			conductorStickTimer--;
		}
	}

	public override bool PreAI(NPC npc)
	{
		OriginalType = npc.type;
		return ((GlobalNPC)this).PreAI(npc);
	}

	public override void PostAI(NPC npc)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		HandleFirstInspirationShard();
		if (insanityBuffIndex > -1)
		{
			insanityTimer++;
			if (insanityTimer > 20)
			{
				if (Main.netMode != 1)
				{
					int insanityPro = Projectile.NewProjectile(npc.GetSource_Buff(insanityBuffIndex), ((Entity)npc).Center, Vector2.Zero, ModContent.ProjectileType<InsanityDamage>(), (int)((float)npc.damage * 0.5f), 0f, Main.myPlayer, (float)((Entity)npc).whoAmI, 0f, 0f);
					Projectile obj = Main.projectile[insanityPro];
					((Entity)obj).position = ((Entity)npc).position;
					((Entity)obj).width = ((Entity)npc).width;
					((Entity)obj).height = ((Entity)npc).height;
					obj.usesLocalNPCImmunity = true;
					obj.localNPCHitCooldown = 20;
					obj.penetrate = -1;
				}
				insanityTimer = 0;
			}
		}
		else
		{
			insanityTimer = 0;
		}
		if (deathMark > 0 && ((Entity)npc).active && npc.life > 0)
		{
			deathMark--;
		}
		if (!debuffHolyGlare)
		{
			holyGlareMode = 0;
		}
		if (!debuffSchmelze)
		{
			schmelze = 0;
		}
		if (!debuffSpearmint)
		{
			spearmint = 0;
		}
		if (debuffNPCMagmaLocket > 0)
		{
			debuffNPCMagmaLocket--;
		}
		if (debuffNPCHexingTalisman > 0)
		{
			debuffNPCHexingTalisman--;
		}
		if (debuffNPCNightshade > 0)
		{
			debuffNPCNightshade--;
		}
		if (debuffNPCDarkIntent > 0)
		{
			debuffNPCDarkIntent--;
		}
		if (firstHitDigest)
		{
			firstHitDigest = false;
		}
		if (effectSoulstone > 0 || effectNecroticSkull > 0)
		{
			effectSoulstoneFrameCounter++;
			if (effectSoulstoneFrameCounter > 4)
			{
				effectSoulstoneFrame++;
				effectSoulstoneFrameCounter = 0;
			}
			if (effectSoulstoneFrame >= 4)
			{
				effectSoulstoneFrame = 0;
			}
		}
	}

	private static void HandleFirstInspirationShard()
	{
		Player player = Main.LocalPlayer;
		if (Main.netMode == 2)
		{
			return;
		}
		NPC talkNPC = player.TalkNPC;
		if (talkNPC != null && talkNPC.type == 22 && (object)player.HeldItem.DamageType == ThoriumDamageBase<BardDamage>.Instance && player.HeldItem.damage > 0)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (!thoriumPlayer.receivedFirstInspirationShard)
			{
				IEntitySource source = ((Entity)player).GetSource_GiftOrReward((string)null);
				player.QuickSpawnItem(source, ModContent.ItemType<InspirationFragment>(), 1);
				thoriumPlayer.receivedFirstInspirationShard = true;
			}
		}
	}

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		if (deathMark > 0 && ((Entity)npc).active && npc.life > 0)
		{
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector(12f, 12f);
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/DeathMark_Indicator", (AssetRequestMode)2).Value, ((Entity)npc).Center - screenPos + new Vector2(0f, npc.gfxOffY), (Rectangle?)null, Color.White * 0.65f, 0f, drawOrigin, 1f, (SpriteEffects)0, 0f);
		}
		if (effectNecroticSkull > 0 && ((Entity)npc).active && npc.life > 0 && npc.HasOnDeathEffects())
		{
			Texture2D texture = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/NecroticSkull_Indicator", (AssetRequestMode)2).Value;
			int frame = effectSoulstoneFrame;
			int frameSize = texture.Height / 4;
			Vector2 drawOrigin2 = default(Vector2);
			((Vector2)(ref drawOrigin2))._002Ector(18f, 18f);
			spriteBatch.Draw(texture, ((Entity)npc).Center - screenPos + new Vector2(2f, npc.gfxOffY - (float)((Entity)npc).height), (Rectangle?)new Rectangle(0, frameSize * frame, texture.Width, frameSize), new Color(255, 255, 255, 150) * 0.8f, 0f, drawOrigin2, 1f, (SpriteEffects)0, 0f);
		}
		else if (effectSoulstone > 0 && ((Entity)npc).active && npc.life > 0 && npc.HasOnDeathEffects())
		{
			Texture2D texture2 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/SoulStone_Indicator", (AssetRequestMode)2).Value;
			int frame2 = effectSoulstoneFrame;
			int frameSize2 = texture2.Height / 4;
			Vector2 drawOrigin3 = default(Vector2);
			((Vector2)(ref drawOrigin3))._002Ector(18f, 18f);
			spriteBatch.Draw(texture2, ((Entity)npc).Center - screenPos + new Vector2(2f, npc.gfxOffY - (float)((Entity)npc).height), (Rectangle?)new Rectangle(0, frameSize2 * frame2, texture2.Width, frameSize2), new Color(255, 255, 255, 150) * 0.8f, 0f, drawOrigin3, 1f, (SpriteEffects)0, 0f);
		}
		if (npc.type == 22 && !npc.IsABestiaryIconDummy && !Main.LocalPlayer.GetThoriumPlayer().receivedFirstInspirationShard && (object)Main.LocalPlayer.HeldItem.DamageType == ThoriumDamageBase<BardDamage>.Instance && Main.LocalPlayer.HeldItem.damage > 0)
		{
			int xOffSet = ((npc.spriteDirection <= 0) ? (-2) : 0);
			int yOffSet = 38;
			SpriteEffects spriteEffects = (SpriteEffects)0;
			Texture2D texture3 = ((ModType)this).Mod.Assets.Request<Texture2D>("Textures/InspirationShard_Indicator", (AssetRequestMode)2).Value;
			Vector2 drawOrigin4 = default(Vector2);
			((Vector2)(ref drawOrigin4))._002Ector((float)((Entity)npc).width * 0f, (float)((Entity)npc).height * 0f);
			drawOrigin4.Y += (float)yOffSet + npc.gfxOffY;
			drawOrigin4.Y *= 1f + ThoriumPlayer.firstInspirationShardPulse;
			spriteBatch.Draw(texture3, ((Entity)npc).position - screenPos + new Vector2((float)(-4 + xOffSet), npc.gfxOffY), (Rectangle?)null, new Color(255, 255, 255, 50) * 1f, 0f, drawOrigin4, 1f, spriteEffects, 0f);
		}
		if (buffSeaShantySinger)
		{
			int xOffSet2 = 8;
			int yOffSet2 = 0;
			SpriteEffects spriteEffects2 = (SpriteEffects)0;
			Texture2D texture4 = ModContent.GetInstance<SeaShantySingerBuff>().IndicatorTexture.Value;
			Vector2 drawOrigin5 = default(Vector2);
			((Vector2)(ref drawOrigin5))._002Ector((float)((Entity)npc).width * 0f, (float)((Entity)npc).height * 0f);
			if (npc.type == 214)
			{
				yOffSet2 = 30;
			}
			if (npc.type == 215)
			{
				yOffSet2 = 32;
			}
			if (npc.type == 216)
			{
				yOffSet2 = 36;
			}
			drawOrigin5.X += xOffSet2;
			drawOrigin5.Y += (float)yOffSet2 + npc.gfxOffY;
			spriteBatch.Draw(texture4, ((Entity)npc).position - screenPos + new Vector2(0f, npc.gfxOffY), (Rectangle?)null, Color.White * 0.35f, 0f, drawOrigin5, 1f, spriteEffects2, 0f);
		}
		if (buffSnowSinga)
		{
			int xOffSet3 = 4;
			int yOffSet3 = 0;
			SpriteEffects spriteEffects3 = (SpriteEffects)0;
			Texture2D texture5 = ModContent.GetInstance<SnowSingaBuff>().IndicatorTexture.Value;
			Vector2 drawOrigin6 = default(Vector2);
			((Vector2)(ref drawOrigin6))._002Ector((float)((Entity)npc).width * 0f, (float)((Entity)npc).height * 0f);
			if (npc.type == 143)
			{
				yOffSet3 = 38;
			}
			if (npc.type == 144)
			{
				yOffSet3 = 38;
			}
			if (npc.type == 145)
			{
				yOffSet3 = 38;
			}
			drawOrigin6.X += xOffSet3;
			drawOrigin6.Y += (float)yOffSet3 + npc.gfxOffY;
			spriteBatch.Draw(texture5, ((Entity)npc).position - screenPos + new Vector2(0f, npc.gfxOffY), (Rectangle?)null, Color.White * 0.35f, 0f, drawOrigin6, 1f, spriteEffects3, 0f);
		}
		if (buffEnraged)
		{
			int xOffSet4 = 8;
			int yOffSet4 = 0;
			SpriteEffects spriteEffects4 = (SpriteEffects)0;
			Texture2D texture6 = ModContent.GetInstance<EnragedBuff>().IndicatorTexture.Value;
			Vector2 drawOrigin7 = default(Vector2);
			((Vector2)(ref drawOrigin7))._002Ector((float)((Entity)npc).width * 0f, (float)((Entity)npc).height * 0f);
			if (npc.type == 26)
			{
				yOffSet4 = 24;
			}
			if (npc.type == 27)
			{
				yOffSet4 = 30;
			}
			if (npc.type == 28)
			{
				yOffSet4 = 40;
			}
			drawOrigin7.X += xOffSet4;
			drawOrigin7.Y += yOffSet4;
			spriteBatch.Draw(texture6, ((Entity)npc).position - screenPos + new Vector2(0f, npc.gfxOffY), (Rectangle?)null, Color.White * 0.35f, 0f, drawOrigin7, 1f, spriteEffects4, 0f);
		}
	}

	public override void UpdateLifeRegen(NPC npc, ref int damage)
	{
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		if (buffSnowSinga)
		{
			npc.lifeRegen += 10;
		}
		if (swampRot > 0)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 20 * swampRot;
			if (damage < 10)
			{
				damage = 10;
			}
		}
		if (schmelze > 0)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 40 * schmelze;
			if (damage < 20 * schmelze)
			{
				damage = 20 * schmelze;
			}
		}
		if (spearmint > 0)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 50 * spearmint;
			if (damage < 25 * spearmint)
			{
				damage = 25 * spearmint;
			}
		}
		if (debuffWither)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 80;
			damage = 10;
		}
		if (debuffMagickStaff)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 24;
			damage = 6;
		}
		if (debuffTerrariumBacklash)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 100;
			damage = 10;
		}
		if (debuffBlight)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 100;
			damage = 10;
		}
		if (debuffGouged)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 40;
			damage = 10;
		}
		if (debuffSpored || debuffLegacy)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 60;
			damage = 10;
		}
		if (debuffNapalm)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 150;
			damage = 10;
		}
		if (debuffHolyGlare)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			if (holyGlareMode == 0)
			{
				npc.lifeRegen -= 20;
				damage = 4;
			}
			else
			{
				npc.lifeRegen -= 25;
				damage = 5;
			}
		}
		if (debuffSmitingHammer)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 25;
			damage = 5;
		}
		if (debuffStrangeSkull)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 20;
			damage = 5;
		}
		if (debuffDarkContagion)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 60;
			damage = 10;
		}
		if (debuffSinged)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 6;
			damage = 1;
		}
		if (debuffCorrosion)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 10;
			damage = 1;
		}
		if (debuffLightCurse)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 16;
			damage = 4;
		}
		if (debuffGraniteSurge)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 4;
			damage = 1;
		}
		if (debuffDecayingFlesh)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 25;
			damage = 5;
			((Entity)npc).velocity.X *= 0.75f;
		}
		if (debuffFungalGrowth)
		{
			if (npc.lifeRegen > 0)
			{
				npc.lifeRegen = 0;
			}
			npc.lifeRegen -= 16;
			damage = 4;
			((Entity)npc).velocity.X *= 0.75f;
		}
		if (debuffCharmed || insanityBuffIndex > -1)
		{
			((Entity)npc).velocity.X *= 0.9f;
		}
		if (debuffOozed || debuffFreezing || debuffDistortedTime || debuffSlowed)
		{
			((Entity)npc).velocity.X *= 0.75f;
			((Entity)npc).velocity.Y += ((!npc.noTileCollide) ? 0.1f : 0.01f);
		}
		if (debuffParalyzed || debuffPetrify || debuffStunned)
		{
			((Entity)npc).position = ((Entity)npc).oldPosition;
			npc.netOffset *= 0f;
			npc.frameCounter = 0.0;
		}
		if (debuffNPCDarkIntent > 0)
		{
			if (npc.shadowFlame)
			{
				npc.lifeRegen -= 30;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (debuffLightCurse)
			{
				npc.lifeRegen -= 16;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
		}
		if (debuffNPCHexingTalisman > 0)
		{
			if (npc.lifeRegen < 0)
			{
				_ = HexingTalisman.DotDamage;
				npc.lifeRegen = (int)((float)npc.lifeRegen * 3f);
				damage = Math.Abs(npc.lifeRegen / 6);
				if (damage > 100)
				{
					damage = 100;
				}
			}
			return;
		}
		if (debuffNPCNightshade > 0)
		{
			_ = NightShadeFlower.DotDamage;
			if (npc.poisoned)
			{
				npc.lifeRegen -= 24;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.venom)
			{
				npc.lifeRegen -= 120;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
		}
		if (debuffNPCMagmaLocket > 0)
		{
			_ = MagmaLocket.DotDamage;
			if (npc.onFire)
			{
				npc.lifeRegen -= 16;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.onFire2)
			{
				npc.lifeRegen -= 96;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.onFire3)
			{
				npc.lifeRegen -= 60;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.onFrostBurn)
			{
				npc.lifeRegen -= 32;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.onFrostBurn2)
			{
				npc.lifeRegen -= 100;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (npc.shadowFlame)
			{
				npc.lifeRegen -= 60;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (debuffSinged)
			{
				npc.lifeRegen -= 12;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
			if (debuffNapalm)
			{
				npc.lifeRegen -= 300;
				damage = Math.Abs(npc.lifeRegen / 6);
			}
		}
	}

	public override bool PreKill(NPC npc)
	{
		mechsNotDefeatedThisTick = NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
		return ((GlobalNPC)this).PreKill(npc);
	}

	public override bool SpecialOnKill(NPC npc)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 2)
		{
			byte lastHitter = (byte)((npc.lastInteraction != 255) ? npc.lastInteraction : Player.FindClosest(((Entity)npc).Center, ((Entity)npc).width, ((Entity)npc).height));
			if (lastHitter == Main.myPlayer && npc.HasOnDeathEffects())
			{
				IEntitySource source = ((Entity)npc).GetSource_Death((string)null);
				bool flagSpored = debuffSpored;
				bool flagLegacy = debuffLegacy;
				bool flagSoulStone = effectSoulstone > 0;
				bool flagNecroticSkull = effectNecroticSkull > 0;
				if (!flagSpored || !flagLegacy || !flagSoulStone || !flagNecroticSkull)
				{
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (((Entity)other).active && other.realLife == ((Entity)npc).whoAmI)
						{
							ThoriumGlobalNPC globalNPC = other.GetThoriumGlobalNPC();
							if (!flagSpored && globalNPC.debuffSpored)
							{
								flagSpored = true;
							}
							if (!flagLegacy && globalNPC.debuffLegacy)
							{
								flagLegacy = true;
							}
							if (!flagSoulStone && globalNPC.effectSoulstone > 0)
							{
								flagSoulStone = true;
							}
							if (!flagNecroticSkull && globalNPC.effectNecroticSkull > 0)
							{
								flagNecroticSkull = true;
							}
						}
						if (flagSpored && flagLegacy && flagSoulStone && flagNecroticSkull)
						{
							break;
						}
					}
				}
				StatModifier totalDamage;
				if (flagSpored)
				{
					int type = ModContent.ProjectileType<SporeBomb>();
					totalDamage = Main.LocalPlayer.GetTotalDamage(DamageClass.Magic);
					int damage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)Spores.BaseDamage);
					Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 3f, 0f, type, damage, 0f, (int)lastHitter, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -3f, 0f, type, damage, 0f, (int)lastHitter, 0f, 0f, 0f);
				}
				if (flagLegacy)
				{
					int type2 = ModContent.ProjectileType<LegacyPro>();
					totalDamage = Main.LocalPlayer.GetTotalDamage(DamageClass.Magic);
					int damage2 = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)Legacy.BaseDamage);
					Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, 4f, 0f, type2, damage2, 0f, (int)lastHitter, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y, -4f, 0f, type2, damage2, 0f, (int)lastHitter, 0f, 0f, 0f);
				}
				if (flagNecroticSkull)
				{
					WhipTip.SpawnNecroticSkullProjectile(source, Main.LocalPlayer, ((Entity)npc).Center, Vector2.UnitY * -2f);
				}
				else if (flagSoulStone)
				{
					WhipTip.SpawnSoulStoneProjectile(source, Main.LocalPlayer, ((Entity)npc).Center, Vector2.UnitY * -2f);
				}
			}
		}
		return false;
	}

	public override void OnKill(NPC npc)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)npc).GetSource_Death((string)null);
		bool syncWorld = false;
		if (!noMedalDrop && !npc.SpawnedFromStatue)
		{
			foreach (MonsterContract contract in ContractVault.GetContracts())
			{
				if (contract.IsCompleted && contract.CheckCompletion(npc))
				{
					Item.NewItem(source, ((Entity)npc).Hitbox, ModContent.ItemType<VanquisherMedal>(), 1, false, 0, false, false);
				}
				else if (contract.IsAvailable() && contract.CheckCompletion(npc))
				{
					contract.IsCompleted = true;
					Item.NewItem(source, ((Entity)npc).Hitbox, ModContent.ItemType<VanquisherMedal>(), 1, false, 0, false, false);
					syncWorld = true;
				}
			}
		}
		if (npc.type == ModContent.NPCType<GoblinDrummer>() || npc.type == ModContent.NPCType<GoblinTrapper>() || npc.type == 26 || npc.type == 27 || npc.type == 28 || npc.type == 29 || npc.type == 111)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC necro = Main.npc[i];
				if (((Entity)necro).active && necro.type == ModContent.NPCType<GoblinSpiritGuide>() && ((Entity)necro).DistanceSQ(((Entity)npc).Center) < 250000f && Utils.NextBool(Main.rand))
				{
					Projectile.NewProjectile(source, ((Entity)npc).Center.X, ((Entity)npc).Center.Y - 6f, 0f, 0f, ModContent.ProjectileType<GoblinSpirit>(), 0, 0f, Main.myPlayer, (float)npc.spriteDirection, 0f, 0f);
				}
			}
		}
		if (WorldGen.noTileActions || WorldGen.gen)
		{
			return;
		}
		if (npc.type == 576 || npc.type == 577)
		{
			ThoriumWorld.downedOgre = true;
			syncWorld = true;
		}
		if (npc.type == 35 && !ThoriumWorld.downedSkelly)
		{
			ThoriumWorld.downedSkelly = true;
			MiscHelper.ThoriumChatMessage("GraniteMarbleWarning", new Color(55, 231, 90));
		}
		if (npc.type == 113 && !ThoriumWorld.downedFlesh)
		{
			ThoriumWorld.downedFlesh = true;
			MiscHelper.ThoriumChatMessage("HMDepthsWarning", new Color(55, 231, 90));
		}
		if (npc.type == 262 && ThoriumWorld.illumiteSpawns < 2)
		{
			if (ThoriumWorld.illumiteSpawns < 1)
			{
				MiscHelper.ThoriumChatMessage("ForgottenOneWarning", new Color(55, 231, 90));
			}
			MiscHelper.ThoriumChatMessage("IllumiteWarning", new Color(55, 231, 90));
			ThoriumWorld.illumiteSpawns++;
			ThreadPool.QueueUserWorkItem(delegate
			{
				GenerateIllumiteChunks();
			});
		}
		if (Main.netMode == 2 && syncWorld)
		{
			NetMessage.SendData(7, -1, -1, (NetworkText)null, 0, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	private static void GenerateIllumiteChunks()
	{
		if (Main.netMode != 1)
		{
			ushort type = (ushort)ModContent.TileType<IllumiteChunk>();
			double chunks = (double)((Main.maxTilesX - 200) * (Main.maxTilesY - 150 - (int)Main.rockLayer)) / 8000.0;
			for (double k = 0.0; k < chunks; k += 1.0)
			{
				WorldGen.OreRunner(WorldGen.genRand.Next(100, Main.maxTilesX - 100), WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 150), (double)WorldGen.genRand.Next(5, 8), WorldGen.genRand.Next(5, 8), type);
			}
		}
	}

	public override void HitEffect(NPC npc, HitInfo hit)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (debuffSpored && npc.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				int dust = Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 41, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 125, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
		}
		if (npc.life > 0)
		{
			return;
		}
		foreach (MonsterContract contract in ContractVault.GetContracts())
		{
			if (!contract.IsCompleted && contract.IsAvailable() && contract.CheckCompletion(npc))
			{
				for (int i = 0; i < 10; i++)
				{
					Dust.NewDust(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, 90, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 2f);
				}
			}
		}
	}

	public override void SetupTravelShop(int[] shop, ref int nextSlot)
	{
		if (Utils.NextBool(Main.rand, 8))
		{
			shop[nextSlot++] = ModContent.ItemType<NoteHairpin>();
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			shop[nextSlot++] = ModContent.ItemType<HeartRateMonitor>();
		}
		if (ThoriumConfigServer.Instance.donatorOther.toggleMoleCrate && Utils.NextBool(Main.rand, 5))
		{
			shop[nextSlot++] = ModContent.ItemType<MoleCrate>();
		}
		if (Utils.NextBool(Main.rand, 4))
		{
			shop[nextSlot++] = ModContent.ItemType<global::ThoriumMod.Items.Placeable.TerrariaEntertainmentSystem>();
		}
		if (NPC.downedBoss2)
		{
			if (ThoriumConfigServer.Instance.donatorOther.toggleChiLantern && Utils.NextBool(Main.rand, 10))
			{
				shop[nextSlot++] = ModContent.ItemType<ChiLantern>();
			}
			if (Utils.NextBool(Main.rand, 10))
			{
				shop[nextSlot++] = ModContent.ItemType<DivineLotus>();
			}
			if (Utils.NextBool(Main.rand, 10))
			{
				shop[nextSlot++] = ModContent.ItemType<SamsaraLotus>();
			}
			if (Utils.NextBool(Main.rand, 10))
			{
				shop[nextSlot++] = ModContent.ItemType<TechniqueSmokeBomb>();
			}
		}
		if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3 && ThoriumConfigServer.Instance.donatorOther.toggleRocketCart && Utils.NextBool(Main.rand, 10))
		{
			shop[nextSlot++] = ModContent.ItemType<RocketCart>();
		}
		if (NPC.downedSlimeKing && ThoriumConfigServer.Instance.donatorVanities.toggleRogueRoninClothes && Utils.NextBool(Main.rand, 3))
		{
			shop[nextSlot++] = ModContent.ItemType<RogueRoninHeadband>();
			shop[nextSlot++] = ModContent.ItemType<RogueRoninJumpsuit>();
			shop[nextSlot++] = ModContent.ItemType<RogueRoninLeggings>();
		}
	}

	public override void ModifyShop(NPCShop shop)
	{
		switch (((AbstractNPCShop)shop).NpcType)
		{
		case 17:
			shop.Add(ModContent.ItemType<BaseballBat>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<Baseball>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<YarnBall>(), (Condition[])(object)new Condition[2]
			{
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleYarnBall),
				Condition.DownedSkeletron
			});
			shop.Add(ModContent.ItemType<global::ThoriumMod.Items.BardItems.ConductorsStand>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			shop.Add(ModContent.ItemType<ConductorsBaton>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			shop.Add(ModContent.ItemType<MusiciansHandbook>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			break;
		case 38:
			shop.Add(ModContent.ItemType<BombSquadHelm>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseNew });
			shop.Add(ModContent.ItemType<BombSquadSuit>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseNew });
			shop.Add(ModContent.ItemType<BombSquadGreaves>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseNew });
			shop.Add(ModContent.ItemType<SpaceDwarfHeadset>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedBoreanStrider });
			shop.Add(ModContent.ItemType<SpaceDwarfSuit>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedBoreanStrider });
			shop.Add(ModContent.ItemType<SpaceDwarfBoots>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedBoreanStrider });
			shop.Add(ModContent.ItemType<SpaceDwarfBeard>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedBoreanStrider });
			break;
		case 20:
			shop.Add(ModContent.ItemType<global::ThoriumMod.Items.Placeable.MarineKelpPlanterBox>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<AmphibianEgg>(), Array.Empty<Condition>());
			break;
		case 207:
			shop.Add(ModContent.ItemType<RippleDye>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedQueenJellyfish });
			break;
		case 19:
		{
			Condition conditionStealthClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleStealthClothes);
			shop.Add(ModContent.ItemType<StealthBandanna>(), (Condition[])(object)new Condition[2]
			{
				conditionStealthClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<StealthShirt>(), (Condition[])(object)new Condition[2]
			{
				conditionStealthClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<StealthPants>(), (Condition[])(object)new Condition[2]
			{
				conditionStealthClothes,
				Condition.BirthdayParty
			});
			break;
		}
		case 353:
			shop.Add(ModContent.ItemType<InspirationHairDye>(), (Condition[])(object)new Condition[1] { ThoriumConditions.HasInspiration(20) });
			shop.Add(ModContent.ItemType<DaawnsWig>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleDaawnsWig) });
			break;
		case 107:
			shop.Add(ModContent.ItemType<CorkGrease>(), Array.Empty<Condition>());
			break;
		case 633:
			shop.Add(ModContent.ItemType<SnarkyGun>(), (Condition[])(object)new Condition[3]
			{
				Condition.Hardmode,
				ThoriumConditions.BestiaryFilledPercent(40),
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSnarkyGun)
			});
			break;
		case 228:
		{
			shop.Add(ModContent.ItemType<MantisCane>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleMantisCane) });
			shop.Add(ModContent.ItemType<DartPouch>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<LihzahrdTail>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleLihzahrdTail) });
			Condition conditionSweetClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleSweetClothes);
			shop.Add(ModContent.ItemType<SweetWig>(), (Condition[])(object)new Condition[2]
			{
				conditionSweetClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<SweetTunic>(), (Condition[])(object)new Condition[2]
			{
				conditionSweetClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<SweetBoots>(), (Condition[])(object)new Condition[2]
			{
				conditionSweetClothes,
				Condition.BirthdayParty
			});
			break;
		}
		case 54:
		{
			Condition conditionUselessClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleUselessClothes);
			shop.Add(ModContent.ItemType<UselessWig>(), (Condition[])(object)new Condition[2]
			{
				conditionUselessClothes,
				Condition.MoonPhasesQuarter0
			});
			shop.Add(ModContent.ItemType<UselessVest>(), (Condition[])(object)new Condition[2]
			{
				conditionUselessClothes,
				Condition.MoonPhasesQuarter0
			});
			shop.Add(ModContent.ItemType<UselessBoots>(), (Condition[])(object)new Condition[2]
			{
				conditionUselessClothes,
				Condition.MoonPhasesQuarter0
			});
			Condition conditionExplosiveClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleExplosiveClothes);
			shop.Add(ModContent.ItemType<ExplosiveHat>(), (Condition[])(object)new Condition[2]
			{
				conditionExplosiveClothes,
				Condition.MoonPhasesQuarter1
			});
			shop.Add(ModContent.ItemType<ExplosiveCloak>(), (Condition[])(object)new Condition[2]
			{
				conditionExplosiveClothes,
				Condition.MoonPhasesQuarter1
			});
			shop.Add(ModContent.ItemType<ExplosiveBooties>(), (Condition[])(object)new Condition[2]
			{
				conditionExplosiveClothes,
				Condition.MoonPhasesQuarter1
			});
			Condition conditionMeatShieldClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleMeatShieldClothes);
			shop.Add(ModContent.ItemType<MeatShieldsWig>(), (Condition[])(object)new Condition[2]
			{
				conditionMeatShieldClothes,
				Condition.MoonPhasesQuarter2
			});
			shop.Add(ModContent.ItemType<MeatShieldsVest>(), (Condition[])(object)new Condition[2]
			{
				conditionMeatShieldClothes,
				Condition.MoonPhasesQuarter2
			});
			shop.Add(ModContent.ItemType<MeatShieldsBoots>(), (Condition[])(object)new Condition[2]
			{
				conditionMeatShieldClothes,
				Condition.MoonPhasesQuarter2
			});
			Condition conditionTrashClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleTrashClothes);
			shop.Add(ModContent.ItemType<TrashWig>(), (Condition[])(object)new Condition[2]
			{
				conditionTrashClothes,
				Condition.MoonPhasesQuarter3
			});
			shop.Add(ModContent.ItemType<TrashTracksuit>(), (Condition[])(object)new Condition[2]
			{
				conditionTrashClothes,
				Condition.MoonPhasesQuarter3
			});
			shop.Add(ModContent.ItemType<TrashBoots>(), (Condition[])(object)new Condition[2]
			{
				conditionTrashClothes,
				Condition.MoonPhasesQuarter3
			});
			Condition conditionFeralFurClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleFeralFurClothes);
			shop.Add(ModContent.ItemType<FeralFurHead>(), (Condition[])(object)new Condition[2]
			{
				conditionFeralFurClothes,
				Condition.MoonPhaseFull
			});
			shop.Add(ModContent.ItemType<FeralFurChest>(), (Condition[])(object)new Condition[2]
			{
				conditionFeralFurClothes,
				Condition.MoonPhaseFull
			});
			shop.Add(ModContent.ItemType<FeralFurLegs>(), (Condition[])(object)new Condition[2]
			{
				conditionFeralFurClothes,
				Condition.MoonPhaseFull
			});
			Condition conditionDarkNexusClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleDarkNexusClothes);
			shop.Add(ModContent.ItemType<DarkNexusMask>(), (Condition[])(object)new Condition[2]
			{
				conditionDarkNexusClothes,
				Condition.BloodMoon
			});
			shop.Add(ModContent.ItemType<DarkNexusRobe>(), (Condition[])(object)new Condition[2]
			{
				conditionDarkNexusClothes,
				Condition.BloodMoon
			});
			shop.Add(ModContent.ItemType<DarkNexusLeggings>(), (Condition[])(object)new Condition[2]
			{
				conditionDarkNexusClothes,
				Condition.BloodMoon
			});
			Condition conditionPhantomFaceClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.togglePhantomFaceClothes);
			shop.Add(ModContent.ItemType<PhantomFaceMask>(), (Condition[])(object)new Condition[2]
			{
				conditionPhantomFaceClothes,
				Condition.Eclipse
			});
			shop.Add(ModContent.ItemType<PhantomFaceRobe>(), (Condition[])(object)new Condition[2]
			{
				conditionPhantomFaceClothes,
				Condition.Eclipse
			});
			shop.Add(ModContent.ItemType<PhantomFacePants>(), (Condition[])(object)new Condition[2]
			{
				conditionPhantomFaceClothes,
				Condition.Eclipse
			});
			Condition conditionHokeClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleHokeClothes);
			shop.Add(ModContent.ItemType<HokeMask>(), (Condition[])(object)new Condition[2]
			{
				conditionHokeClothes,
				Condition.InJungle
			});
			shop.Add(ModContent.ItemType<HokeGarb>(), (Condition[])(object)new Condition[2]
			{
				conditionHokeClothes,
				Condition.InJungle
			});
			break;
		}
		case 124:
			shop.Add(ModContent.ItemType<WackWrench>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<Subwoofer>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<MusicPlayerNotActivated>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedStarScouter });
			shop.Add(ModContent.ItemType<Microphone>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<Headset>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			break;
		case 208:
			shop.Add(ModContent.ItemType<ConcertTickets>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<Kazoo>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
			shop.Add(ModContent.ItemType<MagicCard>(), (Condition[])(object)new Condition[1] { Condition.DownedMechBossAll });
			shop.Add(ModContent.ItemType<BenignBalloon>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			break;
		case 108:
			shop.Add(ModContent.ItemType<GemBottle>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<DecorativePotion>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<StrangeDecorativePotion>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<ScholarsHarp>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<ManaInjectionKit>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleManaInjectionKit) });
			shop.Add(ModContent.ItemType<FragmentedRune>(), (Condition[])(object)new Condition[2]
			{
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleFragmentedRune),
				ThoriumConditions.DownedFallenBeholder
			});
			shop.Add(ModContent.ItemType<EmptyWormholePotion>(), (Condition[])(object)new Condition[2]
			{
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleEmptyWormholePotion),
				ThoriumConditions.DownedFallenBeholder
			});
			shop.Add(ModContent.ItemType<MaroonMageHat>(), (Condition[])(object)new Condition[1] { Condition.DownedPlantera });
			shop.Add(ModContent.ItemType<MaroonMageRobe>(), (Condition[])(object)new Condition[1] { Condition.DownedPlantera });
			break;
		case 229:
		{
			shop.Add(ModContent.ItemType<SeethingCharge>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<CaptainsPoniard>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<MidasGavel>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleMidasGavel) });
			Condition conditionMyrmidonClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleMyrmidonClothes);
			shop.Add(ModContent.ItemType<MyrmidonCap>(), (Condition[])(object)new Condition[2]
			{
				conditionMyrmidonClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<MyrmidonTunic>(), (Condition[])(object)new Condition[2]
			{
				conditionMyrmidonClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<MyrmidonBoots>(), (Condition[])(object)new Condition[2]
			{
				conditionMyrmidonClothes,
				Condition.BirthdayParty
			});
			break;
		}
		case 178:
			shop.Add(ModContent.ItemType<SteamFlail>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			shop.Add(ModContent.ItemType<Teslanator>(), (Condition[])(object)new Condition[2]
			{
				Condition.Hardmode,
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTeslanator)
			});
			shop.Add(ModContent.ItemType<SteamgunnerController>(), (Condition[])(object)new Condition[2]
			{
				Condition.Hardmode,
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSteamgunnerController)
			});
			shop.Add(ModContent.ItemType<BaritoneSaxophone>(), (Condition[])(object)new Condition[2]
			{
				Condition.Hardmode,
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleBaritoneSaxophone)
			});
			shop.Add(ModContent.ItemType<OnemanQuartet>(), (Condition[])(object)new Condition[3]
			{
				Condition.Hardmode,
				Condition.DownedPlantera,
				ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleOnemanQuartet)
			});
			shop.Add(ModContent.ItemType<SteamBattery>(), (Condition[])(object)new Condition[2]
			{
				Condition.Hardmode,
				ThoriumConditions.DonatorItemToggledSteamBattery
			});
			shop.Add(ModContent.ItemType<AutoTuner>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
			break;
		case 209:
		{
			shop.Add(ModContent.ItemType<MicroLauncher>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<SupersonicBomber>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleSupersonicBomber) });
			shop.Add(ModContent.ItemType<PLG>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.togglePLG8999) });
			shop.Add(ModContent.ItemType<LethalInjection>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<DreamMegaphone>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleDreamMegaphone) });
			shop.Add(ModContent.ItemType<TheBopper>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleTheBopper) });
			shop.Add(ModContent.ItemType<TheNuclearOption>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleTheNuclearOption) });
			shop.Add(ModContent.ItemType<ConcussiveWarhead>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleConcussiveWarhead) });
			shop.Add(ModContent.ItemType<CyberneticSphere>(), Array.Empty<Condition>());
			Condition conditionProtogenClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleProtogenClothes);
			shop.Add(ModContent.ItemType<ProtogenMask>(), (Condition[])(object)new Condition[2]
			{
				conditionProtogenClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<ProtogenSuit>(), (Condition[])(object)new Condition[2]
			{
				conditionProtogenClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<ProtogenLeggings>(), (Condition[])(object)new Condition[2]
			{
				conditionProtogenClothes,
				Condition.BirthdayParty
			});
			Condition conditionCephalopodClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleCephalopodClothes);
			shop.Add(ModContent.ItemType<CephalopodHelmet>(), (Condition[])(object)new Condition[2]
			{
				conditionCephalopodClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<CephalopodSuit>(), (Condition[])(object)new Condition[2]
			{
				conditionProtogenClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<CephalopodLeggings>(), (Condition[])(object)new Condition[2]
			{
				conditionCephalopodClothes,
				Condition.BirthdayParty
			});
			Condition conditionGlitchyClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleGlitchyClothes);
			shop.Add(ModContent.ItemType<GlitchyMask>(), (Condition[])(object)new Condition[2]
			{
				conditionGlitchyClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<GlitchyShirt>(), (Condition[])(object)new Condition[2]
			{
				conditionGlitchyClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<GlitchyPants>(), (Condition[])(object)new Condition[2]
			{
				conditionGlitchyClothes,
				Condition.BirthdayParty
			});
			shop.Add(ModContent.ItemType<GlitchDye>(), (Condition[])(object)new Condition[1] { Condition.BirthdayParty });
			break;
		}
		case 663:
			shop.Add(ModContent.ItemType<ChromaticFury>(), (Condition[])(object)new Condition[1] { Condition.DownedEmpressOfLight });
			break;
		case 453:
			shop.Add(ModContent.ItemType<Trapper>(), Array.Empty<Condition>());
			shop.Add(ModContent.ItemType<CrawdadClaw>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CrawdadCannotSpawn });
			shop.Add(ModContent.ItemType<SalamanderEye>(), (Condition[])(object)new Condition[1] { ThoriumConditions.SalamanderCannotSpawn });
			shop.Add(ModContent.ItemType<GiantShellSpine>(), (Condition[])(object)new Condition[1] { ThoriumConditions.GiantShellyCannotSpawn });
			break;
		}
	}

	public override void GetChat(NPC npc, ref string chat)
	{
		if (npc.type == 17 && Main.LocalPlayer.GetThoriumPlayer().bardResourceMax >= 20 && Utils.NextFloat(Main.rand) <= 0.2f)
		{
			switch (Main.rand.Next(3))
			{
			case 0:
				chat = "Ah, a " + (Main.LocalPlayer.Male ? "man of music!" : "woman of music!") + " How well can you carry a tune?";
				break;
			case 1:
				chat = "You know, people would pay good money for quality music like yours. Care to hear my business proposition...?";
				break;
			default:
				chat = "In my younger years I was quite the experienced bard too! I've since left that behind me, though.";
				break;
			}
		}
		if (npc.type == 18 && Main.LocalPlayer.GetThoriumPlayer().healBonus >= 3 && Utils.NextFloat(Main.rand) <= 0.25f)
		{
			if (Main.rand.Next(2) == 0)
			{
				chat = "Are you sure you really need my help healing you and your allies? You seem to have it under control...";
			}
			else
			{
				chat = "Another healer in town? Ugh, this will be bad for business...";
			}
		}
		if (npc.type == 124 && !ThoriumWorld.downedIllusionist && Utils.NextFloat(Main.rand) <= 0.33f)
		{
			if (Main.rand.Next(2) == 0)
			{
				chat = "Say, if you're going to explore the dungeon, keep an eye out for this bizarre mirror. I only caught a glance at it while tied up, but it gave me serious heebie-jeebies...";
			}
			else
			{
				chat = "How I got kidnapped in the first place? One of their guys had crazy illusion magic, had me convinced I was being brought in to help install some new lighting!";
			}
		}
		if (npc.type == 229 && NPC.downedPlantBoss && Utils.NextFloat(Main.rand) <= 0.25f)
		{
			if (Main.rand.Next(2) == 0)
			{
				chat = "Aye, so the legends be true... A great and terrible beast lurks beneath the depths, matey. Best if you go and handle it, eh?";
			}
			else
			{
				chat = "Aye, I once saw a sea demon risin' from those depths. Somethin' dark, somethin' ancient, somethin'... uhh... You gonna buy somethin'?!";
			}
		}
		if (npc.type == 453 && !ThoriumWorld.downedViscount && Utils.NextFloat(Main.rand) <= 0.33f)
		{
			if (Main.rand.Next(2) == 0)
			{
				chat = "Got a special deal for ya, straight from this poor lot who wandered into that old Bat's lair unprepared.";
			}
			else
			{
				chat = "You see lots when you wander these caverns, y'know? Other day I stumbled upon this chamber absolutely drenched in blood! Sight shook me to my bones, I'll tell you what!";
			}
		}
		if (npc.type == 369)
		{
			int Cook = NPC.FindFirstNPC(ModContent.NPCType<Cook>());
			string vanillaCookText = Language.GetTextValueWith("AnglerChatter.Chatter_4", (object)new
			{
				WorldName = Main.worldName
			}).Trim();
			if (Cook >= 0 && chat.Trim().Equals(vanillaCookText))
			{
				chat = "I couldn't believe my eyes when I saw " + Main.npc[Cook].GivenName + " walk into town! Now I can lounge back and let HIM do all the cooking!";
			}
		}
		if (Main.LocalPlayer.GetThoriumPlayer().realityBearer)
		{
			if (npc.type == 369)
			{
				if (Main.LocalPlayer.anglerQuestsFinished < 200)
				{
					chat = "Yeah, yeah, everyone's going crazy over your 'saving the world' thing. But have you saved the 200 fancy fish I've asked for? If not then it's back to work, minion!";
				}
				else
				{
					chat = "'Ocean Essences', huh? Do you think if I have enough, I'll become the Supreme God-Emperor of all Fishkind?! I've got a new quest for you, Supreme Helper Minion! Get for me 100 MILLION of those Ocean thingies, pronto!";
				}
			}
			else if (npc.type == 19)
			{
				chat = "Peace is all fine and dandy, but what am I supposed to use as target practice now?!";
			}
			else if (npc.type == ModContent.NPCType<Blacksmith>())
			{
				chat = "Heh, I told you from day one, brat: I came here to watch the fireworks, and you sure delivered.";
			}
			else if (npc.type == 54)
			{
				chat = "Ever since you freed me from my curse, I figured you were tailor-made for this whole hero business.";
			}
			else if (npc.type == ModContent.NPCType<Cobbler>())
			{
				chat = "I can't believe it, never in a million years... But look at you, standing so triumphantly! Ha ha hah! Congratulations, but more importantly: thank you, from the bottom of my heart, hero. Thanks to your incredible bravery, an old friend of mine can rest easy now...";
			}
			else if (npc.type == ModContent.NPCType<ConfusedZombie>())
			{
				chat = "I barely remember anything from before I died, but that doesn't mean I can't make new memories. I'll be sure to remember your victory for as long as this body can move!";
			}
			else if (npc.type == ModContent.NPCType<Cook>())
			{
				chat = "I could see the battle from here. To think you would risk your life to save us from something as overwhelming as... that. Take a seat kid, I'll cook your favorite meal - it's on me.";
			}
			else if (npc.type == 209)
			{
				chat = "Simply incredible. I had calculated your odds of survival at less than 0.001% against those creatures and yet here you stand. Truly the will of man is a thing of wonder.";
			}
			else if (npc.type == 38)
			{
				chat = "What a series of fireworks that purple guy let out! Can't help but take it as a challenge; one pyrotechnics show that'll blow your socks off, comin' right up!";
			}
			else if (npc.type == ModContent.NPCType<DesertAcolyte>())
			{
				chat = "It seems I was right to place my trust in you, my friend. You've protected us from every threat that arose, and for that, I'm truly grateful. Maybe now I can finally relax a little.";
			}
			else if (npc.type == ModContent.NPCType<Diverman>())
			{
				chat = "Not bad, kid... Not bad at all. Hopefully you've had fun during all of your adventures out there. I guess you could say I've always been keeping an eye on you.";
			}
			else if (npc.type == ModContent.NPCType<Druid>())
			{
				chat = "Normally I'd say something like, 'nature finds a way', but I'm not even sure if Mother Nature could survive if you failed to stop those spirits' carnage... Please take these lilies, in gratitude for your courage!";
			}
			else if (npc.type == 20)
			{
				chat = "To think a threat even more dangerous than the Moon Lord existed out there... It makes me wonder what else lies beyond what we see. Let's not worry about that for now though, " + Main.LocalPlayer.name + ", we should celebrate your victory!";
			}
			else if (npc.type == 207)
			{
				chat = "Ah... must you keep that crown above your head, darling? The colors are rich, but its aesthetic is... garish.";
			}
			else if (npc.type == 107)
			{
				chat = "I thought for sure we were all doomed when those creatures emerged so I jumped the gun on a confession of mine. It ended up working out though, so maybe I'm glad we almost all died!";
			}
			else if (npc.type == 588)
			{
				chat = "I'd say that battle looked like a hole in one to me, " + Main.LocalPlayer.name + ". Maybe you can finally relax after all that ceaseless fighting and play some golf with me; What do you say?";
			}
			else if (npc.type == 22)
			{
				chat = "Congratulations on your victory! I'm sure you've already noticed, but each of the primordial spirits left behind part of their essence over the domain they control after you defeated them. They're as powerful as they sound, and you can make some extremely potent gear with them. As always, I can help you see what you can craft with them!";
			}
			else if (npc.type == 124)
			{
				chat = "It seems like things are gonna be a lot more peaceful from here on out. Maybe now I can finally focus on my machines... and maybe someone special to me.";
			}
			else if (npc.type == 17)
			{
				chat = "Amazing work, friend! I sold off all my 'end of the world' merchandise, and now thanks to you, I can actually live long enough to kick back and enjoy the benefits!";
			}
			else if (npc.type == 18)
			{
				chat = "I assume that you won't be having too many injuries from here on out? Shame, there goes my greatest money maker.";
			}
			else if (npc.type == 37)
			{
				chat = "I see you're quite the curious person... Thought I might say something interesting, hm? Well savor your victory for now. Our true master will return one day, and when he does, this world will know death once more.";
			}
			else if (npc.type == 227)
			{
				chat = "Not another word, " + Main.LocalPlayer.name + "! I'm already starting my newest masterpiece: a capturing of your stupendous battle!";
			}
			else if (npc.type == 208)
			{
				chat = "That crown! Does that mean you're now the " + (Main.LocalPlayer.Male ? "KING" : "QUEEN") + " OF THE UNIVERSE?! Do you know what this calls for?! The greatest coronation party EVER!!";
			}
			else if (npc.type == 229)
			{
				chat = "Best be reckonin' that travelin' the seven seas will be smoother sailin' than a newborn's behind now that the Lady High Tide has been quell'd... And prob'ly high time for this ol' swashbuckler to set voyage for a new adventure!";
			}
			else if (npc.type == 663)
			{
				chat = "Thank you, " + Main.LocalPlayer.name + ", from the bottom of my heart. It's thanks to you that my subjects and I can enjoy peace and prosperity once more. You're my knight in shining armor!";
			}
			else if (npc.type == 142)
			{
				chat = "If saving the world doesn't make you a good " + (Main.LocalPlayer.Male ? "boy" : "girl") + ", then I don't know what does. No coal for you this year!";
			}
			else if (npc.type == 453)
			{
				chat = "Take a gander at that crown above your head! Just which poor sap did you nab that from?";
			}
			else if (npc.type == ModContent.NPCType<Spiritualist>())
			{
				chat = "From the moment we first spoke I sensed something special within you. Your spirit exudes an incredible energy, one that I'm honored to have witnessed. Stay golden my friend.";
			}
			else if (npc.type == 178)
			{
				chat = "An endless source of fire and water fell from those creatures you say? Oy, that sounds like a great way to generate some steam!";
			}
			else if (npc.type == 353)
			{
				chat = "Wasn't aware the primordial forces of Terraria had a sense of humor. 'I saved the world and all I got was this gaudy crown' and all that, right hun?";
			}
			else if (npc.type == 550)
			{
				chat = "Well now. Even back in Etheria I haven't seen a hero defend their home with such bravery and tenacity before. Maybe you do measure up after all.";
			}
			else if (npc.type == 441)
			{
				chat = "I see that fancy crown above your head, alright. Bah! You already acted like a despot, now you have the looks to back it up. Just separate me from my lovely gold and leave!";
			}
			else if (npc.type == ModContent.NPCType<Tracker>())
			{
				chat = "A reality-ending nightmare entity, kid? You certainly don't cut corners, there's no way I can top that!";
			}
			else if (npc.type == 368)
			{
				chat = "Hey, I'm back in town! Did I miss anything exciting...?";
			}
			else if (npc.type == 160)
			{
				chat = "I would have never seen the things I've seen recently if I had stayed underground, so thank you for that wonderful - and totally not at all terrifying - show!";
			}
			else if (npc.type == ModContent.NPCType<WeaponMaster>())
			{
				chat = "I was exiled from my people when I chose to side with your kind. They thought me foolish, placing faith in those that dwelled above. I'm sure they're feeling rather foolish themselves after what you've just accomplished. Well done, " + Main.LocalPlayer.name + ".";
			}
			else if (npc.type == 228)
			{
				chat = "Heroism inspires legends, legends inspire heroism.";
			}
			else if (npc.type == 108)
			{
				chat = "Everyone is quite lively right now! I'm so glad all of you remembered that today was my birthday!";
			}
			else if (npc.type == 633)
			{
				chat = "Okay, like, wait. One more time. You say there were three of them? Okay yeah, and what did they look like exactly? Like, for real? This bestiary entry is gonna really test my drawing skills, huh?";
			}
		}
		if (npc.type == 22 && !Main.LocalPlayer.GetThoriumPlayer().receivedFirstInspirationShard && (object)Main.LocalPlayer.HeldItem.DamageType == ThoriumDamageBase<BardDamage>.Instance && Main.LocalPlayer.HeldItem.damage > 0)
		{
			chat = "I see you've got yourself an instrument. Instruments use ‘inspiration’ to provide helpful buffs to you and your team, as well as damage enemies. You’ll need Inspiration Fragments to increase your maximum inspiration, which can be crafted from fallen stars and a strange ore underground! Who knows, maybe later on you can increase it even more with other unique materials...";
		}
	}

	public override void BuffTownNPC(ref float damageMult, ref int defense)
	{
		if (ThoriumWorld.downedTheGrandThunderBird)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedQueenJellyfish)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedViscount)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedGraniteEnergyStorm)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedBuriedChampion)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedStarScouter)
		{
			damageMult += 0.05f;
			defense += 3;
		}
		if (ThoriumWorld.downedBoreanStrider)
		{
			damageMult += 0.1f;
			defense += 6;
		}
		if (ThoriumWorld.downedFallenBeholder)
		{
			damageMult += 0.1f;
			defense += 6;
		}
		if (ThoriumWorld.downedLich)
		{
			damageMult += 0.1f;
			defense += 6;
		}
		if (ThoriumWorld.downedForgottenOne)
		{
			damageMult += 0.1f;
			defense += 8;
		}
		if (ThoriumWorld.downedThePrimordials)
		{
			damageMult += 0.1f;
			defense += 8;
		}
	}

	public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref HitModifiers modifiers)
	{
		ModifyHit(npc, projectile, Main.player[projectile.owner], ref modifiers);
	}

	public override void ModifyHitByItem(NPC npc, Player player, Item item, ref HitModifiers modifiers)
	{
		ModifyHit(npc, item, player, ref modifiers);
	}

	public void ModifyHit(NPC npc, object hitObject, Player player, ref HitModifiers modifiers)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (debuffFreezing)
		{
			ref StatModifier knockback = ref modifiers.Knockback;
			knockback *= 1.75f;
			if (thoriumPlayer.frostBonusDamage)
			{
				ref StatModifier sourceDamage = ref modifiers.SourceDamage;
				sourceDamage += (float)IceBoundStriderHide.EnemyDamageTakenIncrease / 100f;
				if (player.statLife < player.statLifeMax2 && Utils.NextBool(Main.rand, 5))
				{
					int heal = Main.rand.Next(1, 3);
					player.HealLife(heal);
					for (int i = 0; i < 12; i++)
					{
						Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 176, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 2f).noGravity = true;
					}
				}
			}
		}
		if (debuffGraniteSurge)
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 += 0.05f;
		}
		if (debuffCorrosion)
		{
			ref StatModifier sourceDamage3 = ref modifiers.SourceDamage;
			sourceDamage3 += 0.05f;
		}
		if (debuffTuned)
		{
			ref StatModifier sourceDamage4 = ref modifiers.SourceDamage;
			sourceDamage4 += (float)Tuned.EnemyDamageTakenIncrease / 100f;
		}
		if (debuffMasterMarksmansScouter)
		{
			ref StatModifier sourceDamage5 = ref modifiers.SourceDamage;
			sourceDamage5 += (float)MasterMarksmansScouter.ScoutedDamage / 100f;
		}
		if (debuffSundered)
		{
			ref StatModifier sourceDamage6 = ref modifiers.SourceDamage;
			sourceDamage6 += 0.1f;
		}
		if (debuffIlluminated)
		{
			ref StatModifier sourceDamage7 = ref modifiers.SourceDamage;
			sourceDamage7 += 0.1f;
		}
		if (debuffTerrariumBacklash)
		{
			ref StatModifier sourceDamage8 = ref modifiers.SourceDamage;
			sourceDamage8 += 0.1f;
		}
		if (debuffMirroroftheBeholder)
		{
			ref StatModifier sourceDamage9 = ref modifiers.SourceDamage;
			sourceDamage9 += (float)MirroroftheBeholderDebuff.EnemyDamageTakenIncrease / 100f;
		}
		if (debuffHolyGlare)
		{
			ref StatModifier sourceDamage10 = ref modifiers.SourceDamage;
			sourceDamage10 += (float)HolyGlare.EnemyDamageTakenIncrease / 100f;
		}
		if (debuffDistortedTime)
		{
			ref StatModifier sourceDamage11 = ref modifiers.SourceDamage;
			sourceDamage11 += (float)DreamWeaversHelmet.SetEnemyDamageTakenIncrease / 100f;
		}
		if (debuffFungalGrowth)
		{
			ref StatModifier knockback2 = ref modifiers.Knockback;
			knockback2 *= 1.5f;
			if (thoriumPlayer.setFungus)
			{
				ref StatModifier sourceDamage12 = ref modifiers.SourceDamage;
				sourceDamage12 += 0.1f;
				player.AddBuff(ModContent.BuffType<MyceliumVeins>(), 120, true, false);
			}
		}
		((HitModifiers)(ref modifiers)).ModifyHitInfo += (HitInfoModifier)delegate(ref HitInfo info)
		{
			ModifyAbyssalShellHit(ref info, npc, player, hitObject);
		};
		((HitModifiers)(ref modifiers)).ModifyHitInfo += (HitInfoModifier)delegate(ref HitInfo info)
		{
			ModifyRoninNonSteathStrikeHit(ref info, npc, player, hitObject);
		};
	}

	private void ModifyRoninNonSteathStrikeHit(ref HitInfo info, NPC npc, Player player, object hitObject)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		bool hasRoninOrigin = NewBeginningsSupportHelper.PlayerHasOrigin(player, "Ronin");
		if (!hasRoninOrigin)
		{
			return;
		}
		if (hitObject is Projectile)
		{
			bool isSheathProj = ThoriumCacheHandler.ProjSheathStrike.Contains(((Projectile)((hitObject is Projectile) ? hitObject : null)).type);
			if (hasRoninOrigin && isSheathProj)
			{
				return;
			}
		}
		else
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (hasRoninOrigin && thoriumPlayer.sheathTracker.IsSheathStrike(npc))
			{
				return;
			}
		}
		info.HideCombatText = true;
		((HitInfo)(ref info)).Damage = 0;
		if (npc.type != 488)
		{
			npc.life++;
		}
		CombatText.NewText(npc.getRect(), Colors.RarityPurple, "0", false, false);
	}

	private void ModifyAbyssalShellHit(ref HitInfo info, NPC npc, Player player, object hitObject)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().accAbyssalShellActive)
		{
			info.HideCombatText = true;
			((HitInfo)(ref info)).Damage = 0;
			if (npc.type != 488)
			{
				npc.life++;
			}
			CombatText.NewText(npc.getRect(), Colors.RarityPurple, "0", false, false);
		}
	}

	public override void OnHitByProjectile(NPC npc, Projectile projectile, HitInfo hit, int damageDone)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		OnHitBy(npc, projectile, Main.player[projectile.owner], hit, damageDone);
	}

	public override void OnHitByItem(NPC npc, Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		OnHitBy(npc, item, player, hit, damageDone);
	}

	private void OnHitBy(NPC npc, object hitObject, Player player, HitInfo hit, int damageDone)
	{
		HandleDigesterConsume(npc, player, damageDone);
	}

	public override void OnHitPlayer(NPC npc, Player target, HurtInfo hurtInfo)
	{
		if (npc.type == 472 && Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(153, 300, true, false);
		}
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref HurtModifiers modifiers)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (debuffCharmed)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 0.75f;
		}
		if (buffEnraged)
		{
			ref StatModifier sourceDamage2 = ref modifiers.SourceDamage;
			sourceDamage2 += 0.15f;
		}
	}

	public override void DrawEffects(NPC npc, ref Color drawColor)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_073a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10db: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1109: Unknown result type (might be due to invalid IL or missing references)
		//IL_1122: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Unknown result type (might be due to invalid IL or missing references)
		//IL_1056: Unknown result type (might be due to invalid IL or missing references)
		//IL_1071: Unknown result type (might be due to invalid IL or missing references)
		//IL_108a: Unknown result type (might be due to invalid IL or missing references)
		//IL_108f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1016: Unknown result type (might be due to invalid IL or missing references)
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1204: Unknown result type (might be due to invalid IL or missing references)
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1238: Unknown result type (might be due to invalid IL or missing references)
		//IL_123d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1148: Unknown result type (might be due to invalid IL or missing references)
		//IL_1157: Unknown result type (might be due to invalid IL or missing references)
		//IL_115c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1194: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1300: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Unknown result type (might be due to invalid IL or missing references)
		//IL_125e: Unknown result type (might be due to invalid IL or missing references)
		//IL_126d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1272: Unknown result type (might be due to invalid IL or missing references)
		//IL_1296: Unknown result type (might be due to invalid IL or missing references)
		//IL_129c: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1326: Unknown result type (might be due to invalid IL or missing references)
		//IL_1335: Unknown result type (might be due to invalid IL or missing references)
		//IL_133a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1373: Unknown result type (might be due to invalid IL or missing references)
		//IL_1379: Unknown result type (might be due to invalid IL or missing references)
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1397: Unknown result type (might be due to invalid IL or missing references)
		//IL_139c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1404: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_1442: Unknown result type (might be due to invalid IL or missing references)
		//IL_1448: Unknown result type (might be due to invalid IL or missing references)
		//IL_1460: Unknown result type (might be due to invalid IL or missing references)
		//IL_146a: Unknown result type (might be due to invalid IL or missing references)
		//IL_146f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1534: Unknown result type (might be due to invalid IL or missing references)
		//IL_153a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1552: Unknown result type (might be due to invalid IL or missing references)
		//IL_155c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1561: Unknown result type (might be due to invalid IL or missing references)
		//IL_16be: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_160d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_164e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_166c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1676: Unknown result type (might be due to invalid IL or missing references)
		//IL_167b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1790: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1715: Unknown result type (might be due to invalid IL or missing references)
		//IL_1724: Unknown result type (might be due to invalid IL or missing references)
		//IL_1729: Unknown result type (might be due to invalid IL or missing references)
		//IL_1762: Unknown result type (might be due to invalid IL or missing references)
		//IL_1768: Unknown result type (might be due to invalid IL or missing references)
		//IL_177b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1785: Unknown result type (might be due to invalid IL or missing references)
		//IL_178a: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_183e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1844: Unknown result type (might be due to invalid IL or missing references)
		//IL_185c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1866: Unknown result type (might be due to invalid IL or missing references)
		//IL_186b: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_197d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1998: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1905: Unknown result type (might be due to invalid IL or missing references)
		//IL_1914: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Unknown result type (might be due to invalid IL or missing references)
		//IL_1939: Unknown result type (might be due to invalid IL or missing references)
		//IL_193f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2058: Unknown result type (might be due to invalid IL or missing references)
		//IL_2071: Unknown result type (might be due to invalid IL or missing references)
		//IL_2076: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2004: Unknown result type (might be due to invalid IL or missing references)
		//IL_2321: Unknown result type (might be due to invalid IL or missing references)
		//IL_233c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2355: Unknown result type (might be due to invalid IL or missing references)
		//IL_235a: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2203: Unknown result type (might be due to invalid IL or missing references)
		//IL_221b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2225: Unknown result type (might be due to invalid IL or missing references)
		//IL_222a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2245: Unknown result type (might be due to invalid IL or missing references)
		//IL_2254: Unknown result type (might be due to invalid IL or missing references)
		//IL_2259: Unknown result type (might be due to invalid IL or missing references)
		//IL_2296: Unknown result type (might be due to invalid IL or missing references)
		//IL_229c: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22be: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2122: Unknown result type (might be due to invalid IL or missing references)
		//IL_2131: Unknown result type (might be due to invalid IL or missing references)
		//IL_2136: Unknown result type (might be due to invalid IL or missing references)
		//IL_2159: Unknown result type (might be due to invalid IL or missing references)
		//IL_215f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2173: Unknown result type (might be due to invalid IL or missing references)
		//IL_217d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2182: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20da: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2103: Unknown result type (might be due to invalid IL or missing references)
		//IL_244f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2462: Unknown result type (might be due to invalid IL or missing references)
		//IL_2467: Unknown result type (might be due to invalid IL or missing references)
		//IL_237c: Unknown result type (might be due to invalid IL or missing references)
		//IL_238b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2390: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2489: Unknown result type (might be due to invalid IL or missing references)
		//IL_2498: Unknown result type (might be due to invalid IL or missing references)
		//IL_249d: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_24fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2501: Unknown result type (might be due to invalid IL or missing references)
		//IL_2536: Unknown result type (might be due to invalid IL or missing references)
		//IL_253c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2552: Unknown result type (might be due to invalid IL or missing references)
		//IL_2561: Unknown result type (might be due to invalid IL or missing references)
		//IL_2566: Unknown result type (might be due to invalid IL or missing references)
		//IL_259b: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2862: Unknown result type (might be due to invalid IL or missing references)
		//IL_2875: Unknown result type (might be due to invalid IL or missing references)
		//IL_287a: Unknown result type (might be due to invalid IL or missing references)
		//IL_281f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2838: Unknown result type (might be due to invalid IL or missing references)
		//IL_283d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2661: Unknown result type (might be due to invalid IL or missing references)
		//IL_2670: Unknown result type (might be due to invalid IL or missing references)
		//IL_2675: Unknown result type (might be due to invalid IL or missing references)
		//IL_26aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_26da: Unknown result type (might be due to invalid IL or missing references)
		//IL_270f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2715: Unknown result type (might be due to invalid IL or missing references)
		//IL_272b: Unknown result type (might be due to invalid IL or missing references)
		//IL_273a: Unknown result type (might be due to invalid IL or missing references)
		//IL_273f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2774: Unknown result type (might be due to invalid IL or missing references)
		//IL_277a: Unknown result type (might be due to invalid IL or missing references)
		if (!npc.canDisplayBuffs)
		{
			return;
		}
		if (enemyDigest > 0)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust obj = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width - 4, ((Entity)npc).height - 4, 157, 0f, 0f, 125, default(Color), 2f);
				obj.fadeIn = 1f + Utils.NextFloat(Main.rand) * 0.5f;
				obj.noGravity = true;
			}
			drawColor = NPC.buffColor(drawColor, 0.75f, 1f, 0.75f, 1f);
		}
		if (debuffGraniteSurge)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 59, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 2.1f);
				dust.noGravity = true;
				dust.velocity *= 1.8f;
				dust.velocity.Y -= 0.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust.noGravity = false;
					dust.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.1f, 0.8f);
			drawColor = NPC.buffColor(drawColor, 0.75f, 0.75f, 1f, 1f);
		}
		if (debuffHoneyRecorder && !Utils.NextBool(Main.rand, 4))
		{
			Dust dust2 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 153, 0f, 0f, 100, default(Color), 1.25f);
			dust2.noGravity = true;
			if (Utils.NextBool(Main.rand, 4))
			{
				dust2.noGravity = false;
				dust2.scale *= 0.8f;
			}
		}
		if (debuffSmitingHammer)
		{
			Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 174, 0f, -0.5f, 125, default(Color), 1f).noGravity = true;
			Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 87, 0f, -1f, 150, default(Color), 1.5f).noGravity = true;
			Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 6, 0f, -0.75f, 75, default(Color), 1.35f).noGravity = true;
			Lighting.AddLight(((Entity)npc).Center, 0.8f, 0.45f, 0.15f);
		}
		if (debuffSinged)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust3 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 55, ((Entity)npc).velocity.X * 0.1f, -0.25f, 125, default(Color), 1.25f);
				dust3.noGravity = true;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust3.noGravity = false;
					dust3.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.7f, 0.5f, 0.1f);
		}
		if (buffSeaShantySinger)
		{
			drawColor = Color.Yellow;
		}
		if (buffSnowSinga)
		{
			drawColor = Color.Pink;
		}
		if (buffEnraged)
		{
			drawColor = Color.Orange;
		}
		if (debuffCharmed)
		{
			drawColor = NPC.buffColor(drawColor, 1f, 0.4f, 0.8f, 1f);
		}
		if (debuffGouged)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust4 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 5, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 2.2f);
				Dust dust5 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 54, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1.6f);
				dust4.noGravity = true;
				dust4.velocity *= 1.2f;
				dust4.velocity.Y -= 0.7f;
				dust5.noGravity = true;
				dust5.velocity *= 1.2f;
				dust5.velocity.Y -= 0.7f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust4.noGravity = false;
					dust4.scale *= 0.3f;
					dust5.noGravity = false;
					dust5.scale *= 0.3f;
				}
			}
			drawColor = NPC.buffColor(drawColor, 1f, 0.35f, 0.15f, 1f);
		}
		if (debuffWither)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust6 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 54, ((Entity)npc).velocity.X * 0.4f, -3f, 0, default(Color), 1.35f);
				Dust dust7 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 36, ((Entity)npc).velocity.X * 0.4f, -1.5f, 125, default(Color), 1f);
				dust6.noGravity = true;
				dust6.velocity *= 1.5f;
				dust7.noGravity = true;
				dust7.velocity *= 1.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust6.scale *= 0.25f;
					dust7.scale *= 0.75f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.25f, 0.25f, 0.25f);
			drawColor = NPC.buffColor(drawColor, 0.35f, 0.35f, 0.35f, 1f);
		}
		if (swampRot > 0)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust8 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 188, ((Entity)npc).velocity.X * 0.1f, 0.1f, 100, default(Color), 1f);
				dust8.noGravity = true;
				dust8.scale *= 0.75f;
				Dust dust9 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 256, ((Entity)npc).velocity.X * 0.1f, 0.1f, 100, default(Color), 1f);
				dust9.scale *= 0.75f;
				if (Utils.NextBool(Main.rand, 6))
				{
					dust8.noGravity = false;
					dust8.scale *= 0.45f;
					dust9.noGravity = false;
					dust9.scale *= 0.45f;
				}
			}
			drawColor = NPC.buffColor(drawColor, 0.35f, 0.65f, 0.1f, 1f);
		}
		if (debuffOozed)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust10 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 188, ((Entity)npc).velocity.X * 0.1f, 0.2f, 100, default(Color), 1f);
				Dust dust11 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 256, ((Entity)npc).velocity.X * 0.1f, 0.2f, 100, default(Color), 1.2f);
				if (Utils.NextBool(Main.rand, 4))
				{
					dust10.noGravity = false;
					dust10.scale *= 0.6f;
					dust11.noGravity = false;
					dust11.scale *= 0.6f;
				}
			}
			drawColor = NPC.buffColor(drawColor, 0.35f, 0.75f, 0.1f, 1f);
		}
		if (debuffTerrariumBacklash && !Utils.NextBool(Main.rand, 4))
		{
			Dust dust12 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 60, ((Entity)npc).velocity.X * 0.15f, -6f, 100, default(Color), 2.65f);
			Dust dust13 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 61, ((Entity)npc).velocity.X * 0.15f, -6f, 100, default(Color), 2.35f);
			Dust dust14 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 229, 0f, -3f, 100, default(Color), 1.5f);
			Dust dust15 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 127, ((Entity)npc).velocity.X * 0.15f, -6f, 100, default(Color), 3.25f);
			Dust dust16 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 57, 0f, -3f, 100, default(Color), 2.15f);
			Dust dust17 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 59, ((Entity)npc).velocity.X * 0.15f, -6f, 100, default(Color), 2.65f);
			Dust dust18 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 62, ((Entity)npc).velocity.X * 0.15f, -6f, 100, default(Color), 2.65f);
			dust12.noGravity = true;
			dust15.noGravity = true;
			dust16.noGravity = true;
			dust13.noGravity = true;
			dust14.noGravity = true;
			dust17.noGravity = true;
			dust18.noGravity = true;
			if (Utils.NextBool(Main.rand, 4))
			{
				dust12.scale *= 0.6f;
				dust15.scale *= 0.6f;
				dust16.scale *= 0.6f;
				dust13.scale *= 0.6f;
				dust14.scale *= 0.6f;
				dust17.scale *= 0.6f;
				dust18.scale *= 0.6f;
			}
		}
		if (debuffMagickStaff && !Utils.NextBool(Main.rand, 4))
		{
			Dust dust19 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 86, 0f, -1f, 100, default(Color), 0.75f);
			Dust dust20 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 87, 0f, -1f, 100, default(Color), 0.75f);
			Dust dust21 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 88, 0f, -1f, 100, default(Color), 0.75f);
			Dust dust22 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 89, 0f, -1f, 100, default(Color), 0.75f);
			Dust dust23 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 90, 0f, -1f, 100, default(Color), 0.75f);
			dust19.noGravity = true;
			dust20.noGravity = true;
			dust21.noGravity = true;
			dust22.noGravity = true;
			dust23.noGravity = true;
			if (Utils.NextBool(Main.rand, 4))
			{
				dust19.scale *= 0.6f;
				dust20.scale *= 0.6f;
				dust21.scale *= 0.6f;
				dust22.scale *= 0.6f;
				dust23.scale *= 0.6f;
			}
		}
		if (debuffFreezing)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust24 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, ModContent.DustType<FrozenDust>(), ((Entity)npc).velocity.X, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 0.8f);
				dust24.noGravity = true;
				dust24.velocity *= 1f;
				dust24.velocity.Y -= 0.3f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust24.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.2f, 0.6f);
			drawColor = NPC.buffColor(drawColor, 0.35f, 0.65f, 1f, 1f);
		}
		if (debuffBlight)
		{
			Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, ModContent.DustType<ToxicDust>(), 0f, 0f, 150, default(Color), 1.25f).fadeIn = 0.5f + Utils.NextFloat(Main.rand) * 0.5f;
			drawColor = NPC.buffColor(drawColor, 0.4f, 0.85f, 0.35f, 1f);
		}
		if (debuffPetrify)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust25 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 1, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 0.6f);
				dust25.noGravity = true;
				dust25.velocity *= 1.8f;
				dust25.velocity.Y -= 0.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust25.noGravity = false;
					dust25.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.1f, 0.1f);
			drawColor = NPC.buffColor(drawColor, 0.45f, 0.45f, 0.45f, 1f);
		}
		if (debuffEnfeeble)
		{
			if (!Utils.NextBool(Main.rand, 6))
			{
				Dust obj2 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 15, 0f, 0f, 255, default(Color), 0.5f);
				obj2.shader = GameShaders.Armor.GetSecondaryShader(34, Main.LocalPlayer);
				obj2.noGravity = true;
				obj2.velocity *= 0f;
				obj2.fadeIn = 1.75f;
			}
			drawColor = NPC.buffColor(drawColor, 0.65f, 0.4f, 0.5f, 1f);
		}
		if (debuffDarkContagion)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust obj3 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 65, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 2f);
				obj3.noGravity = true;
				obj3.velocity *= 1.5f;
				obj3.velocity.Y -= 0.5f;
			}
			drawColor = NPC.buffColor(drawColor, 0.55f, 0.1f, 0.6f, 1f);
		}
		if (debuffStrangeSkull)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust26 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 63, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1f);
				dust26.noGravity = true;
				dust26.velocity *= 1.8f;
				dust26.velocity.Y -= 0.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust26.noGravity = false;
					dust26.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.2f, 0.2f, 0.2f);
		}
		if (debuffCorrosion)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust27 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 52, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1f);
				dust27.noGravity = true;
				dust27.velocity *= 1f;
				dust27.velocity.Y -= 0.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust27.noGravity = false;
					dust27.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.1f, 0.6f);
			drawColor = NPC.buffColor(drawColor, 0.85f, 0.2f, 0.85f, 1f);
		}
		if (debuffSpored)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust28 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, ModContent.DustType<MushroomDust>(), ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 0.45f);
				dust28.noGravity = true;
				dust28.velocity *= 1f;
				dust28.velocity.Y -= 0.3f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust28.noGravity = false;
					dust28.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.1f, 0.6f);
			drawColor = NPC.buffColor(drawColor, 0.65f, 0.95f, 1f, 1f);
		}
		if (debuffLegacy)
		{
			if (!Utils.NextBool(Main.rand, 2))
			{
				Dust obj4 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 54, ((Entity)npc).velocity.X * 0.25f, ((Entity)npc).velocity.Y * 0.25f, 100, default(Color), 1.5f);
				obj4.noGravity = true;
				obj4.velocity *= 0f;
			}
			Lighting.AddLight(((Entity)npc).Center, 0.3f, 0.3f, 0.3f);
			drawColor = NPC.buffColor(drawColor, 0.85f, 0.85f, 0.85f, 1f);
		}
		if (debuffFungalGrowth)
		{
			if (Utils.NextBool(Main.rand, 5))
			{
				Dust dust29 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, ModContent.DustType<MushroomDust>(), ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1.2f);
				dust29.noGravity = true;
				dust29.velocity *= 1f;
				dust29.velocity.Y -= 0.3f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust29.noGravity = false;
					dust29.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.1f, 0.1f, 0.6f);
			drawColor = NPC.buffColor(drawColor, 0.75f, 0.75f, 1f, 1f);
		}
		if (debuffDecayingFlesh)
		{
			if (Utils.NextBool(Main.rand, 2))
			{
				Dust dust30 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 27, 0f, 0f, 0, default(Color), 1.5f);
				dust30.noGravity = true;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust30.noGravity = false;
					dust30.scale *= 0.75f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.15f, 0.1f, 0.3f);
			drawColor = NPC.buffColor(drawColor, 0.75f, 0.5f, 0.8f, 1f);
		}
		if (debuffMirroroftheBeholder)
		{
			drawColor = Color.White;
		}
		if (debuffIlluminated)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust31 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 205, ((Entity)npc).velocity.X, ((Entity)npc).velocity.Y * 1.25f, 100, default(Color), 1f);
				dust31.noGravity = true;
				dust31.velocity *= 0f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust31.scale *= 0.6f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.5f, 0.5f, 0.5f);
		}
		if (debuffNapalm)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust32 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 60, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 2.8f);
				Dust dust33 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 64, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 2f);
				Dust dust34 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 55, ((Entity)npc).velocity.X * 0.4f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1.6f);
				dust32.noGravity = true;
				dust32.velocity *= 1.8f;
				dust32.velocity.Y -= 0.5f;
				dust33.noGravity = true;
				dust33.velocity *= 1.8f;
				dust33.velocity.Y -= 0.5f;
				dust34.noGravity = true;
				dust34.velocity *= 1.8f;
				dust34.velocity.Y -= 0.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust32.noGravity = false;
					dust32.scale *= 0.5f;
					dust33.noGravity = false;
					dust33.scale *= 0.5f;
					dust34.noGravity = false;
					dust34.scale *= 0.5f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.7f, 0.7f, 0.1f);
			drawColor = NPC.buffColor(drawColor, 0.25f, 0.25f, 0.25f, 1f);
		}
		if (debuffNPCDarkIntent > 0 && (npc.shadowFlame || debuffLightCurse) && Utils.NextBool(Main.rand, 15))
		{
			IEntitySource source_FromThis = ((Entity)npc).GetSource_FromThis((string)null);
			Vector2 pos = ((Entity)npc).position + new Vector2((float)Main.rand.Next(((Entity)npc).width + 8), (float)Main.rand.Next(((Entity)npc).height));
			Gore.NewGoreDirect(source_FromThis, pos, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>("GoreLightCurse").Type, 0.75f).velocity = new Vector2(0f, -1f);
		}
		if (debuffLightCurse)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust35 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 173, ((Entity)npc).velocity.X * 0.6f, -1f, 0, default(Color), 0.75f);
				Dust dust36 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 27, ((Entity)npc).velocity.X * 0.6f, -3f, 200, new Color(8, 0, 255), 1.5f);
				Dust dust37 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 118, ((Entity)npc).velocity.X * 0.6f, -1.5f, 200, default(Color), 1f);
				dust35.noGravity = true;
				dust35.velocity *= 1.5f;
				dust36.noGravity = true;
				dust36.velocity *= 1.5f;
				dust37.noGravity = true;
				dust37.velocity *= 1.5f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust35.scale *= 0.25f;
					dust36.scale *= 0.75f;
					dust37.scale *= 0.75f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.7f, 0.1f, 0.7f);
		}
		if (insanityBuffIndex > -1)
		{
			if (!Utils.NextBool(Main.rand, 5))
			{
				Dust dust38 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 27, 0f, 0f, 255, default(Color), 1f);
				dust38.fadeIn = 1f + Utils.NextFloat(Main.rand) * 0.25f;
				dust38.noGravity = true;
				if (Utils.NextBool(Main.rand, 3))
				{
					dust38.scale *= 0.25f;
				}
			}
			drawColor = NPC.buffColor(drawColor, 0.75f, 0.4f, 0.85f, 1f);
		}
		if (debuffHolyGlare)
		{
			if (holyGlareMode == 0)
			{
				if (!Utils.NextBool(Main.rand, 6))
				{
					Dust obj5 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 57, 0f, 0f, 150, default(Color), 0.5f);
					obj5.noGravity = true;
					obj5.velocity *= 0f;
					obj5.fadeIn = 1.75f;
				}
			}
			else if (!Utils.NextBool(Main.rand, 6))
			{
				Dust obj6 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, 173, 0f, 0f, 0, default(Color), 0.5f);
				obj6.noGravity = true;
				obj6.velocity *= 0f;
				obj6.fadeIn = 1.75f;
			}
		}
		if (debuffSundered)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust39 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 7, ((Entity)npc).velocity.X * 0.1f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1.4f);
				dust39.noGravity = true;
				dust39.velocity *= 1f;
				dust39.velocity.Y -= 0.3f;
				Dust dust40 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width + 4, ((Entity)npc).height + 4, 9, ((Entity)npc).velocity.X * 0.1f, ((Entity)npc).velocity.Y * 0.4f, 100, default(Color), 1.2f);
				dust40.noGravity = true;
				dust40.velocity *= 1f;
				dust40.velocity.Y -= 0.3f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust39.noGravity = false;
					dust39.scale *= 0.4f;
					dust40.noGravity = false;
					dust40.scale *= 0.4f;
				}
			}
			Lighting.AddLight(((Entity)npc).Center, 0.78f, 0.65f, 0.1f);
			drawColor = NPC.buffColor(drawColor, 0.78f, 0.65f, 0.1f, 1f);
		}
		if (chill > 0)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust41 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(2f, 2f), ((Entity)npc).width, ((Entity)npc).height, ModContent.DustType<FrozenDust>(), ((Entity)npc).velocity.X, ((Entity)npc).velocity.Y * 0.2f, 175, default(Color), 0.3f * (float)chill);
				dust41.noGravity = true;
				dust41.velocity *= 1f;
				dust41.velocity.Y -= 0.1f;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust41.scale *= 0.5f;
				}
			}
			float factor = 1f - 0.2f * (float)chill;
			drawColor = NPC.buffColor(drawColor, factor, factor, 1f, 1f);
		}
		if (schmelze > 0 && !Utils.NextBool(Main.rand, 4))
		{
			Dust dust42 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 6, ((Entity)npc).velocity.X * 0.4f, -0.75f * (float)schmelze, 100, default(Color), 0.8f * (float)schmelze);
			Dust dust43 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 60, ((Entity)npc).velocity.X * 0.4f, -0.75f * (float)schmelze, 100, default(Color), 0.75f * (float)schmelze);
			Dust dust44 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 55, ((Entity)npc).velocity.X * 0.4f, -0.85f * (float)schmelze, 100, default(Color), 0.35f * (float)schmelze);
			dust42.noGravity = true;
			dust43.noGravity = true;
			dust44.noGravity = true;
			if (Utils.NextBool(Main.rand, 4))
			{
				dust42.noGravity = true;
				dust42.scale *= 0.15f * (float)schmelze;
				dust43.noGravity = true;
				dust43.scale *= 0.15f * (float)schmelze;
				dust44.noGravity = true;
				dust44.scale *= 0.15f * (float)schmelze;
			}
		}
		if (spearmint > 0)
		{
			if (!Utils.NextBool(Main.rand, 4))
			{
				Dust dust45 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 46, ((Entity)npc).velocity.X * 0.4f, -0.75f * (float)spearmint, 100, default(Color), 0.3f * (float)spearmint);
				Dust dust46 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 39, ((Entity)npc).velocity.X * 0.4f, -0.75f * (float)spearmint, 100, default(Color), 0.4f * (float)spearmint);
				Dust dust47 = Dust.NewDustDirect(((Entity)npc).position - new Vector2(3f, 2f), ((Entity)npc).width, ((Entity)npc).height, 44, ((Entity)npc).velocity.X * 0.4f, -0.75f * (float)spearmint, 100, default(Color), 0.65f * (float)spearmint);
				dust45.noGravity = true;
				dust46.noGravity = true;
				dust47.noGravity = true;
				if (Utils.NextBool(Main.rand, 4))
				{
					dust45.noGravity = true;
					dust45.scale *= 0.25f * (float)spearmint;
					dust46.noGravity = true;
					dust46.scale *= 0.25f * (float)spearmint;
					dust47.noGravity = true;
					dust47.scale *= 0.25f * (float)spearmint;
				}
			}
			drawColor = NPC.buffColor(drawColor, 0.6f, 0.95f, 0.25f, 1f);
		}
		if (bloodyWandStack > 0)
		{
			float factor2 = 1f - (float)bloodyWandStack * 0.16f;
			drawColor = NPC.buffColor(drawColor, 1f, factor2, factor2, 1f);
		}
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		if (spawnInfo.Player.ZoneShimmer || !spawnInfo.Water || !spawnInfo.Player.InModBiome<DepthsBiome>())
		{
			return;
		}
		pool.Clear();
		pool.Add(ModContent.NPCType<Barracuda>(), 0.85f);
		pool.Add(ModContent.NPCType<Globee>(), 0.05f);
		pool.Add(ModContent.NPCType<Hammerhead>(), 0.25f);
		pool.Add(ModContent.NPCType<GigaClam>(), 0.65f);
		pool.Add(63, 0.25f);
		pool.Add(58, 0.25f);
		pool.Add(ModContent.NPCType<GiantIsopod>(), 0.05f);
		pool.Add(ModContent.NPCType<Lobster>(), 0.15f);
		pool.Add(ModContent.NPCType<BlueLobster>(), 0.1f);
		pool.Add(ModContent.NPCType<GoldLobster>(), 0.0006f);
		pool.Add(ModContent.NPCType<DumboOctopus>(), 0.08f);
		pool.Add(ModContent.NPCType<PurpleDumboOctopus>(), 0.04f);
		pool.Add(ModContent.NPCType<GoldDumboOctopus>(), 0.0006f);
		if (!Main.hardMode)
		{
			if (!spawnInfo.PlayerSafe)
			{
				pool.Add(ModContent.NPCType<Octopus>(), 0.3f);
				pool.Add(ModContent.NPCType<MorayHead>(), 0.05f);
			}
			pool.Add(ModContent.NPCType<Sharptooth>(), 1f);
			pool.Add(ModContent.NPCType<ManofWar>(), 0.65f);
			pool.Add(ModContent.NPCType<Blowfish>(), 0.35f);
			return;
		}
		if (!spawnInfo.PlayerSafe)
		{
			pool.Add(ModContent.NPCType<Octopus>(), 0.1f);
			pool.Add(ModContent.NPCType<MorayHead>(), 0.02f);
			pool.Add(ModContent.NPCType<PutridSerpent>(), 0.15f);
			pool.Add(ModContent.NPCType<Kraken>(), 0.15f);
			pool.Add(ModContent.NPCType<VoltEelHead>(), 0.05f);
		}
		pool.Add(ModContent.NPCType<Sharptooth>(), 0.1f);
		pool.Add(ModContent.NPCType<ManofWar>(), 0.1f);
		pool.Add(ModContent.NPCType<Blowfish>(), 0.1f);
		pool.Add(103, 0.2f);
		pool.Add(ModContent.NPCType<Whale>(), 0.02f);
		pool.Add(ModContent.NPCType<Blobfish>(), 0.15f);
		pool.Add(ModContent.NPCType<VampireSquid>(), 0.25f);
		pool.Add(ModContent.NPCType<FeedingFrenzy>(), 0.4f);
		pool.Add(ModContent.NPCType<CrownofThorns>(), 0.3f);
		pool.Add(ModContent.NPCType<AbyssalAngler>(), 0.05f);
		int submergedMimicType = ModContent.NPCType<SubmergedMimic>();
		if (!NPC.npcsFoundForCheckActive[submergedMimicType])
		{
			pool.Add(ModContent.NPCType<SubmergedMimic>(), 0.02f);
		}
		if (NPC.downedPlantBoss)
		{
			pool.Add(ModContent.NPCType<AquaticHallucination>(), 0.2f);
		}
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
	{
		if (player.GetThoriumPlayer().buffWarmonger)
		{
			spawnRate = (int)((float)spawnRate * 0.4f);
			maxSpawns = (int)((float)maxSpawns * 2.5f);
		}
		if (!player.ZoneShimmer && player.InModBiome<DepthsBiome>())
		{
			spawnRate = (int)((float)spawnRate * 0.15f);
			maxSpawns = (int)((float)maxSpawns * 1.65f);
		}
		if (Main.raining && Main.hardMode && player.ZoneSnow)
		{
			spawnRate = (int)((float)spawnRate * 0.5f);
			maxSpawns = (int)((float)maxSpawns * 2f);
		}
	}

	private void HandleDigesterConsume(NPC npc, Player player, int damageDone)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI && !firstHitDigest && enemyDigest > 0)
		{
			int healAmount = damageDone / 10;
			if (healAmount > enemyDigest)
			{
				healAmount = enemyDigest;
			}
			if (healAmount <= 0)
			{
				healAmount = 1;
			}
			player.HealLife(healAmount);
			ConsumeDigester(npc, player, healAmount, broadcast: true);
		}
	}

	public void ConsumeDigester(NPC npc, Player player, int value, bool broadcast = false)
	{
		if (!broadcast && Main.netMode == 1)
		{
			enemyDigest = value;
		}
		else if (Main.netMode != 1)
		{
			enemyDigest -= value;
			if (enemyDigest < 0)
			{
				enemyDigest = 0;
			}
		}
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			int newValue = ((Main.netMode == 2) ? enemyDigest : value);
			ThoriumNetHandler.NPCConsumeDigesterSend(npc, player, newValue);
		}
	}

	public void ApplyDigester(NPC npc, Player player, bool broadcast = false)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (enemyDigest == 0 && Main.myPlayer == ((Entity)player).whoAmI)
		{
			firstHitDigest = true;
		}
		enemyDigest = 20;
		if (Main.netMode != 2)
		{
			SoundEngine.PlaySound(ref SoundID.Item56, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
			for (int u = 0; u < 15; u++)
			{
				int dust = Dust.NewDust(((Entity)npc).Center, 10, 10, 157, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 125, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
		}
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			ThoriumNetHandler.NPCApplyDigesterSend(npc, player);
		}
	}

	public void SetDarkIntentTime(NPC npc, Player player, int time, bool broadcast = false)
	{
		if (debuffNPCDarkIntent <= 0)
		{
			debuffNPCDarkIntent = time;
			if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
			{
				ThoriumNetHandler.NPCSetDarkIntentTimeSend(npc, player, time);
			}
		}
	}

	public void SetNightShadeTime(NPC npc, Player player, int time, bool broadcast = false)
	{
		if (debuffNPCNightshade <= 0)
		{
			debuffNPCNightshade = time;
			if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
			{
				ThoriumNetHandler.NPCSetNightShadeTimeSend(npc, player, time);
			}
		}
	}

	public void SetMagmaLocketTime(NPC npc, Player player, int time, bool broadcast = false)
	{
		if (debuffNPCMagmaLocket <= 0)
		{
			debuffNPCMagmaLocket = time;
			if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
			{
				ThoriumNetHandler.NPCSetMagmaLocketTimeSend(npc, player, time);
			}
		}
	}

	public void SetHexingTalismanTime(NPC npc, Player player, int time, bool broadcast = false)
	{
		if (debuffNPCHexingTalisman <= 0)
		{
			debuffNPCHexingTalisman = time;
			if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
			{
				ThoriumNetHandler.NPCSetHexingTalismanTimeSend(npc, player, time);
			}
		}
	}

	public void SetHolyGlareMode(NPC npc, Player player, int mode, bool broadcast = false)
	{
		holyGlareMode = mode;
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			ThoriumNetHandler.NPCSetHolyGlareModeSend(npc, player, mode);
		}
	}

	public void ApplySwampRotStack(NPC npc, Player player, int stack, bool broadcast = false)
	{
		swampRot = stack;
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			ThoriumNetHandler.NPCApplySwampRotStackSend(npc, player, stack);
		}
	}

	public void ApplySchmelzeStack(NPC npc, Player player, int stack, bool broadcast = false)
	{
		schmelze = stack;
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			ThoriumNetHandler.NPCApplySchmelzeStackSend(npc, player, stack);
		}
	}

	public void ApplySpearmintStack(NPC npc, Player player, int stack, bool broadcast = false)
	{
		spearmint = stack;
		if (broadcast && (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)))
		{
			ThoriumNetHandler.NPCApplySpearmintStackSend(npc, player, stack);
		}
	}

	private bool NecroticSkullSoulStoneNotAllowed(NPC npc)
	{
		if (((Entity)npc).active && !npc.SpawnedFromStatue && ((npc.type != 1 && npc.type != 535) || !NPC.npcsFoundForCheckActive[50]) && npc.type != 267 && npc.IsHostile())
		{
			return npc.IsBossOrRelated();
		}
		return true;
	}

	public void TrySetNecroticSkullTime(NPC npc, int time = 600)
	{
		if (!NecroticSkullSoulStoneNotAllowed(npc))
		{
			effectNecroticSkull = time;
		}
	}

	public void TrySetSoulStoneTime(NPC npc, int time = 600)
	{
		if (!NecroticSkullSoulStoneNotAllowed(npc))
		{
			effectSoulstone = time;
		}
	}
}
