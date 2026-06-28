using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Bestiary.BackgroundProviders;
using ThoriumMod.Bestiary.Sorting;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

[AutoloadBossHead]
public class Omnicide : PrimordialBase
{
	public bool phase2;

	public bool phase3;

	public Vector2 flareLocation = Vector2.Zero;

	public int afterImage;

	public override Vector2 LockedToPlayerLocationRelative => new Vector2(-350f, 250f);

	protected override PhaseChangeData InitPhaseChangeData()
	{
		return new PhaseChangeData(75, 75, 2f, 163, 75, 4f, 0.08f, 0.25f, 0.75f);
	}

	protected override int InitSecondType()
	{
		return ModContent.NPCType<SlagFury>();
	}

	protected override int InitThirdType()
	{
		return ModContent.NPCType<Aquaius>();
	}

	protected override int InitMaskType()
	{
		return ModContent.ItemType<OmniMask>();
	}

	public override void SetStaticDefaults()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		base.SetStaticDefaults();
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 7;
		Sets.TrailCacheLength[((ModNPC)this).NPC.type] = 5;
		Sets.TrailingMode[((ModNPC)this).NPC.type] = 0;
		Sets.BossBestiaryPriority.Add(((ModNPC)this).NPC.type);
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Position = new Vector2(4f, -2f);
		value.PortraitPositionYOverride = -16f;
		value.Velocity = 0.5f;
		value.Direction = -1;
		value.Scale = 1f;
		nPCBestiaryDrawOffset[type] = value;
		BestiarySortingSystem.SetCriterion(((ModNPC)this).NPC.type, new SortBeforeCriterion(ModContent.NPCType<DreamEater>()));
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		bestiaryEntry.SetNameOverride((ModNPC)(object)this);
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[2]
		{
			(IBestiaryInfoElement)new SearchAliasInfoElement("primordials"),
			BackgroundProviderBase<DreamBackgroundProvider>.Instance
		});
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModNPC)this).NPC.damage = 125;
		((ModNPC)this).NPC.defense = 40;
		((Entity)((ModNPC)this).NPC).height = 86;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (afterImage > 0)
		{
			Texture2D texture = TextureAssets.Npc[((ModNPC)this).NPC.type].Value;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector(34f, 32f);
			SpriteEffects effects = (SpriteEffects)(((ModNPC)this).NPC.spriteDirection >= 0);
			for (int k = 0; k < ((ModNPC)this).NPC.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModNPC)this).NPC.oldPos[k] - screenPos + drawOrigin + new Vector2(0f, ((ModNPC)this).NPC.gfxOffY);
				Color color = ((ModNPC)this).NPC.GetAlpha(new Color(255, 255, 255, 150) * 0.25f) * ((float)(((ModNPC)this).NPC.oldPos.Length - k) / (float)((ModNPC)this).NPC.oldPos.Length);
				spriteBatch.Draw(texture, drawPos, (Rectangle?)((ModNPC)this).NPC.frame, color * 0.25f, ((ModNPC)this).NPC.rotation, drawOrigin, ((ModNPC)this).NPC.scale, effects, 0f);
			}
		}
		return true;
	}

	public override void OnHitPlayer(Player target, HurtInfo hurtInfo)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		target.AddBuff(39, 300, false, false);
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 15; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
			Dust obj = Dust.NewDustDirect(((Entity)target).Center + offset, 1, 1, 163, 0f, 0f, 0, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}

	public override void SafeAI_NotActive(Player player)
	{
		base.Animation = 0;
		afterImage = 0;
	}

	public override void SafeAI_Active(Player player)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2f: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 2))
		{
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 75, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), dustScale)].noGravity = true;
			Main.dust[Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 163, ((Entity)((ModNPC)this).NPC).velocity.X, ((Entity)((ModNPC)this).NPC).velocity.Y, 0, default(Color), dustScale * 0.75f)].noGravity = true;
		}
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_FromAI((string)null);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && ((Entity)target).DistanceSQ(((Entity)player).Center) < 2250000f)
			{
				player.AddBuff(145, 60, true, false);
			}
		}
		if (afterImage > 0)
		{
			afterImage--;
		}
		else
		{
			base.Animation = 0;
		}
		if ((double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.66)
		{
			followIntensity = 1.15f;
			base.AttackTimer++;
			if (base.AttackTimer > 60)
			{
				followIntensity = 6f;
				SoundEngine.PlaySound(ref SoundID.Item34, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				base.AttackTimer = 0;
				base.Animation = 2;
				afterImage = 20;
			}
		}
		if ((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.66 && (double)((ModNPC)this).NPC.life > (double)((ModNPC)this).NPC.lifeMax * 0.33)
		{
			followIntensity = 1.4f;
			if (!phase2)
			{
				phasing = true;
				phase2 = true;
			}
			base.AttackTimer++;
			if (base.AttackTimer % 60 == 0 && base.AttackTimer < 240)
			{
				followIntensity = 6f;
				SoundEngine.PlaySound(ref SoundID.Item34, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				base.Animation = 2;
				afterImage = 20;
			}
			if (base.AttackTimer == 240)
			{
				followIntensity = 0f;
				SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
				flareLocation = ((Entity)player).Center;
				if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
				{
					Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, 5f, 0f, ModContent.ProjectileType<DeathRaySpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
					Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, -5f, 0f, ModContent.ProjectileType<DeathRaySpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				}
			}
			if (base.AttackTimer > 240)
			{
				base.Animation = 1;
				followIntensity = 0f;
				Vector2 offset = default(Vector2);
				for (int i = 0; i < 2; i++)
				{
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
					Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset, 1, 1, 163, 0f, 0f, 0, default(Color), 2.5f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.05f;
				}
				if (base.AttackTimer >= 300)
				{
					Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(20f));
					for (int j = 0; j < 25; j++)
					{
						Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 163, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 2f).noGravity = true;
					}
					for (int l = 0; l < 25; l++)
					{
						Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 75, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 1.25f).noGravity = true;
					}
					SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
					if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
					{
						Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, 5f, 0f, ModContent.ProjectileType<DeathRaySpawn>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
						Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, -5f, 0f, ModContent.ProjectileType<DeathRaySpawn>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
					}
					flareLocation = Vector2.Zero;
					base.Animation = 0;
					base.AttackTimer = 0;
				}
			}
		}
		if (!((double)((ModNPC)this).NPC.life < (double)((ModNPC)this).NPC.lifeMax * 0.33))
		{
			return;
		}
		followIntensity = 1.75f;
		if (!phase3)
		{
			phasing = true;
			phase3 = true;
		}
		base.AttackTimer++;
		if (base.AttackTimer % 60 == 0 && base.AttackTimer < 420)
		{
			followIntensity = 6f;
			SoundEngine.PlaySound(ref SoundID.Item34, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			base.Animation = 2;
			afterImage = 20;
		}
		if (base.AttackTimer == 420)
		{
			SoundEngine.PlaySound(ref SoundID.Item119, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			flareLocation = ((Entity)player).Center;
			if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, 5f, 0f, ModContent.ProjectileType<DeathRaySpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 1000f, -5f, 0f, ModContent.ProjectileType<DeathRaySpawn2>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		if (base.AttackTimer <= 420)
		{
			return;
		}
		base.Animation = 1;
		followIntensity = 0f;
		Vector2 offset2 = default(Vector2);
		for (int m = 0; m < 2; m++)
		{
			((Vector2)(ref offset2))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
			Dust obj2 = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset2, 1, 1, 163, 0f, 0f, 0, default(Color), 2.5f);
			obj2.noGravity = true;
			obj2.velocity = -offset2 * 0.05f;
		}
		if (base.AttackTimer < 480)
		{
			return;
		}
		Rectangle dustRect2 = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(20f));
		for (int n = 0; n < 25; n++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect2), dustRect2.Width, dustRect2.Height, 163, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 2f).noGravity = true;
		}
		for (int num = 0; num < 25; num++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect2), dustRect2.Width, dustRect2.Height, 75, Utils.NextFloat(Main.rand, -12f, 12f), Utils.NextFloat(Main.rand, -12f, 12f), 0, default(Color), 1.25f).noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
		{
			Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, 5f, 0f, ModContent.ProjectileType<DeathRaySpawn>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
			Projectile.NewProjectile(source, flareLocation.X, flareLocation.Y - 1000f, -5f, 0f, ModContent.ProjectileType<DeathRaySpawn>(), 35, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		flareLocation = Vector2.Zero;
		((ModNPC)this).NPC.netUpdate = true;
		bool counterClockWise = Utils.NextBool(Main.rand);
		if (Main.netMode != 1 && ((Entity)player).DistanceSQ(((Entity)((ModNPC)this).NPC).Center) < 56250000f)
		{
			int deathCircleType = ModContent.ProjectileType<DeathCircle>();
			for (int num2 = 0; num2 < 9; num2++)
			{
				Projectile.NewProjectile((IEntitySource)(object)new OmnicideDeathCircleEntitySource((Entity)(object)((ModNPC)this).NPC, (Entity)(object)player, counterClockWise, num2 - 1), ((Entity)player).Center, Vector2.Zero, deathCircleType, 0, 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
		SoundEngine.PlaySound(ref SoundID.Item88, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		base.Animation = 0;
		base.AttackTimer = 0;
	}

	public override void ModifyMovement(ref float trailLimit, ref float slowApproach1, ref float slowApproach2, ref float slowApproach3)
	{
		trailLimit = 5f;
		slowApproach1 = 0.4f;
		slowApproach2 = 0.25f;
		slowApproach3 = 0.1f;
	}

	public override void SafeHitEffect(HitInfo hit)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 32; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 75, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2f);
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 74, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 2f);
			}
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 63, (float)hit.HitDirection, -1f, 0, default(Color), 1f);
			}
		}
	}

	public override void SafeAI_ChargingUp(Player player)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-200, 201), (float)Main.rand.Next(-200, 201));
			Dust obj = Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).Center + offset, 1, 1, 163, 0f, 0f, 0, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}

	public override void OnChargedUp()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 75, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 255, default(Color), 3f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 163, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 125, default(Color), 2.5f).noGravity = true;
		}
	}

	public override void OnActivate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
		for (int k = 0; k < 25; k++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 75, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 75, default(Color), 2f).noGravity = true;
		}
		for (int i = 0; i < 25; i++)
		{
			Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, 163, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), 75, default(Color), 4f).noGravity = true;
		}
		SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
	}

	public override void TelegraphActivation()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 5; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-150, 151), (float)Main.rand.Next(-150, 151));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y) + offset, 1, 1, 163, 0f, 0f, 0, default(Color), 1.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}

	public override void OnDeactivate()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offset = default(Vector2);
		for (int k = 0; k < 10; k++)
		{
			((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-100, 101), (float)Main.rand.Next(-100, 101));
			Dust obj = Dust.NewDustDirect(new Vector2(((Entity)((ModNPC)this).NPC).Center.X, ((Entity)((ModNPC)this).NPC).Center.Y - 20f) + offset, 1, 1, 163, 0f, 0f, 0, default(Color), 2.5f);
			obj.noGravity = true;
			obj.velocity = -offset * 0.05f;
		}
	}
}
