using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.Banners;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

public class LifeCrystalMimic : ModNPC
{
	private enum AIMode : byte
	{
		Idle,
		Flying,
		Start_Charge,
		Charging,
		Spinning
	}

	private int[] oldFrame;

	private AIMode AIState
	{
		get
		{
			return (AIMode)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = (int)value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 17;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 15;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 3;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<EarthenGolem>()));
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][20] = true;
	}

	public override void SetDefaults()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModNPC)this).NPC).width = 30;
		((Entity)((ModNPC)this).NPC).height = 30;
		((ModNPC)this).NPC.damage = 20;
		((ModNPC)this).NPC.defense = 8;
		((ModNPC)this).NPC.lifeMax = 200;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.HitSound = SoundID.Item27;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath6;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 1, 0, 0);
		((ModNPC)this).NPC.rarity = 2;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).Banner = ((ModNPC)this).NPC.type;
		((ModNPC)this).BannerItem = ModContent.ItemType<LifeCrystalMimicBanner>();
		oldFrame = new int[Sets.TrailCacheLength[((ModNPC)this).NPC.type]];
		((ModNPC)this).DrawOffsetY = -2f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!SpawnInfoUtils.NormalSpawn(spawnInfo) || !SpawnInfoUtils.InCaverns(spawnInfo))
		{
			return 0f;
		}
		float chance = 0f;
		if (Main.hardMode || (NPC.downedBoss3 && spawnInfo.Player.statLifeMax2 >= 200))
		{
			int x = spawnInfo.SpawnTileX;
			int y = spawnInfo.SpawnTileY;
			if (!WorldGen.SolidOrSlopedTile(x, y - 1) && !WorldGen.SolidOrSlopedTile(x + 1, y - 1) && WorldGen.SolidTile(x, y, false) && WorldGen.SolidTile(x + 1, y, false))
			{
				chance = 0.008f;
			}
		}
		return chance;
	}

	public override void AI()
	{
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0975: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.ShowNameOnHover = AIState != AIMode.Idle;
		Player player;
		if (AIState == AIMode.Idle)
		{
			if (((ModNPC)this).NPC.ai[3] == 0f)
			{
				((Entity)((ModNPC)this).NPC).position.X += 8f;
				((ModNPC)this).NPC.ai[3] = 1f;
			}
			((ModNPC)this).NPC.TargetClosest(true);
			player = Main.player[((ModNPC)this).NPC.target];
			if (Main.netMode == 1)
			{
				return;
			}
			if (Math.Abs(((Entity)((ModNPC)this).NPC).velocity.X) > 2f || Math.Abs(((Entity)((ModNPC)this).NPC).velocity.Y) > 4f)
			{
				AIState = AIMode.Flying;
				((ModNPC)this).NPC.netUpdate = true;
				return;
			}
			Rectangle dangerZone = default(Rectangle);
			((Rectangle)(ref dangerZone))._002Ector((int)((Entity)((ModNPC)this).NPC).position.X - 100, (int)((Entity)((ModNPC)this).NPC).position.Y - 100, ((Entity)((ModNPC)this).NPC).width + 200, ((Entity)((ModNPC)this).NPC).height + 200);
			Rectangle hitbox = ((Entity)player).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(dangerZone) || ((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
			{
				AIState = AIMode.Spinning;
				((ModNPC)this).NPC.ai[1] = -10f;
				((ModNPC)this).NPC.netUpdate = true;
				((Entity)((ModNPC)this).NPC).velocity.Y -= ((((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax) ? 6f : 3f);
			}
			return;
		}
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead)
		{
			((ModNPC)this).NPC.TargetClosest(true);
			((ModNPC)this).NPC.netUpdate = true;
		}
		player = Main.player[((ModNPC)this).NPC.target];
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.damage = ((ModNPC)this).NPC.defDamage;
		((ModNPC)this).NPC.defense = ((ModNPC)this).NPC.defDefense;
		((ModNPC)this).NPC.takenDamageMultiplier = 1f;
		Lighting.AddLight(((Entity)((ModNPC)this).NPC).Center, 0.4f, 0.15f, 0.05f);
		Vector2 direction = ((Entity)player).Center - ((Entity)((ModNPC)this).NPC).Center;
		float distance = ((Vector2)(ref direction)).Length();
		float rotToPlayer = Utils.ToRotation(direction);
		if (AIState == AIMode.Flying)
		{
			float speed = 1.5f;
			float accel = 0.04f;
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[1] > 400f)
			{
				((ModNPC)this).NPC.TargetClosest(true);
				AIState = AIMode.Start_Charge;
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[2] = 0f;
				((ModNPC)this).NPC.ai[3] = 1f;
				((ModNPC)this).NPC.netUpdate = true;
				return;
			}
			if (distance < 250f)
			{
				float accel2 = 0.04f;
				((ModNPC)this).NPC.ai[2] += 0.9f;
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + ((((ModNPC)this).NPC.ai[2] > 0f) ? accel2 : (0f - accel2));
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + ((Math.Abs(((ModNPC)this).NPC.ai[2]) > 100f) ? accel2 : (0f - accel2));
				if (((ModNPC)this).NPC.ai[2] > 200f)
				{
					((ModNPC)this).NPC.ai[2] = -200f;
				}
			}
			if (distance > 350f)
			{
				speed = 6f;
				accel = 0.35f;
			}
			else if (distance > 300f)
			{
				speed = 3.5f;
				accel = 0.25f;
			}
			else if (distance > 250f)
			{
				speed = 2f;
				accel = 0.125f;
			}
			distance = speed / distance;
			direction *= distance;
			if (player.dead)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				direction.X = (float)((Entity)((ModNPC)this).NPC).direction * speed / 2f;
				direction.Y = (0f - speed) / 2f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < direction.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + accel;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > direction.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - accel;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.Y < direction.Y)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + accel;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.Y > direction.Y)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - accel;
			}
			float rotSpeed = 0.08f;
			((ModNPC)this).NPC.rotation = Utils.AngleTowards(((ModNPC)this).NPC.rotation, rotToPlayer - (float)Math.PI / 2f, rotSpeed);
		}
		else if (AIState == AIMode.Start_Charge)
		{
			SoundStyle forceRoar = SoundID.ForceRoar;
			((SoundStyle)(ref forceRoar)).Volume = 0.2f;
			((SoundStyle)(ref forceRoar)).Pitch = 0.4f;
			SoundEngine.PlaySound(ref forceRoar, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			distance = (float)(((float)((ModNPC)this).NPC.life < (float)((ModNPC)this).NPC.lifeMax * 0.5f) ? 14 : 10) / distance;
			direction *= distance;
			((Entity)((ModNPC)this).NPC).velocity = direction;
			((ModNPC)this).NPC.rotation = Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity) - (float)Math.PI / 2f;
			AIState = AIMode.Charging;
			((ModNPC)this).NPC.netUpdate = true;
		}
		else if (AIState == AIMode.Charging)
		{
			if (((ModNPC)this).NPC.ai[3] >= 3f)
			{
				NPC nPC = ((ModNPC)this).NPC;
				nPC.damage += ((ModNPC)this).NPC.defDamage / 2;
				NPC nPC2 = ((ModNPC)this).NPC;
				nPC2.defDefense /= 2;
				((ModNPC)this).NPC.takenDamageMultiplier = 1.5f;
			}
			((ModNPC)this).NPC.ai[1] += 1f;
			if (((ModNPC)this).NPC.ai[1] >= 15f)
			{
				NPC nPC3 = ((ModNPC)this).NPC;
				((Entity)nPC3).velocity = ((Entity)nPC3).velocity * 0.975f;
				if (((Entity)((ModNPC)this).NPC).velocity.X > -0.1f && ((Entity)((ModNPC)this).NPC).velocity.X < 0.1f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 0f;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.Y > -0.1f && ((Entity)((ModNPC)this).NPC).velocity.Y < 0.1f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				}
			}
			if (((ModNPC)this).NPC.justHit && ((ModNPC)this).NPC.ai[1] >= 10f && ((ModNPC)this).NPC.ai[1] < 50f && (((ModNPC)this).NPC.ai[3] == 1f || ((ModNPC)this).NPC.ai[3] == 3f))
			{
				((ModNPC)this).NPC.ai[3] += 1f;
				((ModNPC)this).NPC.ai[2] = 2f;
				((Entity)((ModNPC)this).NPC).velocity = Utils.ToRotationVector2(Utils.AngleTowards(((ModNPC)this).NPC.rotation + (float)Math.PI / 2f, rotToPlayer, -(float)Math.PI / 4f)) * ((Vector2)(ref ((Entity)((ModNPC)this).NPC).velocity)).Length();
				((ModNPC)this).NPC.netUpdate = true;
			}
			if (((ModNPC)this).NPC.ai[1] >= 60f)
			{
				((ModNPC)this).NPC.ai[2] += 1f;
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.TargetClosest(true);
				if (((ModNPC)this).NPC.ai[2] >= 3f)
				{
					if (Main.netMode != 1)
					{
						AIState = (Utils.NextBool(Main.rand) ? AIMode.Flying : AIMode.Spinning);
						((ModNPC)this).NPC.ai[2] = 0f;
						((ModNPC)this).NPC.netUpdate = true;
					}
				}
				else
				{
					AIState = AIMode.Start_Charge;
				}
			}
			else
			{
				((ModNPC)this).NPC.rotation = Utils.ToRotation(((Entity)((ModNPC)this).NPC).velocity) - (float)Math.PI / 2f;
			}
		}
		else if (AIState == AIMode.Spinning)
		{
			NPC nPC4 = ((ModNPC)this).NPC;
			((Entity)nPC4).velocity = ((Entity)nPC4).velocity * 0.96f;
			if (((Entity)((ModNPC)this).NPC).velocity.X > -0.1f && ((Entity)((ModNPC)this).NPC).velocity.X < 0.1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.Y > -0.1f && ((Entity)((ModNPC)this).NPC).velocity.Y < 0.1f)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			}
			((ModNPC)this).NPC.ai[1] += 1f;
			float rotSpeed2 = 0.08f;
			((ModNPC)this).NPC.rotation = Utils.AngleTowards(((ModNPC)this).NPC.rotation, rotToPlayer - (float)Math.PI / 2f, rotSpeed2);
			if (((ModNPC)this).NPC.ai[1] >= 160f)
			{
				((ModNPC)this).NPC.ai[1] = 0f;
				((ModNPC)this).NPC.ai[3] = 3f;
				((ModNPC)this).NPC.TargetClosest(true);
				AIState = (player.dead ? AIMode.Flying : AIMode.Start_Charge);
				((ModNPC)this).NPC.netUpdate = true;
			}
		}
	}

	public override void FindFrame(int frameHeight)
	{
		int curFrame = ((ModNPC)this).NPC.frame.Y / frameHeight;
		bool doNormalAnimation = (int)AIState <= 1 || ((int)AIState <= 3 && ((ModNPC)this).NPC.ai[3] <= 2f);
		bool doSpinningAnimation = AIState == AIMode.Spinning || ((AIState == AIMode.Start_Charge || AIState == AIMode.Charging) && ((ModNPC)this).NPC.ai[3] > 2f);
		if (doNormalAnimation || curFrame < 11)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (AIState == AIMode.Flying)
			{
				NPC nPC2 = ((ModNPC)this).NPC;
				nPC2.frameCounter += 1.0 / 160.0 * (double)((ModNPC)this).NPC.ai[1];
			}
			else if (AIState == AIMode.Charging)
			{
				NPC nPC3 = ((ModNPC)this).NPC;
				nPC3.frameCounter += (double)(2f * Math.Min((55f - ((ModNPC)this).NPC.ai[1]) * 0.03f, 1f));
			}
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y / frameHeight > 10)
				{
					((ModNPC)this).NPC.frame.Y = ((!doNormalAnimation) ? (11 * frameHeight) : 0);
				}
			}
		}
		else if ((doSpinningAnimation || curFrame != 0) && curFrame > 10)
		{
			NPC nPC4 = ((ModNPC)this).NPC;
			nPC4.frameCounter += 1.0;
			if (AIState == AIMode.Spinning)
			{
				NPC nPC5 = ((ModNPC)this).NPC;
				nPC5.frameCounter += Math.Min(0.02 * (double)((ModNPC)this).NPC.ai[1], 2.0);
			}
			else if (AIState == AIMode.Charging)
			{
				NPC nPC6 = ((ModNPC)this).NPC;
				nPC6.frameCounter += (double)(2f * Math.Min((55f - ((ModNPC)this).NPC.ai[1]) * 0.03f, 1f));
			}
			if (((ModNPC)this).NPC.frameCounter > 5.0)
			{
				((ModNPC)this).NPC.frameCounter = 0.0;
				((ModNPC)this).NPC.frame.Y += frameHeight;
				if (((ModNPC)this).NPC.frame.Y / frameHeight > 16)
				{
					((ModNPC)this).NPC.frame.Y = (doSpinningAnimation ? (11 * frameHeight) : 0);
				}
			}
		}
		for (int i = oldFrame.Length - 1; i > 0; i--)
		{
			oldFrame[i] = oldFrame[i - 1];
			oldFrame[i] = oldFrame[i - 1];
		}
		oldFrame[0] = ((ModNPC)this).NPC.frame.Y;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (AIState != AIMode.Idle)
		{
			Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
			Rectangle frame = ((ModNPC)this).NPC.frame;
			Vector2 origin = Utils.Size(frame) / 2f;
			Vector2 offset = -screenPos + new Vector2((float)(((Entity)((ModNPC)this).NPC).width / 2), (float)((Entity)((ModNPC)this).NPC).height) + (-new Vector2((float)(frame.Width / 2), (float)frame.Height) + origin) * ((ModNPC)this).NPC.scale + new Vector2(0f, 4f + ((ModNPC)this).DrawOffsetY * ((ModNPC)this).NPC.scale + ((ModNPC)this).NPC.gfxOffY);
			for (int k = ((ModNPC)this).NPC.oldPos.Length - 1; k > 0; k--)
			{
				if (((ModNPC)this).NPC.oldPos[k] != ((Entity)((ModNPC)this).NPC).position)
				{
					frame.Y = oldFrame[k];
					Vector2 position = ((ModNPC)this).NPC.oldPos[k] + offset;
					Color color = drawColor * (0.3f - (float)k * (0.3f / (float)((ModNPC)this).NPC.oldPos.Length));
					spriteBatch.Draw(texture, position, (Rectangle?)frame, color, ((ModNPC)this).NPC.oldRot[k], origin, ((ModNPC)this).NPC.scale, (SpriteEffects)0, 0f);
				}
			}
		}
		return true;
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 10; k++)
			{
				Dust obj = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, 0f, 0f, 0, default(Color), 1.5f);
				obj.velocity *= 2f;
				obj.noGravity = true;
				Dust obj2 = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 12, 0f, 0f, 0, default(Color), 1f);
				obj2.velocity *= 2f;
				obj2.noGravity = true;
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			for (int i = 0; i < 3; i++)
			{
				Gore obj3 = Gore.NewGoreDirect(source, ((Entity)((ModNPC)this).NPC).Left + new Vector2(0f, -10f), new Vector2((float)Main.rand.Next(-2, 3), (float)Main.rand.Next(-2, 3)), 61, ((ModNPC)this).NPC.scale);
				obj3.velocity *= 0.5f;
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 30.0; j++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 31, 0f, 0f, 0, default(Color), 1f).noGravity = true;
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 12, 0f, 0f, 0, default(Color), 1f).noGravity = true;
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(188, 1, 2, 4));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)new DropBasedOnExpertMode(ItemDropRule.Common(ModContent.ItemType<LifeQuartz>(), 1, 8, 16), ItemDropRule.Common(ModContent.ItemType<LifeQuartz>(), 1, 16, 32)));
		LeadingConditionRule notHardmodeRule = new LeadingConditionRule((IItemDropRuleCondition)(object)new NotHardmodeCondition());
		LeadingConditionRule isHardmodeRule = new LeadingConditionRule((IItemDropRuleCondition)(object)new IsHardmodeWithUICondition());
		Chains.OnSuccess((IItemDropRule)(object)notHardmodeRule, ItemDropRule.OneFromOptions(1, new int[2]
		{
			49,
			ModContent.ItemType<LifeGem>()
		}), false);
		Chains.OnSuccess((IItemDropRule)(object)isHardmodeRule, ItemDropRule.OneFromOptions(1, new int[3]
		{
			49,
			ModContent.ItemType<LifeGem>(),
			535
		}), false);
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notHardmodeRule);
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)isHardmodeRule);
	}
}
