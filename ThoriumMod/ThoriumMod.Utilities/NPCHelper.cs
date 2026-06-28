using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using ThoriumMod.NPCs;

namespace ThoriumMod.Utilities;

internal static class NPCHelper
{
	public static ThoriumGlobalNPC GetThoriumGlobalNPC(this NPC npc)
	{
		return npc.GetGlobalNPC<ThoriumGlobalNPC>();
	}

	/// <summary>
	/// Returns true if this NPC is "movement impaired" by vanilla or thorium debuffs
	/// </summary>
	public static bool CCed(this NPC npc)
	{
		if (!npc.confused)
		{
			ThoriumGlobalNPC gnpc = npc.GetThoriumGlobalNPC();
			if (gnpc != null)
			{
				if (!gnpc.debuffOozed && !gnpc.debuffParalyzed && !gnpc.debuffFreezing && !gnpc.debuffFungalGrowth && !gnpc.debuffPetrify && !gnpc.debuffStunned && !gnpc.debuffDistortedTime && !gnpc.debuffCharmed)
				{
					return gnpc.debuffSlowed;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	/// <summary>
	/// This should only be called on the local player. Spawns the given NPC in singleplayer, or sends to the server to spawn it there (if the NPC isn't already alive!)
	/// </summary>
	public static void NPCSpawnOnPlayer(Player player, int type)
	{
		if (Main.netMode != 1)
		{
			NPC.SpawnOnPlayer(((Entity)player).whoAmI, type);
		}
		else
		{
			NetMessage.SendData(61, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, (float)type, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Check if this NPC is tied to the healthpool of another NPC. Sets the parent if it exists.
	/// </summary>
	public static bool IsChild(this NPC npc, out NPC parent)
	{
		bool child = npc.realLife != ((Entity)npc).whoAmI && npc.realLife >= 0 && npc.realLife <= Main.maxNPCs;
		parent = (child ? Main.npc[npc.realLife] : null);
		return child;
	}

	/// <summary>
	/// Returns true if the NPC has on-death effects, which excludes enemies such as slimer, mother slime, corrupt slime, etc.
	/// <para>Use for NPC effects only, and not generic on-hit effects</para>
	/// </summary>
	/// <param name="npc">The NPC.</param>
	public static bool HasOnDeathEffects(this NPC npc)
	{
		if (npc.netID != -2 && npc.netID != -1)
		{
			return !Sets.NeverDropsResourcePickups[npc.type];
		}
		return true;
	}

	/// <summary>
	/// Heals the NPCs if they are below max health, handling overheal. Displays the "intended" heal number.
	/// <para>If this code runs on only one side (server, or one client), concider setting <paramref name="requestOrBroadcast" /> to true, so that netcode is initiated.</para>
	/// </summary>
	/// <param name="npc">The NPC.</param>
	/// <param name="heal">The intended heal amount.</param>
	/// <param name="requestOrBroadcast">If true, gets sent to other side.</param>
	public static void HealLife(this NPC npc, int heal, bool requestOrBroadcast = false)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (requestOrBroadcast && (Main.netMode == 2 || Main.netMode == 1))
		{
			ThoriumNetHandler.NPCHealSend(npc, heal);
			if (Main.netMode == 1)
			{
				return;
			}
		}
		NPC.HealEffect(npc.getRect(), heal, false);
		if (Main.netMode != 1)
		{
			int healReal = npc.lifeMax - npc.life;
			if (healReal > heal)
			{
				healReal = heal;
			}
			if (healReal > 0)
			{
				npc.life += healReal;
				npc.netUpdate = true;
			}
		}
	}

	/// <summary>
	/// Despawns an NPC without dropping loot. Includes netcode if called from the client. Treat it like a "request despawn".
	/// </summary>
	/// <param name="npc">The NPC</param>
	public static void Despawn(this NPC npc)
	{
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.RequestNPCDespawnSend(npc);
			return;
		}
		((Entity)npc).active = false;
		npc.life = 0;
		if (Main.netMode == 2)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Does npc.velocity += velocity. Includes netcode if called from the client.
	/// <para>Do not spam it in AI or similar, only use it for momentary changes such as OnHitPlayer/NPC.</para>
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <param name="velocity">The velocity to add onto the existing velocity</param>
	public static void AddVelocity(this NPC npc, Vector2 velocity)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.RequestNPCVelocitySend(npc, velocity);
			return;
		}
		((Entity)npc).velocity = ((Entity)npc).velocity + velocity;
		if (Main.netMode == 2)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, ((Entity)npc).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Returns true if the NPC is flagged to be immune to all buffs (except tag buffs)
	/// </summary>
	/// <param name="npc"></param>
	/// <returns></returns>
	public static bool ImmuneToAllBuffs(this NPC npc)
	{
		return Sets.ImmuneToRegularBuffs[npc.type];
	}

	/// <summary>
	/// Version of NPC.NewNPC that can be used clientside, used mainly to request a spawn in multiplayer on the client
	/// </summary>
	/// <param name="position">The position to spawn it in</param>
	/// <param name="type">The NPC type</param>
	public static void Spawn(Vector2 position, int type, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f, float ai3 = 0f)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 1)
		{
			ThoriumNetHandler.RequestNPCSpawnSend(position, type, ai0, ai0 != 0f, ai1, ai1 != 0f, ai2, ai2 != 0f, ai3, ai3 != 0f);
			return;
		}
		int index = NPC.NewNPC((IEntitySource)new EntitySource_Misc("Clientside request to spawn NPC"), (int)position.X, (int)position.Y, type, 0, ai0, ai1, ai2, ai3, 255);
		if (index < Main.maxNPCs && Main.netMode == 2)
		{
			NetMessage.SendData(23, -1, -1, (NetworkText)null, index, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Copy of NPC.CanBeChasedBy without the active check. Use in contexts where the NPC might not be active anymore (such as OnHitNPC).
	/// </summary>
	/// <param name="npc">The NPC.</param>
	/// <param name="attacker">The attacker (unused).</param>
	/// <param name="ignoreDontTakeDamage">If dontTakeDamage should be ignored.</param>
	/// <returns>True if chaseable, max life &gt; 5, not friendly, and can take damage.</returns>
	public static bool IsHostile(this NPC npc, object attacker = null, bool ignoreDontTakeDamage = false)
	{
		if (!npc.friendly && npc.lifeMax > 5 && npc.chaseable && (!npc.dontTakeDamage || ignoreDontTakeDamage))
		{
			return !npc.immortal;
		}
		return false;
	}

	/// <summary>
	/// Combination of NOT immortal, OOA, <see cref="M:ThoriumMod.Utilities.NPCHelper.IsChild(Terraria.NPC,Terraria.NPC@)" />, and <see cref="M:ThoriumMod.Utilities.NPCHelper.IsBossOrRelated(Terraria.NPC)" />.
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns><see langword="true" /> if this NPC can be moved by certain abilities</returns>
	public static bool CanBeMoved(this NPC npc)
	{
		if (!npc.immortal && !Sets.BelongsToInvasionOldOnesArmy[npc.type] && !npc.IsChild(out var _))
		{
			return !npc.IsBossOrRelated();
		}
		return false;
	}

	/// <summary>
	/// Checks if the given <paramref name="type" /> is a member of crawdad, giant shelly, and salamander, and can also spawn.
	/// </summary>
	/// <param name="type"></param>
	/// <returns><see langword="true" /> if this NPC type can spawn in the world</returns>
	public static bool CanCrawdadShellySalamanderSpawn(int type)
	{
		string bestiaryId = ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[type];
		int[,] cavernMonsters = NPC.cavernMonsterType;
		for (int i = 0; i < cavernMonsters.GetLength(0); i++)
		{
			for (int j = 0; j < cavernMonsters.GetLength(1); j++)
			{
				int cavernMonster = cavernMonsters[i, j];
				if (ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[cavernMonster] == bestiaryId)
				{
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>
	/// Reimplementation of <see cref="F:Terraria.NPC.npcSlots" /> checking, used for NPCs that return false in <see cref="M:Terraria.ModLoader.ModNPC.CheckActive" />.
	/// </summary>
	/// <param name="NPC"></param>
	public static void CountTowardsNPCSlots(NPC npc)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Rectangle rectangle = default(Rectangle);
		((Rectangle)(ref rectangle))._002Ector((int)(((Entity)npc).Center.X - (float)NPC.sWidth * 2.1f), (int)(((Entity)npc).Center.Y - (float)NPC.sHeight * 2.1f), (int)((float)NPC.sWidth * 2.1f * 2f), (int)((float)NPC.sHeight * 2.1f * 2f));
		for (int i = 0; i < 255; i++)
		{
			Player p = Main.player[i];
			if (!((Entity)p).active)
			{
				continue;
			}
			Rectangle hitbox = ((Entity)p).Hitbox;
			if (((Rectangle)(ref rectangle)).Intersects(hitbox) && npc.releaseOwner == 255 && npc.lifeMax > 0)
			{
				if (Main.slimeRain && Main.slimeRainNPC[npc.type])
				{
					p.nearbyActiveNPCs += npc.npcSlots * Main.slimeRainNPCSlots;
				}
				else
				{
					p.nearbyActiveNPCs += npc.npcSlots;
				}
			}
		}
	}

	public static void DrawLikeVanilla(this NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color color, Texture2D texture = null, Vector2 offset = default(Vector2), Rectangle? frame = null, int? frameCount = null, Vector2 originOffset = default(Vector2), float rotationOffset = 0f, float scaleOffset = 0f)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		Texture2D realTexture = texture ?? TextureAssets.Npc[npc.type].Value;
		float drawOffsetY = Main.NPCAddHeight(npc);
		Rectangle realFrame = (Rectangle)(((_003F?)frame) ?? npc.frame);
		int realFrameCount = frameCount ?? Main.npcFrameCount[npc.type];
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)(realTexture.Width / 2), (float)(realTexture.Height / realFrameCount / 2));
		SpriteEffects effects = (SpriteEffects)(npc.spriteDirection >= 0);
		Vector2 halfSizeOff = drawOrigin * npc.scale;
		Vector2 textureOff = default(Vector2);
		((Vector2)(ref textureOff))._002Ector((float)realTexture.Width * npc.scale / 2f, (float)realTexture.Height * npc.scale / (float)realFrameCount);
		Vector2 drawPos = new Vector2(((Entity)npc).position.X + (float)(((Entity)npc).width / 2), ((Entity)npc).position.Y + (float)((Entity)npc).height + drawOffsetY + npc.gfxOffY + 4f) + halfSizeOff - textureOff + offset - screenPos;
		spriteBatch.Draw(realTexture, drawPos, (Rectangle?)realFrame, color * npc.Opacity, npc.rotation + rotationOffset, drawOrigin + originOffset, npc.scale + scaleOffset, effects, 0f);
	}

	/// <summary>
	/// Moves an NPC in left/right motion, directly above the player.
	/// <para>Uses npc.direction and changes it, requiring npc.TargetClosest to be called with <see langword="false" /> parameter beforehand.</para>
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <param name="target">The targeted player</param>
	/// <param name="offset">X component is the left/right sway length, Y component is general vertical offset</param>
	/// <param name="speed">Move speed</param>
	/// <param name="inertia">Inertia when turning/accelerating. Higher = "slower"</param>
	/// <param name="netUpdate">If npc.netUpdate should be set to true on direction change</param>
	public static void BasicMoveLeftRight(this NPC npc, Player target, Vector2 offset, float speed = 8f, float inertia = 40f, bool netUpdate = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		Vector2 abovePlayer = ((Entity)target).Top + new Vector2((float)((Entity)npc).direction * offset.X, offset.Y - (float)((Entity)npc).height);
		Vector2 val = Vector2.Normalize(abovePlayer - ((Entity)npc).Center);
		float changeDirOffset = offset.X * 0.7f;
		if ((((Entity)npc).direction == -1 && ((Entity)npc).Center.X - changeDirOffset < abovePlayer.X) || (((Entity)npc).direction == 1 && ((Entity)npc).Center.X + changeDirOffset > abovePlayer.X))
		{
			((Entity)npc).direction = ((Entity)npc).direction * -1;
			if (netUpdate)
			{
				npc.netUpdate = true;
			}
		}
		if (((Entity)npc).Top.Y > ((Entity)target).Bottom.Y)
		{
			speed *= 1.5f;
		}
		Vector2 moveTo = val * speed;
		((Entity)npc).velocity = (((Entity)npc).velocity * (inertia - 1f) + moveTo) / inertia;
	}

	/// <summary>
	/// Spider movement like when they are on walls. The AI itself has no connection to walls. Check <see cref="M:ThoriumMod.Utilities.NPCHelper.TransformWall(Terraria.NPC,System.Int32,System.Boolean)" /> too.
	/// <para>Uses ai0, relies on direction to be set properly (TargetClosest(true) for example)</para>
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <param name="target">The targeted player</param>
	/// <param name="visionSpeed">Amount added to velocity each tick when chasing a player.</param>
	/// <param name="speedFactor">Maximum length of the velocity times 2</param>
	public static void SpiderWallMovement(this NPC npc, Player target, float visionSpeed, float noVisionSpeed, float speedFactor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		Vector2 center = ((Entity)npc).Center;
		float desiredX = ((Entity)target).Center.X;
		float desiredY = ((Entity)target).Center.Y;
		desiredX = (int)(desiredX / 8f) * 8;
		desiredY = (int)(desiredY / 8f) * 8;
		center.X = (int)(center.X / 8f) * 8;
		center.Y = (int)(center.Y / 8f) * 8;
		desiredX -= center.X;
		desiredY -= center.Y;
		float length = (float)Math.Sqrt(desiredX * desiredX + desiredY * desiredY);
		if (length == 0f)
		{
			desiredX = ((Entity)npc).velocity.X;
			desiredY = ((Entity)npc).velocity.Y;
		}
		else
		{
			length = speedFactor / length;
			desiredX *= length;
			desiredY *= length;
		}
		if (target.dead)
		{
			desiredX = (float)((Entity)npc).direction * speedFactor / 2f;
			desiredY = (0f - speedFactor) / 2f;
		}
		npc.spriteDirection = -1;
		if (!Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
		{
			npc.ai[0] += 1f;
			if (npc.ai[0] > 0f)
			{
				((Entity)npc).velocity.Y += 0.023f;
			}
			else
			{
				((Entity)npc).velocity.Y -= 0.023f;
			}
			if (npc.ai[0] < -100f || npc.ai[0] > 100f)
			{
				((Entity)npc).velocity.X += 0.023f;
			}
			else
			{
				((Entity)npc).velocity.X -= 0.023f;
			}
			if (npc.ai[0] > 200f)
			{
				npc.ai[0] = -200f;
			}
			((Entity)npc).velocity.X += desiredX * noVisionSpeed;
			((Entity)npc).velocity.Y += desiredY * noVisionSpeed;
			npc.rotation = Utils.ToRotation(((Entity)npc).velocity);
			if (((Entity)npc).velocity.X > 1.5f)
			{
				((Entity)npc).velocity.X *= 0.9f;
			}
			if (((Entity)npc).velocity.X < -1.5f)
			{
				((Entity)npc).velocity.X *= 0.9f;
			}
			if (((Entity)npc).velocity.Y > 1.5f)
			{
				((Entity)npc).velocity.Y *= 0.9f;
			}
			if (((Entity)npc).velocity.Y < -1.5f)
			{
				((Entity)npc).velocity.Y *= 0.9f;
			}
			if (((Entity)npc).velocity.X > 3f)
			{
				((Entity)npc).velocity.X = 3f;
			}
			if (((Entity)npc).velocity.X < -3f)
			{
				((Entity)npc).velocity.X = -3f;
			}
			if (((Entity)npc).velocity.Y > 3f)
			{
				((Entity)npc).velocity.Y = 3f;
			}
			if (((Entity)npc).velocity.Y < -3f)
			{
				((Entity)npc).velocity.Y = -3f;
			}
		}
		else
		{
			if (((Entity)npc).velocity.X < desiredX)
			{
				((Entity)npc).velocity.X += visionSpeed;
				if (((Entity)npc).velocity.X < 0f && desiredX > 0f)
				{
					((Entity)npc).velocity.X += visionSpeed;
				}
			}
			else if (((Entity)npc).velocity.X > desiredX)
			{
				((Entity)npc).velocity.X -= visionSpeed;
				if (((Entity)npc).velocity.X > 0f && desiredX < 0f)
				{
					((Entity)npc).velocity.X -= visionSpeed;
				}
			}
			if (((Entity)npc).velocity.Y < desiredY)
			{
				((Entity)npc).velocity.Y += visionSpeed;
				if (((Entity)npc).velocity.Y < 0f && desiredY > 0f)
				{
					((Entity)npc).velocity.Y += visionSpeed;
				}
			}
			else if (((Entity)npc).velocity.Y > desiredY)
			{
				((Entity)npc).velocity.Y -= visionSpeed;
				if (((Entity)npc).velocity.Y > 0f && desiredY < 0f)
				{
					((Entity)npc).velocity.Y -= visionSpeed;
				}
			}
			npc.rotation = (float)Math.Atan2(desiredY, desiredX);
		}
		float bounceFactor = 0.5f;
		if (npc.collideX)
		{
			npc.netUpdate = true;
			((Entity)npc).velocity.X = ((Entity)npc).oldVelocity.X * (0f - bounceFactor);
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > 0f && ((Entity)npc).velocity.X < 2f)
			{
				((Entity)npc).velocity.X = 2f;
			}
			if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 0f && ((Entity)npc).velocity.X > -2f)
			{
				((Entity)npc).velocity.X = -2f;
			}
		}
		if (npc.collideY)
		{
			npc.netUpdate = true;
			((Entity)npc).velocity.Y = ((Entity)npc).oldVelocity.Y * (0f - bounceFactor);
			if (((Entity)npc).velocity.Y > 0f && ((Entity)npc).velocity.Y < 1.5f)
			{
				((Entity)npc).velocity.Y = 2f;
			}
			if (((Entity)npc).velocity.Y < 0f && ((Entity)npc).velocity.Y > -1.5f)
			{
				((Entity)npc).velocity.Y = -2f;
			}
		}
		if (((((Entity)npc).velocity.X > 0f && ((Entity)npc).oldVelocity.X < 0f) || (((Entity)npc).velocity.X < 0f && ((Entity)npc).oldVelocity.X > 0f) || (((Entity)npc).velocity.Y > 0f && ((Entity)npc).oldVelocity.Y < 0f) || (((Entity)npc).velocity.Y < 0f && ((Entity)npc).oldVelocity.Y > 0f)) && !npc.justHit)
		{
			npc.netUpdate = true;
		}
	}

	/// <summary>
	/// If the NPC is not attached to a wall and isWallBound is true, or if the NPC is attached to a wall and isWallBound is false, it transforms to newType and returns true, otherwise false.
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <param name="newType">The NPC type to transform to</param>
	/// <param name="isWallBound">If the NPC can only exist on a wall</param>
	public static bool TransformWall(this NPC npc, int newType, bool isWallBound)
	{
		if (Main.netMode != 1)
		{
			bool hasWall = npc.NPCCanStickToWalls();
			if ((isWallBound && !hasWall) || (!isWallBound && hasWall && ((Entity)npc).velocity.Y == 0f))
			{
				npc.Transform(newType);
				return true;
			}
		}
		return false;
	}

	public static void BatAI(NPC npc, int mimicType = 0, bool ignoreTerrain = false)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_157e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1590: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_150b: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1817: Unknown result type (might be due to invalid IL or missing references)
		//IL_1867: Unknown result type (might be due to invalid IL or missing references)
		//IL_186e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1760: Unknown result type (might be due to invalid IL or missing references)
		//IL_1772: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1943: Unknown result type (might be due to invalid IL or missing references)
		//IL_1955: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b43: Unknown result type (might be due to invalid IL or missing references)
		int type = ((mimicType > 0) ? mimicType : npc.type);
		npc.noGravity = true;
		if (npc.collideX)
		{
			((Entity)npc).velocity.X = ((Entity)npc).oldVelocity.X * -0.5f;
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > 0f && ((Entity)npc).velocity.X < 2f)
			{
				((Entity)npc).velocity.X = 2f;
			}
			if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 0f && ((Entity)npc).velocity.X > -2f)
			{
				((Entity)npc).velocity.X = -2f;
			}
		}
		if (npc.collideY)
		{
			((Entity)npc).velocity.Y = ((Entity)npc).oldVelocity.Y * -0.5f;
			if (((Entity)npc).velocity.Y > 0f && ((Entity)npc).velocity.Y < 1f)
			{
				((Entity)npc).velocity.Y = 1f;
			}
			if (((Entity)npc).velocity.Y < 0f && ((Entity)npc).velocity.Y > -1f)
			{
				((Entity)npc).velocity.Y = -1f;
			}
		}
		if (type == 226)
		{
			int num721 = 1;
			int num722 = 1;
			if (((Entity)npc).velocity.X < 0f)
			{
				num721 = -1;
			}
			if (((Entity)npc).velocity.Y < 0f)
			{
				num722 = -1;
			}
			npc.TargetClosest(true);
			if (!ignoreTerrain && !Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)Main.player[npc.target]).position, ((Entity)Main.player[npc.target]).width, ((Entity)Main.player[npc.target]).height))
			{
				((Entity)npc).direction = num721;
				npc.directionY = num722;
			}
		}
		else
		{
			npc.TargetClosest(true);
		}
		Player player = Main.player[npc.target];
		switch (type)
		{
		case 158:
			if ((double)((Entity)npc).position.Y < Main.worldSurface * 16.0 && Main.IsItDay() && !Main.eclipse)
			{
				npc.directionY = -1;
				((Entity)npc).direction = ((Entity)npc).direction * -1;
			}
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -7f)
			{
				((Entity)npc).velocity.X -= 0.2f;
				if (((Entity)npc).velocity.X > 4f)
				{
					((Entity)npc).velocity.X -= 0.1f;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X += 0.05f;
				}
				if (((Entity)npc).velocity.X < -7f)
				{
					((Entity)npc).velocity.X = -7f;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 7f)
			{
				((Entity)npc).velocity.X += 0.2f;
				if (((Entity)npc).velocity.X < -4f)
				{
					((Entity)npc).velocity.X += 0.1f;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X -= 0.05f;
				}
				if (((Entity)npc).velocity.X > 7f)
				{
					((Entity)npc).velocity.X = 7f;
				}
			}
			if (npc.directionY == -1 && ((Entity)npc).velocity.Y > -7f)
			{
				((Entity)npc).velocity.Y -= 0.2f;
				if (((Entity)npc).velocity.Y > 4f)
				{
					((Entity)npc).velocity.Y -= 0.1f;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y += 0.05f;
				}
				if (((Entity)npc).velocity.Y < -7f)
				{
					((Entity)npc).velocity.Y = -7f;
				}
			}
			else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < 7f)
			{
				((Entity)npc).velocity.Y += 0.2f;
				if (((Entity)npc).velocity.Y < -4f)
				{
					((Entity)npc).velocity.Y += 0.1f;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y -= 0.05f;
				}
				if (((Entity)npc).velocity.Y > 7f)
				{
					((Entity)npc).velocity.Y = 7f;
				}
			}
			break;
		case 226:
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
			{
				((Entity)npc).velocity.X -= 0.2f;
				if (((Entity)npc).velocity.X > 4f)
				{
					((Entity)npc).velocity.X -= 0.1f;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X += 0.05f;
				}
				if (((Entity)npc).velocity.X < -4f)
				{
					((Entity)npc).velocity.X = -4f;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
			{
				((Entity)npc).velocity.X += 0.2f;
				if (((Entity)npc).velocity.X < -4f)
				{
					((Entity)npc).velocity.X += 0.1f;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X -= 0.05f;
				}
				if (((Entity)npc).velocity.X > 4f)
				{
					((Entity)npc).velocity.X = 4f;
				}
			}
			if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -2.5)
			{
				((Entity)npc).velocity.Y -= 0.1f;
				if ((double)((Entity)npc).velocity.Y > 2.5)
				{
					((Entity)npc).velocity.Y -= 0.05f;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y += 0.03f;
				}
				if ((double)((Entity)npc).velocity.Y < -2.5)
				{
					((Entity)npc).velocity.Y = -2.5f;
				}
			}
			else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 2.5)
			{
				((Entity)npc).velocity.Y += 0.1f;
				if ((double)((Entity)npc).velocity.Y < -2.5)
				{
					((Entity)npc).velocity.Y += 0.05f;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y -= 0.03f;
				}
				if ((double)((Entity)npc).velocity.Y > 2.5)
				{
					((Entity)npc).velocity.Y = 2.5f;
				}
			}
			break;
		case 660:
		{
			float num723 = 0.1f;
			float num724 = 0.04f;
			float num725 = 4f;
			float num726 = 1.5f;
			if (type == 660)
			{
				num723 = 0.35f;
				num724 = 0.3f;
				num725 = 6f;
				num726 = 5f;
			}
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > 0f - num725)
			{
				((Entity)npc).velocity.X -= num723;
				if (((Entity)npc).velocity.X > num725)
				{
					((Entity)npc).velocity.X -= num723;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X += num723 * 0.5f;
				}
				if (((Entity)npc).velocity.X < 0f - num725)
				{
					((Entity)npc).velocity.X = 0f - num725;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < num725)
			{
				((Entity)npc).velocity.X += num723;
				if (((Entity)npc).velocity.X < 0f - num725)
				{
					((Entity)npc).velocity.X += num723;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X -= num723 * 0.5f;
				}
				if (((Entity)npc).velocity.X > num725)
				{
					((Entity)npc).velocity.X = num725;
				}
			}
			if (npc.directionY == -1 && ((Entity)npc).velocity.Y > 0f - num726)
			{
				((Entity)npc).velocity.Y -= num724;
				if (((Entity)npc).velocity.Y > num726)
				{
					((Entity)npc).velocity.Y -= num724;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y += num724 * 0.75f;
				}
				if (((Entity)npc).velocity.Y < 0f - num726)
				{
					((Entity)npc).velocity.Y = 0f - num726;
				}
			}
			else if (npc.directionY == 1 && ((Entity)npc).velocity.Y < num726)
			{
				((Entity)npc).velocity.Y += num724;
				if (((Entity)npc).velocity.Y < 0f - num726)
				{
					((Entity)npc).velocity.Y += num724;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y -= num724 * 0.75f;
				}
				if (((Entity)npc).velocity.Y > num726)
				{
					((Entity)npc).velocity.Y = num726;
				}
			}
			break;
		}
		default:
			if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
			{
				((Entity)npc).velocity.X -= 0.1f;
				if (((Entity)npc).velocity.X > 4f)
				{
					((Entity)npc).velocity.X -= 0.1f;
				}
				else if (((Entity)npc).velocity.X > 0f)
				{
					((Entity)npc).velocity.X += 0.05f;
				}
				if (((Entity)npc).velocity.X < -4f)
				{
					((Entity)npc).velocity.X = -4f;
				}
			}
			else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
			{
				((Entity)npc).velocity.X += 0.1f;
				if (((Entity)npc).velocity.X < -4f)
				{
					((Entity)npc).velocity.X += 0.1f;
				}
				else if (((Entity)npc).velocity.X < 0f)
				{
					((Entity)npc).velocity.X -= 0.05f;
				}
				if (((Entity)npc).velocity.X > 4f)
				{
					((Entity)npc).velocity.X = 4f;
				}
			}
			if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5)
			{
				((Entity)npc).velocity.Y -= 0.04f;
				if ((double)((Entity)npc).velocity.Y > 1.5)
				{
					((Entity)npc).velocity.Y -= 0.05f;
				}
				else if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y += 0.03f;
				}
				if ((double)((Entity)npc).velocity.Y < -1.5)
				{
					((Entity)npc).velocity.Y = -1.5f;
				}
			}
			else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5)
			{
				((Entity)npc).velocity.Y += 0.04f;
				if ((double)((Entity)npc).velocity.Y < -1.5)
				{
					((Entity)npc).velocity.Y += 0.05f;
				}
				else if (((Entity)npc).velocity.Y < 0f)
				{
					((Entity)npc).velocity.Y -= 0.03f;
				}
				if ((double)((Entity)npc).velocity.Y > 1.5)
				{
					((Entity)npc).velocity.Y = 1.5f;
				}
			}
			break;
		}
		if (type == 49 || type == 51 || type == 60 || type == 62 || type == 66 || type == 93 || type == 137 || type == 150 || type == 151 || type == 152 || type == 634)
		{
			if (((Entity)npc).wet)
			{
				if (((Entity)npc).velocity.Y > 0f)
				{
					((Entity)npc).velocity.Y *= 0.95f;
				}
				((Entity)npc).velocity.Y -= 0.5f;
				if (((Entity)npc).velocity.Y < -4f)
				{
					((Entity)npc).velocity.Y = -4f;
				}
				npc.TargetClosest(true);
			}
			if (type == 60)
			{
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
				{
					((Entity)npc).velocity.X -= 0.1f;
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X -= 0.07f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X += 0.03f;
					}
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X = -4f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
				{
					((Entity)npc).velocity.X += 0.1f;
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X += 0.07f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X -= 0.03f;
					}
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X = 4f;
					}
				}
				if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5)
				{
					((Entity)npc).velocity.Y -= 0.04f;
					if ((double)((Entity)npc).velocity.Y > 1.5)
					{
						((Entity)npc).velocity.Y -= 0.03f;
					}
					else if (((Entity)npc).velocity.Y > 0f)
					{
						((Entity)npc).velocity.Y += 0.02f;
					}
					if ((double)((Entity)npc).velocity.Y < -1.5)
					{
						((Entity)npc).velocity.Y = -1.5f;
					}
				}
				else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5)
				{
					((Entity)npc).velocity.Y += 0.04f;
					if ((double)((Entity)npc).velocity.Y < -1.5)
					{
						((Entity)npc).velocity.Y += 0.03f;
					}
					else if (((Entity)npc).velocity.Y < 0f)
					{
						((Entity)npc).velocity.Y -= 0.02f;
					}
					if ((double)((Entity)npc).velocity.Y > 1.5)
					{
						((Entity)npc).velocity.Y = 1.5f;
					}
				}
			}
			else
			{
				if (((Entity)npc).direction == -1 && ((Entity)npc).velocity.X > -4f)
				{
					((Entity)npc).velocity.X -= 0.1f;
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X -= 0.1f;
					}
					else if (((Entity)npc).velocity.X > 0f)
					{
						((Entity)npc).velocity.X += 0.05f;
					}
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X = -4f;
					}
				}
				else if (((Entity)npc).direction == 1 && ((Entity)npc).velocity.X < 4f)
				{
					((Entity)npc).velocity.X += 0.1f;
					if (((Entity)npc).velocity.X < -4f)
					{
						((Entity)npc).velocity.X += 0.1f;
					}
					else if (((Entity)npc).velocity.X < 0f)
					{
						((Entity)npc).velocity.X -= 0.05f;
					}
					if (((Entity)npc).velocity.X > 4f)
					{
						((Entity)npc).velocity.X = 4f;
					}
				}
				if (npc.directionY == -1 && (double)((Entity)npc).velocity.Y > -1.5)
				{
					((Entity)npc).velocity.Y -= 0.04f;
					if ((double)((Entity)npc).velocity.Y > 1.5)
					{
						((Entity)npc).velocity.Y -= 0.05f;
					}
					else if (((Entity)npc).velocity.Y > 0f)
					{
						((Entity)npc).velocity.Y += 0.03f;
					}
					if ((double)((Entity)npc).velocity.Y < -1.5)
					{
						((Entity)npc).velocity.Y = -1.5f;
					}
				}
				else if (npc.directionY == 1 && (double)((Entity)npc).velocity.Y < 1.5)
				{
					((Entity)npc).velocity.Y += 0.04f;
					if ((double)((Entity)npc).velocity.Y < -1.5)
					{
						((Entity)npc).velocity.Y += 0.05f;
					}
					else if (((Entity)npc).velocity.Y < 0f)
					{
						((Entity)npc).velocity.Y -= 0.03f;
					}
					if ((double)((Entity)npc).velocity.Y > 1.5)
					{
						((Entity)npc).velocity.Y = 1.5f;
					}
				}
			}
		}
		if (type == 48 && ((Entity)npc).wet)
		{
			if (((Entity)npc).velocity.Y > 0f)
			{
				((Entity)npc).velocity.Y *= 0.95f;
			}
			((Entity)npc).velocity.Y -= 0.5f;
			if (((Entity)npc).velocity.Y < -4f)
			{
				((Entity)npc).velocity.Y = -4f;
			}
			npc.TargetClosest(true);
		}
		if (type == 158 && Main.netMode != 1)
		{
			Vector2 vector179 = default(Vector2);
			((Vector2)(ref vector179))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
			float num727 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector179.X;
			float num729 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector179.Y;
			if ((float)Math.Sqrt(num727 * num727 + num729 * num729) < 200f && ((Entity)npc).position.Y + (float)((Entity)npc).height < ((Entity)player).position.Y + (float)((Entity)player).height && (ignoreTerrain || Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height)))
			{
				npc.Transform(159);
			}
		}
		npc.ai[1] += 1f;
		if (type == 158)
		{
			npc.ai[1] += 1f;
		}
		if (npc.ai[1] > 200f)
		{
			if (!((Entity)player).wet && (ignoreTerrain || Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height)))
			{
				npc.ai[1] = 0f;
			}
			float num732 = 0.2f;
			float num733 = 0.1f;
			float num734 = 4f;
			float num735 = 1.5f;
			if (type == 48 || type == 62 || type == 66)
			{
				num732 = 0.12f;
				num733 = 0.07f;
				num734 = 3f;
				num735 = 1.25f;
			}
			if (npc.ai[1] > 1000f)
			{
				npc.ai[1] = 0f;
			}
			npc.ai[2] += 1f;
			if (npc.ai[2] > 0f)
			{
				if (((Entity)npc).velocity.Y < num735)
				{
					((Entity)npc).velocity.Y += num733;
				}
			}
			else if (((Entity)npc).velocity.Y > 0f - num735)
			{
				((Entity)npc).velocity.Y -= num733;
			}
			if (npc.ai[2] < -150f || npc.ai[2] > 150f)
			{
				if (((Entity)npc).velocity.X < num734)
				{
					((Entity)npc).velocity.X += num732;
				}
			}
			else if (((Entity)npc).velocity.X > 0f - num734)
			{
				((Entity)npc).velocity.X -= num732;
			}
			if (npc.ai[2] > 300f)
			{
				npc.ai[2] = -300f;
			}
		}
		if (Main.netMode == 1)
		{
			return;
		}
		if (type == 48)
		{
			npc.ai[0] += 1f;
			if (npc.ai[0] == 30f || npc.ai[0] == 60f || npc.ai[0] == 90f)
			{
				if (ignoreTerrain || Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					Vector2 vector190 = default(Vector2);
					((Vector2)(ref vector190))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
					float num737 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector190.X + (float)Main.rand.Next(-100, 101);
					float num738 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector190.Y + (float)Main.rand.Next(-100, 101);
					float num739 = (float)Math.Sqrt(num737 * num737 + num738 * num738);
					num739 = 6f / num739;
					num737 *= num739;
					num738 *= num739;
					int num740 = 15;
					int num742 = 38;
					int num743 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector190.X, vector190.Y, num737, num738, num742, num740, 0f, Main.myPlayer, 0f, 0f, 0f);
					Main.projectile[num743].timeLeft = 300;
				}
			}
			else if (npc.ai[0] >= (float)(400 + Main.rand.Next(400)))
			{
				npc.ai[0] = 0f;
			}
		}
		if (type == 62 || type == 66)
		{
			npc.ai[0] += 1f;
			if (npc.ai[0] == 20f || npc.ai[0] == 40f || npc.ai[0] == 60f || npc.ai[0] == 80f)
			{
				if (ignoreTerrain || Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
				{
					Vector2 vector201 = default(Vector2);
					((Vector2)(ref vector201))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
					float num745 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector201.X + (float)Main.rand.Next(-100, 101);
					float num746 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector201.Y + (float)Main.rand.Next(-100, 101);
					float num747 = (float)Math.Sqrt(num745 * num745 + num746 * num746);
					num747 = 0.2f / num747;
					num745 *= num747;
					num746 *= num747;
					int num748 = 21;
					int num749 = 44;
					int num750 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector201.X, vector201.Y, num745, num746, num749, num748, 0f, Main.myPlayer, 0f, 0f, 0f);
					Main.projectile[num750].timeLeft = 300;
				}
			}
			else if (npc.ai[0] >= (float)(300 + Main.rand.Next(300)))
			{
				npc.ai[0] = 0f;
			}
		}
		if (type != 156)
		{
			return;
		}
		npc.ai[0] += 1f;
		if (npc.ai[0] == 20f || npc.ai[0] == 40f || npc.ai[0] == 60f || npc.ai[0] == 80f || npc.ai[0] == 100f)
		{
			if (ignoreTerrain || Collision.CanHit(((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
			{
				Vector2 vector212 = default(Vector2);
				((Vector2)(ref vector212))._002Ector(((Entity)npc).position.X + (float)((Entity)npc).width * 0.5f, ((Entity)npc).position.Y + (float)((Entity)npc).height * 0.5f);
				float num753 = ((Entity)player).position.X + (float)((Entity)player).width * 0.5f - vector212.X + (float)Main.rand.Next(-50, 51);
				float num754 = ((Entity)player).position.Y + (float)((Entity)player).height * 0.5f - vector212.Y + (float)Main.rand.Next(-50, 51);
				float num755 = (float)Math.Sqrt(num753 * num753 + num754 * num754);
				num755 = 0.2f / num755;
				num753 *= num755;
				num754 *= num755;
				int num756 = 80;
				int num757 = 115;
				vector212 += ((Entity)npc).velocity * 5f;
				int num758 = Projectile.NewProjectile(((Entity)npc).GetSource_FromThis((string)null), vector212.X + num753 * 100f, vector212.Y + num754 * 100f, num753, num754, num757, num756, 0f, Main.myPlayer, 0f, 0f, 0f);
				Main.projectile[num758].timeLeft = 300;
			}
		}
		else if (npc.ai[0] >= (float)(250 + Main.rand.Next(250)))
		{
			npc.ai[0] = 0f;
		}
	}

	/// <summary>
	/// Checks if this NPC is a vanilla or Thorium bosses' limb
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns>True if a boss limb</returns>
	public static bool IsBossLimb(this NPC npc)
	{
		switch (npc.type)
		{
		case 13:
		case 14:
		case 15:
		case 36:
		case 128:
		case 129:
		case 130:
		case 131:
		case 246:
		case 247:
		case 248:
		case 249:
		case 392:
		case 393:
		case 394:
		case 396:
		case 397:
		case 492:
			return true;
		default:
			if (ThoriumCacheHandler.BossLimbs.Contains(npc.type))
			{
				return true;
			}
			return false;
		}
	}

	/// <summary>
	/// Includes "pseudo-bosses" from vanilla, namely Dungeon Guardian, the three EoW segments, and anything in NPCID.Sets.TechnicallyABoss
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns>True if the NPC is a boss, or technically a boss</returns>
	public static bool IsBoss(this NPC npc)
	{
		return npc.IsBoss(new HashSet<int>());
	}

	private static bool IsBoss(this NPC npc, HashSet<int> visited)
	{
		visited.Add(((Entity)npc).whoAmI);
		int type = npc.type;
		if ((uint)(type - 13) <= 2u || type == 68)
		{
			return true;
		}
		if (npc.IsChild(out var parent) && ((Entity)parent).whoAmI != ((Entity)npc).whoAmI && !visited.Contains(((Entity)parent).whoAmI) && parent.IsBoss(visited))
		{
			return true;
		}
		if (!npc.boss)
		{
			return Sets.ShouldBeCountedAsBoss[type];
		}
		return true;
	}

	/// <summary>
	/// Checks if this NPC is a miniboss from vanilla or Thorium
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns>True if a miniboss</returns>
	public static bool IsMiniBoss(this NPC npc)
	{
		return npc.IsMiniBoss(new HashSet<int>());
	}

	private static bool IsMiniBoss(this NPC npc, HashSet<int> visited)
	{
		visited.Add(((Entity)npc).whoAmI);
		switch (npc.type)
		{
		case 87:
		case 216:
		case 243:
		case 290:
		case 315:
		case 325:
		case 327:
		case 344:
		case 345:
		case 346:
		case 395:
		case 463:
		case 471:
		case 473:
		case 474:
		case 475:
		case 476:
		case 477:
		case 491:
		case 541:
		case 551:
		case 564:
		case 565:
		case 576:
		case 577:
		case 618:
			return true;
		default:
		{
			if (npc.IsChild(out var parent) && ((Entity)parent).whoAmI != ((Entity)npc).whoAmI && !visited.Contains(((Entity)parent).whoAmI) && parent.IsMiniBoss(visited))
			{
				return true;
			}
			if (ThoriumCacheHandler.MiniBosses.Contains(npc.type))
			{
				return true;
			}
			return false;
		}
		}
	}

	/// <summary>
	/// Combination of <see cref="M:ThoriumMod.Utilities.NPCHelper.IsBoss(Terraria.NPC)" />, <see cref="M:ThoriumMod.Utilities.NPCHelper.IsBossLimb(Terraria.NPC)" />, and <see cref="M:ThoriumMod.Utilities.NPCHelper.IsMiniBoss(Terraria.NPC)" />.
	/// </summary>
	/// <param name="npc">The NPC</param>
	/// <returns><see langword="true" /> if this NPC is a boss or in any way related to a boss (but not a boss minion)</returns>
	public static bool IsBossOrRelated(this NPC npc)
	{
		if (!npc.IsBoss() && !npc.IsBossLimb())
		{
			return npc.IsMiniBoss();
		}
		return true;
	}
}
