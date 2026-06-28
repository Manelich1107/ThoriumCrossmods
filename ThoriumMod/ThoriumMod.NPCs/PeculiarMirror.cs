using System;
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
using Terraria.ModLoader.Utilities;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Core.Handlers.ScreenShakeHandler;
using ThoriumMod.NPCs.BossMini;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "IllusionistSpawn" })]
public class PeculiarMirror : ModNPC
{
	public int counter;

	public bool startDespawn;

	public const float SpawnTrigger = 1f;

	private int[] framesTilNextFrame = new int[7] { 127, 4, 2, 2, 2, 4, 7 };

	public static LocalizedText ButtonText { get; private set; }

	public static LocalizedText WarningFallbackText { get; private set; }

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 11;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<RagingMinotaur>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.NoTownNPCHappiness[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		ButtonText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button", (Func<string>)null);
		WarningFallbackText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "WarningFallback", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		((Entity)((ModNPC)this).NPC).width = 40;
		((Entity)((ModNPC)this).NPC).height = 68;
		((ModNPC)this).NPC.damage = 0;
		((ModNPC)this).NPC.defense = 0;
		((ModNPC)this).NPC.lifeMax = 31;
		((ModNPC)this).NPC.rarity = 6;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.townNPC = true;
		((ModNPC)this).NPC.homeless = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((ModNPC)this).NPC.dontTakeDamage = true;
		((ModNPC)this).NPC.chaseable = false;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheDungeon });
	}

	public override void FindFrame(int frameHeight)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		NPC nPC = ((ModNPC)this).NPC;
		nPC.frameCounter += 1.0;
		if (((ModNPC)this).NPC.ai[0] != 1f)
		{
			if (counter >= 7 || ((ModNPC)this).NPC.frameCounter > (double)framesTilNextFrame[counter])
			{
				counter++;
				((ModNPC)this).NPC.frameCounter = 0.0;
				if (counter >= 7)
				{
					counter = 0;
				}
			}
		}
		else
		{
			if (counter < 7)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				counter = 7;
			}
			if (((ModNPC)this).NPC.frameCounter > 45.0)
			{
				if (Main.netMode != 2)
				{
					SoundEngine.PlaySound(ref SoundID.Item50, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
					for (int k = 0; k < 4; k++)
					{
						string spawnedGore = "GlassGore" + (k + 1);
						Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -2.5f, 2.5f), Utils.NextFloat(Main.rand, -2.5f, 2.5f));
					}
					ScreenShakeSystem.AddScreenShake(new ScreenShake(10, 2f, ((Entity)((ModNPC)this).NPC).Center));
				}
				counter++;
				((ModNPC)this).NPC.frameCounter = 0.0;
				if (counter >= 11)
				{
					((ModNPC)this).NPC.ai[0] = 2f;
				}
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModNPC)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
		spriteBatch.Draw(texture, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)((ModNPC)this).NPC.frame, Color.White * 0.25f, ((ModNPC)this).NPC.rotation, drawOrigin, 1f + ((ModNPC)this).NPC.ai[2], (SpriteEffects)0, 0f);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		if (ThoriumWorld.downedIllusionist || NPC.npcsFoundForCheckActive[ModContent.NPCType<PeculiarMirror>()] || NPC.npcsFoundForCheckActive[ModContent.NPCType<Illusionist>()])
		{
			return 0f;
		}
		return SpawnCondition.DungeonNormal.Chance * 0.01f;
	}

	public override string GetChat()
	{
		return "Before you sits a rather strange mirror. Something seems to be calling out from it...?";
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		if (((ModNPC)this).NPC.ai[0] == 0f)
		{
			button = ((object)ButtonText).ToString();
		}
	}

	private static bool IsNpcOnscreen(Vector2 center)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int w = NPC.sWidth + NPC.safeRangeX * 2;
		int h = NPC.sHeight + NPC.safeRangeY * 2;
		Rectangle npcScreenRect = Utils.CenteredRectangle(center, new Vector2((float)w, (float)h));
		for (int i = 0; i < 255; i++)
		{
			Player player = Main.player[i];
			if (((Entity)player).active)
			{
				Rectangle rect = player.getRect();
				if (((Rectangle)(ref rect)).Intersects(npcScreenRect))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		if (firstButton)
		{
			float ai0 = 1f;
			if (Main.netMode == 0)
			{
				((ModNPC)this).NPC.ai[0] = ai0;
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncNPCAISend(((ModNPC)this).NPC, ai0, has0: true);
			}
		}
	}

	public override void AI()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.homeless = true;
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.175f, 0.175f, 0.35f);
		((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
		if (((ModNPC)this).NPC.ai[1] == 0f)
		{
			((ModNPC)this).NPC.ai[2] += 0.0025f;
			if (((ModNPC)this).NPC.ai[2] >= 0.15f)
			{
				((ModNPC)this).NPC.ai[1] = 1f;
			}
		}
		else if (((ModNPC)this).NPC.ai[1] == 1f)
		{
			((ModNPC)this).NPC.ai[2] -= 0.0025f;
			if (((ModNPC)this).NPC.ai[2] <= 0f)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
			}
		}
		if (((ModNPC)this).NPC.ai[0] == 2f)
		{
			if (Main.netMode != 1)
			{
				int index = NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<Illusionist>(), 0, 0f, 0f, 840f, 650f, 255);
				if (Main.netMode == 2 && index < Main.maxNPCs)
				{
					NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
				}
				((ModNPC)this).NPC.Despawn();
			}
			if (Main.netMode != 2)
			{
				Main.npcChatText = ((object)WarningFallbackText).ToString();
				SoundEngine.PlaySound(ref SoundID.Item27, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				for (int k = 0; k < 7; k++)
				{
					string spawnedGore = "MirrorGore" + (k + 1);
					Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).position, Vector2.Zero, ((ModType)this).Mod.Find<ModGore>(spawnedGore).Type, 1f).velocity = new Vector2(Utils.NextFloat(Main.rand, -1.5f, 2.5f), Utils.NextFloat(Main.rand, -3.5f, -0.5f));
				}
			}
		}
		((ModNPC)this).NPC.ai[3] += 1f;
		if (Main.netMode != 1 && ((ModNPC)this).NPC.ai[3] > 3600f && !IsNpcOnscreen(((Entity)((ModNPC)this).NPC).Center))
		{
			((ModNPC)this).NPC.Despawn();
		}
	}
}
