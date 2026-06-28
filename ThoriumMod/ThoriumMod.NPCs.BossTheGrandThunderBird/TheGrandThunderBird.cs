using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.SharedBossLootHandler;
using ThoriumMod.Core.ItemDropRules;
using ThoriumMod.Items.BossTheGrandThunderBird;
using ThoriumMod.Items.MasterMode;
using ThoriumMod.Items.Placeable.Relics;
using ThoriumMod.Items.Sandstone;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;

namespace ThoriumMod.NPCs.BossTheGrandThunderBird;

[LegacyName(new string[] { "TheGrandThunderBirdv2" })]
[AutoloadBossHead]
public class TheGrandThunderBird : ModNPC
{
	public byte chargeDecide;

	public int value_frenzy;

	public List<int> value_attackOptions = new List<int> { 0, 1, 2 };

	public int frame;

	public const int Animation_Base = 0;

	public const int Animation_Screech = 1;

	public const int Animation_Stunned = 2;

	public const int Animation_Charging = 3;

	public const int Attack_LightningStrikes = 0;

	public const int Attack_Charge = 1;

	public const int Attack_Hatchling = 2;

	public const int Attack_SparkShot = 3;

	public int AnimationState
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[0];
		}
		set
		{
			((ModNPC)this).NPC.ai[0] = value;
		}
	}

	/// <summary>
	/// Handles the expert mode attack. During other phases, increments it by one from time to time.
	/// <para>Once reaching a threshold, it ignores any attack states and executes the attack.</para>
	/// <para>Set to 0 during non-expert mode</para>
	/// </summary>
	public float ChargeTimer
	{
		get
		{
			return ((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public float AttackStateTimer
	{
		get
		{
			return ((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public int AttackState
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[3];
		}
		set
		{
			((ModNPC)this).NPC.ai[3] = value;
		}
	}

	public bool Vulnerable
	{
		get
		{
			if (AnimationState != 2)
			{
				return AttackStateTimer < -90f;
			}
			return true;
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 9;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 8;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(0f, 18f);
		value.PortraitPositionYOverride = 6f;
		nPCBestiaryDrawOffset[type] = value;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		SharedBossLootSystem.ByType[((ModNPC)this).NPC.type] = new SharedBossLootProvider((bool bag) => new List<IItemDropRule>
		{
			ItemDropRule.Common(ModContent.ItemType<TheGrandThunderBirdMask>(), 7, 1, 1),
			ItemDropRule.Common(ModContent.ItemType<SandstoneIngot>(), 1, bag ? 22 : 16, bag ? 26 : 20),
			(IItemDropRule)(object)new MultipleFromRulesRule(1, 1, ItemDropRule.Common(ModContent.ItemType<ThunderTalon>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<TalonBurst>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<StormHatchlingStaff>(), 1, 1, 1), ItemDropRule.Common(ModContent.ItemType<Didgeridoo>(), 1, 1, 1))
		});
	}

	public override void SetDefaults()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 1500;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 6;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((Entity)((ModNPC)this).NPC).width = 90;
		((Entity)((ModNPC)this).NPC).height = 60;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1.2f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath31;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 50, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Grand_Thunder_Bird");
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)Biomes.Desert,
			(IBestiaryInfoElement)new SearchAliasInfoElement("gtb")
		});
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		if (Vulnerable)
		{
			return false;
		}
		return ((ModNPC)this).CanHitPlayer(target, ref cooldownSlot);
	}

	public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (AnimationState == 3 || AttackStateTimer < -90f)
		{
			spriteBatch.Draw(((ModType)this).Mod.Assets.Request<Texture2D>("Textures/Sword_Indicator", (AssetRequestMode)2).Value, ((Entity)((ModNPC)this).NPC).Center - screenPos, (Rectangle?)null, Color.White, 0f, new Vector2(13f, 90f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		drawColor = ((ModNPC)this).NPC.GetNPCColorTintedByBuffs(((ModNPC)this).NPC.GetAlpha(drawColor));
		if (AnimationState == 3 && AttackStateTimer > 300f)
		{
			Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector(90f, 350f);
			SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
			for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModNPC)this).NPC.oldPos[k] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
				Color color = drawColor * ((float)(((ModNPC)this).NPC.oldPos.Length - k) / (float)((ModNPC)this).NPC.oldPos.Length);
				spriteBatch.Draw(texture, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, color * 0.5f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
			}
		}
		return true;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		((ModNPC)this).NPC.damage = (int)((float)((ModNPC)this).NPC.damage * 0.75f);
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override void FindFrame(int frameHeight)
	{
		if (AnimationState == 1)
		{
			frame = 6;
		}
		else if (AnimationState == 2)
		{
			frame = 7;
		}
		else if (AnimationState == 3)
		{
			frame = 8;
		}
		else
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				frame++;
				if (frame >= 5)
				{
					frame = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = frame * frameHeight;
	}

	public override void ModifyHitByItem(Player player, Item item, ref HitModifiers modifiers)
	{
		IncreaseVulnerability(player, item, ref modifiers);
	}

	public void IncreaseVulnerability(Player player, Item item, ref HitModifiers modifiers, float? mult = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Vulnerable)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= mult ?? 4f;
		}
	}

	public override void OnHitByItem(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		TryStun(player, item, hit, damageDone);
	}

	public void TryStun(Player player, Item item, HitInfo hit, int damageDone)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (AnimationState == 3)
		{
			SoundEngine.PlaySound(ref SoundID.NPCHit28, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			int animation = 2;
			int attackTimer = -180;
			if (Main.netMode == 0)
			{
				AnimationState = animation;
				AttackStateTimer = attackTimer;
			}
			else if (Main.netMode == 1)
			{
				ThoriumNetHandler.SyncThunderBirdMeleeHitSend(((ModNPC)this).NPC, animation, attackTimer);
			}
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(chargeDecide);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		chargeDecide = reader.ReadByte();
	}

	public override void AI()
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_1000: Unknown result type (might be due to invalid IL or missing references)
		//IL_1040: Unknown result type (might be due to invalid IL or missing references)
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_109e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6b: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target == 255 || Main.player[((ModNPC)this).NPC.target].dead || !((Entity)Main.player[((ModNPC)this).NPC.target]).active)
		{
			((ModNPC)this).NPC.TargetClosest(true);
		}
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.04f;
			if (((ModNPC)this).NPC.timeLeft > 30)
			{
				((ModNPC)this).NPC.timeLeft = 30;
			}
			return;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		bool lessThan33 = (double)((ModNPC)this).NPC.life <= (double)((ModNPC)this).NPC.lifeMax * 0.33;
		int altitude = ((Main.expertMode && lessThan33) ? 225 : 265);
		((ModNPC)this).NPC.spriteDirection = ((((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X) ? 1 : (-1));
		Vector2 directionTowardsPlayer = ((Entity)((ModNPC)this).NPC).DirectionTo(((Entity)player).Center);
		if (lessThan33)
		{
			if (!value_attackOptions.Contains(3))
			{
				value_attackOptions.Add(3);
			}
		}
		else
		{
			value_attackOptions.Remove(3);
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66 && !lessThan33)
		{
			value_frenzy = 30;
		}
		if (lessThan33)
		{
			value_frenzy = 60;
		}
		if (AttackState != 1)
		{
			if (((Entity)player).Center.X + 850f < ((Entity)((ModNPC)this).NPC).Center.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? (-6f) : (-4f));
			}
			if (((Entity)player).Center.X - 850f > ((Entity)((ModNPC)this).NPC).Center.X)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 6f : 4f);
			}
		}
		if (!Main.expertMode)
		{
			ChargeTimer = 0f;
		}
		else if (ChargeTimer < 5f)
		{
			for (int l = 0; l < (int)ChargeTimer; l++)
			{
				int dust = Dust.NewDust(((Entity)((ModNPC)this).NPC).position - new Vector2(2f, 2f), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, ((Entity)((ModNPC)this).NPC).velocity.X * 0.1f, -5f, 125, default(Color), 1f);
				Main.dust[dust].noGravity = true;
				Dust obj = Main.dust[dust];
				obj.velocity *= 1f;
				Main.dust[dust].velocity.Y -= 0.25f;
			}
		}
		if (AnimationState == 2 && AttackStateTimer < -90f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			chargeDecide = 0;
			SetFrame(6);
		}
		else if (AnimationState == 2 && AttackStateTimer == -90f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = -10f;
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			chargeDecide = 0;
			DecideNewAttack(0);
		}
		else if ((AnimationState == 0 && AttackState != 1) || (AttackState == 1 && AttackStateTimer < 60f))
		{
			if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + (float)altitude)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.8f : 0.07f);
			}
			if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + (float)altitude)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.8f : 0.07f);
			}
			((ModNPC)this).NPC.rotation = ((Entity)((ModNPC)this).NPC).velocity.X * 0.05f;
			if (((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -4f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
				if (((Entity)((ModNPC)this).NPC).velocity.X > 4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.1f;
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.05f;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.X < -4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = -4f;
				}
			}
			else if (((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 4f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
				if (((Entity)((ModNPC)this).NPC).velocity.X < -4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + 0.1f;
				}
				else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - 0.05f;
				}
				if (((Entity)((ModNPC)this).NPC).velocity.X > 4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.X = 4f;
				}
			}
		}
		if (ChargeTimer < 5f)
		{
			if (AttackState == 0)
			{
				AttackStateTimer++;
				if (AttackStateTimer >= 60f)
				{
					if (((ModNPC)this).NPC.spriteDirection == 1)
					{
						((Entity)((ModNPC)this).NPC).velocity.X = 0.01f;
					}
					else
					{
						((Entity)((ModNPC)this).NPC).velocity.X = -0.01f;
					}
					((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
				}
				if (AttackStateTimer == 60f)
				{
					AnimationState = 1;
					SetFrame(5);
					if (!player.dead && Main.netMode != 1)
					{
						int zapType = ModContent.ProjectileType<GrandThunderBirdZap>();
						for (int i = 0; i < 8; i++)
						{
							Projectile.NewProjectile(source, ((Entity)player).Center.X + (float)Main.rand.Next(-200, 200), ((Entity)player).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 10f, zapType, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
						}
						Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 800f + (float)Main.rand.Next(-30, 30), 0f, 8f, zapType, 12, 0f, Main.myPlayer, 0f, 0f, 0f);
						float speedX = -0.05f * (float)Utils.ToDirectionInt(((Entity)((ModNPC)this).NPC).velocity.X > 0f);
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 34f, speedX, 0f, ModContent.ProjectileType<ThunderBirdScreech>(), 0, 0f, Main.myPlayer, ((ModNPC)this).NPC.rotation, 0f, 0f);
					}
				}
				if (AttackStateTimer >= 120f)
				{
					DecideNewAttack(0);
				}
			}
			else if (AttackState == 1)
			{
				((ModNPC)this).NPC.rotation = 0f;
				float speed = 5f;
				AttackStateTimer++;
				if (AttackStateTimer == 90f && chargeDecide == 0 && Main.netMode != 1)
				{
					chargeDecide = (byte)((((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).Center.X) ? 1u : 2u);
					((ModNPC)this).NPC.netUpdate = true;
				}
				if (AttackStateTimer > 120f && AttackStateTimer < 300f)
				{
					int dir = ((chargeDecide != 1) ? 1 : (-1));
					((Entity)((ModNPC)this).NPC).direction = dir;
					((ModNPC)this).NPC.spriteDirection = dir;
					Vector2 moveTo = ((Entity)player).Center + new Vector2((float)(-dir) * 400f, 0f);
					Vector2 move = moveTo - ((Entity)((ModNPC)this).NPC).Center;
					if (((Vector2)(ref move)).LengthSquared() > 400f)
					{
						((Entity)((ModNPC)this).NPC).velocity = Utils.SafeNormalize(move, Vector2.UnitX) * speed;
					}
					else
					{
						((Entity)((ModNPC)this).NPC).Center = moveTo;
					}
				}
				if (AttackStateTimer == 300f && Main.netMode != 2)
				{
					for (int k = 0; k < 20; k++)
					{
						int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
						Main.dust[dust2].noGravity = true;
					}
					for (int j = 0; j < 20; j++)
					{
						int dust3 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 88, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 3f);
						Main.dust[dust3].noGravity = true;
					}
				}
				if (AttackStateTimer > 300f)
				{
					int i2 = Dust.NewDust(new Vector2(((Entity)((ModNPC)this).NPC).position.X, ((Entity)((ModNPC)this).NPC).position.Y), ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 0f, 0f, 255, default(Color), 1.2f);
					Dust obj2 = Main.dust[i2];
					obj2.velocity *= 0.2f;
					obj2.noGravity = true;
					AnimationState = 3;
					((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
					SetFrame(7);
					int dir2 = ((chargeDecide != 1) ? 1 : (-1));
					((Entity)((ModNPC)this).NPC).direction = dir2;
					((ModNPC)this).NPC.spriteDirection = dir2;
					((Entity)((ModNPC)this).NPC).velocity.X = (float)dir2 * 14f;
				}
				if (!(AttackStateTimer > 390f))
				{
					return;
				}
				if (Main.netMode != 2)
				{
					for (int m = 0; m < 20; m++)
					{
						int dust4 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 57, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
						Main.dust[dust4].noGravity = true;
					}
					for (int n = 0; n < 20; n++)
					{
						int dust5 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 88, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 3f);
						Main.dust[dust5].noGravity = true;
					}
				}
				chargeDecide = 0;
				DecideNewAttack(0);
			}
			else if (AttackState == 2)
			{
				AttackStateTimer++;
				if (AttackStateTimer > 180f)
				{
					DecideNewAttack(0);
				}
				else if (AttackStateTimer >= 60f && AttackStateTimer % 60f == 0f && Main.netMode != 1)
				{
					float heartHatchling = ((AttackStateTimer == 180f) ? 1f : 0f);
					NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, ModContent.NPCType<StormHatchling>(), 0, heartHatchling, 0f, 0f, 0f, 255);
				}
			}
			else
			{
				if (AttackState != 3)
				{
					return;
				}
				AttackStateTimer++;
				if (AttackStateTimer == 10f && Main.netMode != 2)
				{
					for (int num = 0; num < 15; num++)
					{
						int dust6 = Dust.NewDust(((Entity)((ModNPC)this).NPC).Center, 30, 30, 57, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 0, default(Color), 2f);
						Main.dust[dust6].noGravity = true;
					}
				}
				if (AttackStateTimer >= 30f && AttackStateTimer % 15f == 0f)
				{
					if (Main.netMode != 1)
					{
						Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 30f, directionTowardsPlayer.X * 10f, directionTowardsPlayer.Y * 10f, ModContent.ProjectileType<GrandThunderBirdZap>(), 15, 0f, Main.myPlayer, 1f, 0f, 0f);
					}
					if (AttackStateTimer == 60f)
					{
						DecideNewAttack(0);
					}
				}
			}
			return;
		}
		AttackStateTimer = -60f;
		ChargeTimer++;
		if (ChargeTimer == 6f)
		{
			for (int num2 = 0; num2 < 20; num2++)
			{
				int dust7 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)Main.rand.Next(-8, 8), (float)Main.rand.Next(-8, 8), 255, default(Color), 3f);
				Main.dust[dust7].noGravity = true;
			}
			if (Main.netMode != 1)
			{
				OrbitingDustPro.Spawn(new AttachedEntityEntitySource_Parent((Entity)(object)((ModNPC)this).NPC, (Entity)(object)player), ModContent.ProjectileType<GrandLightingEffect1>());
			}
			SoundEngine.PlaySound(ref ThoriumSounds.ThunderFullPower, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		}
		if (!player.dead && ChargeTimer % 30f == 0f && Main.netMode != 1)
		{
			Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 100f, 0f, 0f, ModContent.ProjectileType<GrandThunderBirdCloud>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		if (ChargeTimer > 360f)
		{
			ChargeTimer = 0f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			if (Main.netMode != 1)
			{
				Projectile.NewProjectile(source, ((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y, 0.1f * (float)hit.HitDirection, 0f, ModContent.ProjectileType<TheGrandThunderBirdEnd>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1f);
			}
			for (int i = 0; i < 2; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, 2.5f * (float)hit.HitDirection, -2.5f, 125, default(Color), 1.75f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 87, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 1.25f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 0f, -2.5f, 100, default(Color), 2f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 15, (float)hit.HitDirection, -1f, 125, default(Color), 0.75f);
			}
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		SharedBossLootSystem.AggregateRulesFromBoss(((ModNPC)this).NPC.type, (IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<TheGrandThunderBirdTrophy>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)notExpertRule);
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.BossBag(ModContent.ItemType<TheGrandThunderBirdTreasureBag>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<TheGrandThunderBirdRelic>()));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.MasterModeDropOnAllPlayers(ModContent.ItemType<StormCloud>(), 4));
	}

	public override void OnKill()
	{
		NPC.SetEventFlagCleared(ref ThoriumWorld.downedTheGrandThunderBird, -1);
	}

	/// <summary>
	/// Sets a new frame for the animation, resets the frame counter
	/// </summary>
	private void SetFrame(int frame)
	{
		this.frame = frame;
		((ModNPC)this).NPC.frameCounter = 0.0;
	}

	/// <summary>
	/// Sets a new frame for the animation, resets the frame counter, resets AnimationState and AttackStateTimer, increments ChargeTimer, checks for a new target, then decides a new attack state, excluding blacklist
	/// </summary>
	/// <param name="frame">New frame for the animation, resets the frame counter</param>
	/// <param name="attackStatesToIgnore">Attack states that will be removed from the options. If none specified, blacklists the current state</param>
	private void DecideNewAttack(int frame, params int[] attackStatesToIgnore)
	{
		SetFrame(frame);
		AnimationState = 0;
		AttackStateTimer = -90 + value_frenzy;
		ChargeTimer++;
		((ModNPC)this).NPC.TargetClosest(true);
		if (Main.netMode != 1)
		{
			List<int> validStatesToSwitchTo = new List<int>(value_attackOptions);
			if (attackStatesToIgnore.Length == 0)
			{
				attackStatesToIgnore = new int[1] { AttackState };
			}
			int[] array = attackStatesToIgnore;
			foreach (int state in array)
			{
				validStatesToSwitchTo.Remove(state);
			}
			if (validStatesToSwitchTo.Count == 0)
			{
				validStatesToSwitchTo.Add(0);
			}
			AttackState = Utils.Next<int>(Main.rand, (IList<int>)validStatesToSwitchTo);
			((ModNPC)this).NPC.netUpdate = true;
		}
	}
}
