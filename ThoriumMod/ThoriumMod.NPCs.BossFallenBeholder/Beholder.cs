using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.CollectionInfoProviders;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossFallenBeholder;

[LegacyName(new string[] { "EnemyBeholder" })]
public class Beholder : ModNPC
{
	public override void SetStaticDefaults()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = Main.npcFrameCount[252];
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 0.25f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<FallenBeholder>()));
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Sets.DontDoHardmodeScaling[((ModNPC)this).NPC.type] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][31] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][24] = true;
		Sets.SpecificDebuffImmunity[((ModNPC)this).NPC.type][153] = true;
	}

	public override void SetDefaults()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 120;
		((ModNPC)this).NPC.damage = 40;
		((ModNPC)this).NPC.defense = 10;
		((ModNPC)this).NPC.knockBackResist = 0.8f;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 40;
		((Entity)((ModNPC)this).NPC).height = 36;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.scale = 1f;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).AnimationType = 252;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)(object)new AnyBeholderCollectionInfoProvider();
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier);
	}

	public override bool? CanFallThroughPlatforms()
	{
		return true;
	}

	public override void AI()
	{
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 140f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.6f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 140f)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.6f : 0.07f);
		}
		((ModNPC)this).NPC.ai[2] += 1f;
		if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X > -8f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X -= 0.1f;
		}
		if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X && ((Entity)((ModNPC)this).NPC).velocity.X < 8f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X += 0.1f;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 200f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y > -4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y -= 0.4f;
				}
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.Y -= 0.8f;
			}
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 200f)
		{
			if (((Entity)((ModNPC)this).NPC).velocity.Y > 0f)
			{
				if (((Entity)((ModNPC)this).NPC).velocity.Y < 4f)
				{
					((Entity)((ModNPC)this).NPC).velocity.Y += 0.4f;
				}
			}
			else
			{
				((Entity)((ModNPC)this).NPC).velocity.Y += 0.6f;
			}
		}
		if (!player.dead && ((ModNPC)this).NPC.ai[2] >= 0f && Collision.CanHit(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, ((Entity)player).position, ((Entity)player).width, ((Entity)player).height))
		{
			SoundEngine.PlaySound(ref SoundID.Item12, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (Main.netMode != 1)
			{
				IEntitySource source_FromAI = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
				Vector2 pos = ((Entity)((ModNPC)this).NPC).Center;
				Vector2 directionTo = ((Entity)player).DirectionFrom(pos);
				Projectile.NewProjectile(source_FromAI, pos, directionTo * 4f, ModContent.ProjectileType<BeholderBeam>(), 15, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[2] = -180f;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 4; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 90, 0f, -3f, 0, default(Color), 1.2f);
			}
			for (int i = 0; i < 6; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, 0f, -3f, 0, default(Color), 1.2f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 65, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}
}
