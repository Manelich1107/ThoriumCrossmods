using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossBuriedChampion;

[LegacyName(new string[] { "TheBuriedWarrior2" })]
[AutoloadBossHead]
public class FallenChampion2 : ModNPC
{
	public int counter;

	public int flux;

	public bool shift;

	public bool sideRight;

	public int shifted;

	public int angry;

	public int attackState;

	public bool strike;

	public bool charge;

	public bool charging;

	public override void SetStaticDefaults()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 14;
		ThoriumCacheHandler.BossLimbs.Add(((ModNPC)this).NPC.type);
		Sets.CantTakeLunchMoney[((ModNPC)this).NPC.type] = true;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortAfterCriterion(ModContent.NPCType<BuriedChampion>()));
		Sets.ImmuneToAllBuffs[((ModNPC)this).NPC.type] = true;
		FallenChampion1.IsFallenChampion.Add(((ModNPC)this).NPC.type);
	}

	public override void SetDefaults()
	{
		FallenChampion1.SetCommonDefaults(((ModNPC)this).NPC);
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int associatedNPCType = ModContent.NPCType<BuriedChampion>();
		bestiaryEntry.UIInfoProvider = (IBestiaryUICollectionInfoProvider)new CommonEnemyUICollectionInfoProvider(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[associatedNPCType], true);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Marble });
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = default(BitsByte);
		((BitsByte)(ref flags))[0] = ((ModNPC)this).NPC.aiStyle == -1;
		((BitsByte)(ref flags))[1] = sideRight;
		((BitsByte)(ref flags))[2] = strike;
		((BitsByte)(ref flags))[3] = charge;
		((BitsByte)(ref flags))[4] = charging;
		writer.Write(BitsByte.op_Implicit(flags));
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BitsByte flags = BitsByte.op_Implicit(reader.ReadByte());
		((ModNPC)this).NPC.aiStyle = (((BitsByte)(ref flags))[0] ? (-1) : (-2));
		sideRight = ((BitsByte)(ref flags))[1];
		strike = ((BitsByte)(ref flags))[2];
		charge = ((BitsByte)(ref flags))[3];
		charging = ((BitsByte)(ref flags))[4];
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Color color = new Color(255, 255, 255, 100) * ((ModNPC)this).NPC.Opacity;
		if (((ModNPC)this).NPC.life < ((ModNPC)this).NPC.lifeMax)
		{
			color = new Color(255, 100, 100, 50) * ((ModNPC)this).NPC.Opacity * 1.5f;
		}
		return color;
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		return projectile.type == ModContent.ProjectileType<MagicalBurstReflectedPro>();
	}

	public override bool? CanBeHitByItem(Player player, Item item)
	{
		return false;
	}

	public override void FindFrame(int frameHeight)
	{
		if (strike)
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 14)
				{
					strike = false;
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		if (charge)
		{
			counter = 13;
		}
		if (attackState == 0 && !strike && !charge)
		{
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 4.0)
			{
				counter++;
				if (counter >= 4)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool CheckActive()
	{
		NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
		return false;
	}

	public override void AI()
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.aiStyle != -2)
		{
			NPCHelper.BatAI(((ModNPC)this).NPC, ((ModNPC)this).AIType);
			((ModNPC)this).NPC.friendlyRegen = 0;
		}
		((ModNPC)this).NPC.ai[0] += 1f;
		((ModNPC)this).NPC.ai[2] += 1f;
		((ModNPC)this).NPC.ai[3] += 1f;
		if (((ModNPC)this).NPC.aiStyle == -1)
		{
			((ModNPC)this).NPC.ai[1] -= 1f;
		}
		if (!NPC.npcsFoundForCheckActive[ModContent.NPCType<BuriedChampion>()])
		{
			((ModNPC)this).NPC.life = 0;
			((Entity)((ModNPC)this).NPC).active = false;
			return;
		}
		((ModNPC)this).NPC.TargetClosest(true);
		Player player = Main.player[((ModNPC)this).NPC.target];
		if (!((Entity)player).active || player.dead)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += 1f;
			if (((ModNPC)this).NPC.timeLeft > 10)
			{
				((ModNPC)this).NPC.timeLeft = 10;
				return;
			}
		}
		attackState = 0;
		if (((ModNPC)this).NPC.ai[3] == 110f)
		{
			counter = 12;
			strike = true;
		}
		if (((ModNPC)this).NPC.ai[3] >= 180f)
		{
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			if (!player.dead && Main.netMode != 1)
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null), ((Entity)((ModNPC)this).NPC).Center, new Vector2((float)Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X), 0f) * 9f, ModContent.ProjectileType<BuriedShock>(), 10, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
			((ModNPC)this).NPC.ai[3] = 0f;
		}
		if (((ModNPC)this).NPC.ai[2] >= 360f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			((ModNPC)this).NPC.ai[3] = 0f;
			charge = true;
			charging = true;
			for (int k = 0; k < 3; k++)
			{
				int num234 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position - ((Entity)((ModNPC)this).NPC).velocity, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, 0f - (float)((ModNPC)this).NPC.spriteDirection * 8f, 0f, 100, default(Color), 0.75f);
				Dust obj = Main.dust[num234];
				obj.velocity *= 0.2f;
				obj.noGravity = true;
			}
		}
		if (((ModNPC)this).NPC.ai[2] >= 420f)
		{
			((ModNPC)this).NPC.aiStyle = -2;
			sideRight = !sideRight;
			Vector2 destination = default(Vector2);
			((Vector2)(ref destination))._002Ector(((Entity)player).Center.X, ((Entity)player).Center.Y - 350f);
			((Entity)((ModNPC)this).NPC).velocity = ((Entity)((ModNPC)this).NPC).DirectionTo(destination) * 14f;
			((ModNPC)this).NPC.netUpdate = true;
			((ModNPC)this).NPC.ai[2] = 0f;
		}
		((ModNPC)this).NPC.spriteDirection = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		if (!shift)
		{
			flux += 2;
		}
		else
		{
			flux -= 2;
		}
		if (flux > 120 && !shift)
		{
			shift = true;
		}
		if (flux <= -60)
		{
			shift = false;
		}
		if (((Entity)player).position.Y < ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= ((((Entity)((ModNPC)this).NPC).velocity.Y > 0f) ? 0.8f : 0.07f);
		}
		if (((Entity)player).position.Y > ((Entity)((ModNPC)this).NPC).position.Y + 30f + (float)flux)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y += ((((Entity)((ModNPC)this).NPC).velocity.Y < 0f) ? 0.8f : 0.07f);
		}
		((Entity)((ModNPC)this).NPC).velocity.Y = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.Y, -14f, 14f);
		if (!charging)
		{
			((ModNPC)this).NPC.aiStyle = -1;
			charge = false;
			if (sideRight)
			{
				if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X + 375f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X + 475f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
				}
			}
			else
			{
				if (((Entity)player).position.X > ((Entity)((ModNPC)this).NPC).position.X - 375f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X += ((((Entity)((ModNPC)this).NPC).velocity.X < 0f) ? 0.3f : 0.07f);
				}
				if (((Entity)player).position.X < ((Entity)((ModNPC)this).NPC).position.X - 475f + (float)(flux / 2))
				{
					((Entity)((ModNPC)this).NPC).velocity.X -= ((((Entity)((ModNPC)this).NPC).velocity.X > 0f) ? 0.3f : 0.07f);
				}
			}
			((Entity)((ModNPC)this).NPC).velocity.X = MathHelper.Clamp(((Entity)((ModNPC)this).NPC).velocity.X, -14f, 14f);
		}
		else if (((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X - 250f || ((Entity)player).Center.X < ((Entity)((ModNPC)this).NPC).Center.X + 250f)
		{
			charging = false;
		}
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 50; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 173, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 113, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}
}
