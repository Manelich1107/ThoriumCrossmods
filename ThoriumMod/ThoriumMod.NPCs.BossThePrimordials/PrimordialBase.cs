using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.ItemDropRules.DropConditions;
using ThoriumMod.Items.BossThePrimordials;
using ThoriumMod.Items.BossThePrimordials.Aqua;
using ThoriumMod.Items.BossThePrimordials.Omni;
using ThoriumMod.Items.BossThePrimordials.Slag;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs.BossThePrimordials;

public abstract class PrimordialBase : ModNPC
{
	public record struct PhaseChangeData(int DustType1, int DustAlpha1, float DustScale1, int DustType2, int DustAlpha2, float DustScale2, float NPCScaleIncreaseMult, float NPCDefenseIncreaseMult, float DustScaleAdd);

	public const int CombatRangeSQ = 2250000;

	public const int Animation_Default = 0;

	public const int Animation_Attack1 = 1;

	public const int Animation_Attack2 = 2;

	public const int AttackTimer_Default = 0;

	public const int AttackTimer_Reset = -60;

	public const int StateTimer_ChargeUp = 300;

	public const int StateTimer_Reset = 301;

	public const int StateTimer_Switch = 1200;

	public const int StateTimer_PreSwitch = 1080;

	public const int State_NotActive = 0;

	public const int State_TelegraphActivation = 1;

	public const int State_AboutToActivate = 2;

	public const int State_Active = 3;

	public bool phasing;

	public bool proceed;

	public float followIntensity = 1f;

	public float alphaValue;

	public int counter;

	public float dustScale = 1f;

	public int damageTotalTimer;

	public int damageTotal;

	public int enrageReduction;

	private bool phaseChangeDataInitialized;

	private PhaseChangeData phaseChangeData;

	private bool secondTypeInitialized;

	private int secondType;

	private bool thirdTypeInitialized;

	private int thirdType;

	private bool maskTypeInitialized;

	private int maskType;

	public int Animation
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

	public int AttackTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[1];
		}
		set
		{
			((ModNPC)this).NPC.ai[1] = value;
		}
	}

	public int StateTimer
	{
		get
		{
			return (int)((ModNPC)this).NPC.ai[2];
		}
		set
		{
			((ModNPC)this).NPC.ai[2] = value;
		}
	}

	public int State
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

	public abstract Vector2 LockedToPlayerLocationRelative { get; }

	public int SecondType
	{
		get
		{
			if (!secondTypeInitialized)
			{
				secondTypeInitialized = true;
				secondType = InitSecondType();
			}
			return secondType;
		}
	}

	public int ThirdType
	{
		get
		{
			if (!thirdTypeInitialized)
			{
				thirdTypeInitialized = true;
				thirdType = InitThirdType();
			}
			return thirdType;
		}
	}

	public int MaskType
	{
		get
		{
			if (!maskTypeInitialized)
			{
				maskTypeInitialized = true;
				maskType = InitMaskType();
			}
			return maskType;
		}
	}

	protected abstract PhaseChangeData InitPhaseChangeData();

	public PhaseChangeData GetPhaseChangeData()
	{
		if (!phaseChangeDataInitialized)
		{
			phaseChangeDataInitialized = true;
			phaseChangeData = InitPhaseChangeData();
		}
		return phaseChangeData;
	}

	protected abstract int InitSecondType();

	protected abstract int InitThirdType();

	protected abstract int InitMaskType();

	public override void SetStaticDefaults()
	{
		Sets.MPAllowedEnemies[((ModNPC)this).NPC.type] = true;
		Sets.ImmuneToRegularBuffs[((ModNPC)this).NPC.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.lifeMax = 120000;
		((ModNPC)this).NPC.damage = 60;
		((ModNPC)this).NPC.defense = 30;
		((ModNPC)this).NPC.knockBackResist = 0f;
		((ModNPC)this).NPC.noTileCollide = true;
		((ModNPC)this).NPC.lavaImmune = true;
		((Entity)((ModNPC)this).NPC).width = 98;
		((Entity)((ModNPC)this).NPC).height = 98;
		((ModNPC)this).NPC.boss = true;
		((ModNPC)this).NPC.noGravity = true;
		((ModNPC)this).NPC.aiStyle = -1;
		((ModNPC)this).NPC.scale = 1.5f;
		((ModNPC)this).NPC.HitSound = ThoriumSounds.BeholderHit;
		((ModNPC)this).NPC.DeathSound = ThoriumSounds.BeholderKill;
		((ModNPC)this).NPC.npcSlots = 20f;
		((ModNPC)this).NPC.value = Item.buyPrice(2, 0, 0, 0);
		((ModNPC)this).Music = MusicLoader.GetMusicSlot(((ModType)this).Mod, "Sounds/Music/Worlds_End");
	}

	public override void FindFrame(int frameHeight)
	{
		((ModNPC)this).NPC.spriteDirection = ((Entity)((ModNPC)this).NPC).direction;
		if (Animation == 1)
		{
			counter = 5;
		}
		else if (Animation == 2)
		{
			counter = 6;
		}
		else
		{
			NPC nPC = ((ModNPC)this).NPC;
			nPC.frameCounter += 1.0;
			if (((ModNPC)this).NPC.frameCounter > 6.0)
			{
				counter++;
				if (counter >= 5)
				{
					counter = 0;
				}
				((ModNPC)this).NPC.frameCounter = 0.0;
			}
		}
		((ModNPC)this).NPC.frame.Y = counter * frameHeight;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		scale = 1.35f;
		return null;
	}

	public override Color? GetAlpha(Color drawColor)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		return ((ModNPC)this).NPC.IsABestiaryIconDummy ? (new Color(255, 255, 255, 150) * 1f) : (new Color(255, 255, 255, 150) * alphaValue);
	}

	public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
	{
		float amplifier = 0.7f;
		((ModNPC)this).NPC.lifeMax = (int)((float)((ModNPC)this).NPC.lifeMax * amplifier * balance * bossAdjustment);
	}

	public override bool CheckActive()
	{
		Player player = Main.player[((ModNPC)this).NPC.target];
		int num;
		if (((Entity)player).active)
		{
			num = (player.dead ? 1 : 0);
			if (num == 0)
			{
				NPCHelper.CountTowardsNPCSlots(((ModNPC)this).NPC);
			}
		}
		else
		{
			num = 1;
		}
		return (byte)num != 0;
	}

	public override void BossLoot(ref int potionType)
	{
		potionType = 3544;
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		return State == 3;
	}

	public override void ModifyHitByProjectile(Projectile projectile, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.type == 642)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 0.75f;
		}
		if (projectile.type == 933)
		{
			ref StatModifier finalDamage2 = ref modifiers.FinalDamage;
			finalDamage2 *= 0.5f;
		}
		if (enrageReduction > 0)
		{
			ref StatModifier finalDamage3 = ref modifiers.FinalDamage;
			finalDamage3 *= 1f / (1f + 0.083f * (float)enrageReduction);
		}
	}

	public override void ModifyHitByItem(Player player, Item item, ref HitModifiers modifiers)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (enrageReduction > 0)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 1f / (1f + 0.083f * (float)enrageReduction);
		}
	}

	public sealed override void HitEffect(HitInfo hit)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		damageTotal += ((HitInfo)(ref hit)).Damage;
		SafeHitEffect(hit);
	}

	public virtual void SafeHitEffect(HitInfo hit)
	{
	}

	/// <summary>
	/// If you need to change the data dynamically for some reason.
	/// </summary>
	/// <param name="phaseChangeData">The data to change</param>
	public virtual void OnPhaseChange(ref PhaseChangeData phaseChangeData)
	{
	}

	/// <summary>
	/// Runs whenever the primordial is about to go active. Runs after active targeting is done.
	/// </summary>
	public virtual void OnActivate()
	{
	}

	/// <summary>
	/// Used for telegraphing the primordial switch for a duration before that. Runs only for the primordial that is about to switch in
	/// </summary>
	public virtual void TelegraphActivation()
	{
	}

	/// <summary>
	/// Runs whenever the primordial is about to go inactive.
	/// </summary>
	public virtual void OnDeactivate()
	{
	}

	/// <summary>
	/// Runs once after the spawn-in charge sequence is done. It can be used to set the state to active.
	/// </summary>
	public virtual void OnChargedUp()
	{
	}

	/// <summary>
	/// Used to set parameters for movement speed. They default to sensible values already. <seealso cref="F:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.followIntensity" /> multiplier is applied after this is called. See their usage in <seealso cref="M:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.HandleMovement" />
	/// </summary>
	public virtual void ModifyMovement(ref float trailLimit, ref float slowApproach1, ref float slowApproach2, ref float slowApproach3)
	{
	}

	/// <summary>
	/// This is the AI running while the spawn-in charge sequence is taking place. It keeps every primordial locked in, and then calls <seealso cref="M:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.OnChargedUp" /> when done, where a primordial can set state to be active.
	/// </summary>
	public void AI_ChargingUp(Player player)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		StateTimer++;
		((ModNPC)this).NPC.dontTakeDamage = true;
		((Entity)((ModNPC)this).NPC).Center = ((Entity)player).Center + LockedToPlayerLocationRelative;
		alphaValue += 0.003f;
		if (StateTimer == 300)
		{
			StateTimer = 301;
			State = 0;
			OnChargedUp();
		}
		SafeAI_ChargingUp(player);
	}

	public virtual void SafeAI_ChargingUp(Player player)
	{
	}

	/// <summary>
	/// This is the AI running after the spawn-in charge sequence is done. It handles movement, unique AI through <seealso cref="M:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.AI_Active(Terraria.Player)" />, and targeting.
	/// </summary>
	public void AI_ChargedUp(Player player)
	{
		HandleSwitch();
		if (State == 2)
		{
			((ModNPC)this).NPC.TargetClosest(false);
			OnActivate();
			State = 3;
		}
		if (State == 0 || State == 1)
		{
			AI_NotActive(player);
		}
		else
		{
			AI_Active(player);
		}
		HandleMovement();
		SafeAI_ChargedUp(player);
	}

	public virtual void SafeAI_ChargedUp(Player player)
	{
	}

	public void AI_Active(Player player)
	{
		alphaValue = 1f;
		((ModNPC)this).NPC.chaseable = true;
		((ModNPC)this).NPC.dontTakeDamage = false;
		HandleLastAliveTargeting();
		HandlePhaseChange();
		SafeAI_Active(player);
	}

	public virtual void SafeAI_Active(Player player)
	{
	}

	public void AI_NotActive(Player player)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		followIntensity = 0f;
		alphaValue = 0.35f;
		((ModNPC)this).NPC.dontTakeDamage = true;
		((ModNPC)this).NPC.chaseable = false;
		((Entity)((ModNPC)this).NPC).Center = ((Entity)player).Center + LockedToPlayerLocationRelative;
		SafeAI_NotActive(player);
	}

	public virtual void SafeAI_NotActive(Player player)
	{
	}

	public sealed override void AI()
	{
		if (!HandlePlayer(out var player))
		{
			((Entity)((ModNPC)this).NPC).velocity.Y -= 0.3f;
			if (((ModNPC)this).NPC.timeLeft > 20)
			{
				((ModNPC)this).NPC.timeLeft = 20;
			}
		}
		else
		{
			HandleEnrageReduction();
			if (StateTimer < 300)
			{
				AI_ChargingUp(player);
			}
			else
			{
				AI_ChargedUp(player);
			}
		}
	}

	public bool HandlePlayer(out Player player)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (((ModNPC)this).NPC.target < 0 || ((ModNPC)this).NPC.target >= 255)
		{
			((ModNPC)this).NPC.TargetClosest(false);
		}
		if (State == 0 || State == 1)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (((Entity)other).active && (other.type == SecondType || other.type == ThirdType) && other.ModNPC is PrimordialBase { State: 3 })
				{
					int target = ((ModNPC)this).NPC.target;
					((ModNPC)this).NPC.target = other.target;
					if (target != ((ModNPC)this).NPC.target)
					{
						((ModNPC)this).NPC.netUpdate = true;
					}
					break;
				}
			}
		}
		player = Main.player[((ModNPC)this).NPC.target];
		((Entity)((ModNPC)this).NPC).direction = Utils.ToDirectionInt(((Entity)player).Center.X > ((Entity)((ModNPC)this).NPC).Center.X);
		((ModNPC)this).NPC.directionY = Utils.ToDirectionInt(((Entity)player).Center.Y > ((Entity)((ModNPC)this).NPC).Center.Y);
		if (!((Entity)player).active || player.dead)
		{
			if (State == 3)
			{
				((ModNPC)this).NPC.TargetClosest(false);
				player = Main.player[((ModNPC)this).NPC.target];
				if (((Entity)player).active)
				{
					return !player.dead;
				}
				return false;
			}
			return false;
		}
		return true;
	}

	/// <summary>
	/// Handles updating the "enrage" mechanic regarding damage reduction
	/// </summary>
	public void HandleEnrageReduction()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		damageTotalTimer++;
		if (damageTotalTimer > 60)
		{
			damageTotal = 0;
		}
		if ((double)damageTotal > (double)((ModNPC)this).NPC.lifeMax * 0.1 && enrageReduction < 2)
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			enrageReduction++;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.scale += 0.15f;
			damageTotal = 0;
		}
	}

	/// <summary>
	/// Handles increasing stats when a primordial sets <seealso cref="F:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.phasing" /> to true. Makes use of <seealso cref="T:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.PhaseChangeData" />
	/// </summary>
	public void HandlePhaseChange()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (phasing)
		{
			phasing = false;
			PhaseChangeData data = GetPhaseChangeData();
			OnPhaseChange(ref data);
			Rectangle dustRect = Utils.CenteredRectangle(((Entity)((ModNPC)this).NPC).Center, new Vector2(40f));
			for (int k = 0; k < 25; k++)
			{
				Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, data.DustType1, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), data.DustAlpha1, default(Color), data.DustScale1).noGravity = true;
			}
			for (int i = 0; i < 25; i++)
			{
				Dust.NewDustDirect(Utils.TopLeft(dustRect), dustRect.Width, dustRect.Height, data.DustType2, Utils.NextFloat(Main.rand, -8f, 8f), Utils.NextFloat(Main.rand, -8f, 8f), data.DustAlpha2, default(Color), data.DustScale2).noGravity = true;
			}
			Animation = 0;
			AttackTimer = 0;
			SoundEngine.PlaySound(ref SoundID.NPCDeath10, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			((Entity)((ModNPC)this).NPC).velocity = Vector2.Zero;
			NPC nPC = ((ModNPC)this).NPC;
			nPC.scale += ((ModNPC)this).NPC.scale * data.NPCScaleIncreaseMult;
			NPC nPC2 = ((ModNPC)this).NPC;
			nPC2.defense += (int)((float)((ModNPC)this).NPC.defense * data.NPCDefenseIncreaseMult);
			dustScale += data.DustScaleAdd;
		}
	}

	/// <summary>
	/// Checks if the primordial is last alive, and does targeting each tick if it is
	/// </summary>
	private void HandleLastAliveTargeting()
	{
		bool lastAlive = true;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC other = Main.npc[i];
			if (((Entity)other).active && (other.type == SecondType || other.type == ThirdType))
			{
				lastAlive = false;
				break;
			}
		}
		if (lastAlive)
		{
			((ModNPC)this).NPC.TargetClosest(false);
		}
	}

	/// <summary>
	/// Handles movement, used in conjunction with <seealso cref="M:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.ModifyMovement(System.Single@,System.Single@,System.Single@,System.Single@)" />
	/// </summary>
	public void HandleMovement()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModNPC)this).NPC.target];
		float trailLimit = 4f;
		float slowApproach1 = 0.4f;
		float slowApproach2 = 0.25f;
		float slowApproach3 = 0.1f;
		ModifyMovement(ref trailLimit, ref slowApproach1, ref slowApproach2, ref slowApproach3);
		trailLimit *= followIntensity;
		slowApproach1 *= followIntensity;
		slowApproach2 *= followIntensity;
		slowApproach3 *= followIntensity;
		if (followIntensity == 0f)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = 0f;
			((Entity)((ModNPC)this).NPC).velocity.Y = 0f;
			return;
		}
		if (((Entity)((ModNPC)this).NPC).DistanceSQ(((Entity)player).Center) > 562500f)
		{
			float x = ((Entity)player).Center.X;
			float num478 = ((Entity)player).Center.Y;
			float num488 = 15f;
			Vector2 vector38 = default(Vector2);
			((Vector2)(ref vector38))._002Ector(((Entity)((ModNPC)this).NPC).position.X + (float)((Entity)((ModNPC)this).NPC).width * 0.5f, ((Entity)((ModNPC)this).NPC).position.Y + (float)((Entity)((ModNPC)this).NPC).height * 0.5f);
			float num489 = x - vector38.X;
			float num490 = num478 - vector38.Y;
			float num491 = (float)Math.Sqrt(num489 * num489 + num490 * num490);
			if (num491 > 0f)
			{
				num491 = num488 / num491;
			}
			num489 *= num491;
			num490 *= num491;
			((Entity)((ModNPC)this).NPC).velocity.X = (((Entity)((ModNPC)this).NPC).velocity.X * 20f + num489) / 21f;
			((Entity)((ModNPC)this).NPC).velocity.Y = (((Entity)((ModNPC)this).NPC).velocity.Y * 20f + num490) / 21f;
			return;
		}
		if (((Entity)((ModNPC)this).NPC).direction == -1 && ((Entity)((ModNPC)this).NPC).velocity.X > 0f - trailLimit)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - slowApproach1;
			if (((Entity)((ModNPC)this).NPC).velocity.X > trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - slowApproach2;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X > 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + slowApproach3;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = 0f - trailLimit;
			}
		}
		else if (((Entity)((ModNPC)this).NPC).direction == 1 && ((Entity)((ModNPC)this).NPC).velocity.X < trailLimit)
		{
			((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + slowApproach1;
			if (((Entity)((ModNPC)this).NPC).velocity.X < 0f - trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X + slowApproach2;
			}
			else if (((Entity)((ModNPC)this).NPC).velocity.X < 0f)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = ((Entity)((ModNPC)this).NPC).velocity.X - slowApproach3;
			}
			if (((Entity)((ModNPC)this).NPC).velocity.X > trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.X = trailLimit;
			}
		}
		if (((ModNPC)this).NPC.directionY == -1 && ((Entity)((ModNPC)this).NPC).velocity.Y > 0f - trailLimit)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y - slowApproach2;
			if (((Entity)((ModNPC)this).NPC).velocity.Y < 0f - trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = 0f - trailLimit;
			}
		}
		else if (((ModNPC)this).NPC.directionY == 1 && ((Entity)((ModNPC)this).NPC).velocity.Y < trailLimit)
		{
			((Entity)((ModNPC)this).NPC).velocity.Y = ((Entity)((ModNPC)this).NPC).velocity.Y + slowApproach2;
			if (((Entity)((ModNPC)this).NPC).velocity.Y > trailLimit)
			{
				((Entity)((ModNPC)this).NPC).velocity.Y = trailLimit;
			}
		}
	}

	/// <summary>
	/// Sets so that it can telegraph its switch
	/// </summary>
	public void SetTelegraph()
	{
		State = 1;
	}

	/// <summary>
	/// Prepares a primordial to activate itself the next tick. Resets various timers and states
	/// </summary>
	public void Activate()
	{
		Animation = 0;
		AttackTimer = -60;
		StateTimer = 301;
		State = 2;
	}

	/// <summary>
	/// Handles switching to another primordial during the fight. Important: <seealso cref="P:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.SecondType" /> and <seealso cref="P:ThoriumMod.NPCs.BossThePrimordials.PrimordialBase.ThirdType" />, initialized during the Init methods
	/// </summary>
	public void HandleSwitch()
	{
		if (NPC.npcsFoundForCheckActive[SecondType] || NPC.npcsFoundForCheckActive[ThirdType])
		{
			StateTimer++;
			if (StateTimer > 1080 && State == 1)
			{
				TelegraphActivation();
			}
			if (StateTimer == 1080)
			{
				if (State != 3)
				{
					return;
				}
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC target = Main.npc[i];
					if (((Entity)target).active && target.type == SecondType && target.ModNPC is PrimordialBase primordial)
					{
						if (primordial.State != 1)
						{
							((ModNPC)this).NPC.netUpdate = true;
							primordial.SetTelegraph();
							target.netUpdate = true;
							proceed = false;
							break;
						}
					}
					else
					{
						proceed = true;
					}
				}
				for (int j = 0; j < Main.maxNPCs; j++)
				{
					NPC target2 = Main.npc[j];
					if (((Entity)target2).active && target2.type == ThirdType && proceed && target2.ModNPC is PrimordialBase { State: not 1 } primordial2)
					{
						((ModNPC)this).NPC.netUpdate = true;
						primordial2.SetTelegraph();
						target2.netUpdate = true;
						break;
					}
				}
			}
			else
			{
				if (StateTimer <= 1200)
				{
					return;
				}
				if (State == 3)
				{
					State = 0;
					OnDeactivate();
					for (int k = 0; k < Main.maxNPCs; k++)
					{
						NPC target3 = Main.npc[k];
						if (((Entity)target3).active && (target3.type == SecondType || target3.type == ThirdType) && target3.ModNPC is PrimordialBase { State: 1 } primordial3)
						{
							((ModNPC)this).NPC.netUpdate = true;
							primordial3.Activate();
							target3.netUpdate = true;
						}
					}
				}
				Animation = 0;
				AttackTimer = -60;
				StateTimer = 301;
			}
		}
		else if (State == 0)
		{
			State = 2;
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		LeadingConditionRule lastDefeatedCondition = new LeadingConditionRule((IItemDropRuleCondition)(object)new LastPrimordialDefeatedCondition());
		LeadingConditionRule notExpertRule = new LeadingConditionRule((IItemDropRuleCondition)new NotExpert());
		Chains.OnSuccess((IItemDropRule)(object)lastDefeatedCondition, (IItemDropRule)(object)notExpertRule, false);
		Chains.OnSuccess((IItemDropRule)(object)notExpertRule, ItemDropRule.Common(ModContent.ItemType<InfernoEssence>(), 1, 16, 16), false);
		Chains.OnSuccess((IItemDropRule)(object)notExpertRule, ItemDropRule.Common(ModContent.ItemType<DeathEssence>(), 1, 16, 16), false);
		Chains.OnSuccess((IItemDropRule)(object)notExpertRule, ItemDropRule.Common(ModContent.ItemType<OceanEssence>(), 1, 16, 16), false);
		Chains.OnSuccess((IItemDropRule)(object)notExpertRule, ItemDropRule.Common(ModContent.ItemType<ThePrimordialsTrophy>(), 10, 1, 1), false);
		Chains.OnSuccess((IItemDropRule)(object)notExpertRule, ItemDropRule.Common(MaskType, 7, 1, 1), false);
		((NPCLoot)(ref npcLoot)).Add((IItemDropRule)(object)lastDefeatedCondition);
	}

	public override void OnKill()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (Main.expertMode)
		{
			((ModNPC)this).NPC.value = 0f;
		}
		if (!NPC.npcsFoundForCheckActive[SecondType] && !NPC.npcsFoundForCheckActive[ThirdType])
		{
			if (Main.expertMode)
			{
				NPC.NewNPC(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y, ModContent.NPCType<DreamEater>(), 0, 0f, 0f, 0f, 0f, 255);
				Color color = default(Color);
				((Color)(ref color))._002Ector(205, 150, 255);
				MiscHelper.ThoriumChatMessage("DreamEaterAppear", color);
			}
			else
			{
				Projectile.NewProjectile(((Entity)((ModNPC)this).NPC).GetSource_Death((string)null), ((Entity)((ModNPC)this).NPC).Center, Vector2.Zero, ModContent.ProjectileType<RagFinish>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
				NPC.SetEventFlagCleared(ref ThoriumWorld.downedThePrimordials, -1);
			}
			return;
		}
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC target = Main.npc[i];
			if (((Entity)target).active && target.type == SecondType && target.ModNPC is PrimordialBase primordial)
			{
				((ModNPC)this).NPC.netUpdate = true;
				primordial.Activate();
				target.netUpdate = true;
				proceed = false;
				break;
			}
			proceed = true;
		}
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			NPC target2 = Main.npc[j];
			if (((Entity)target2).active && target2.type == ThirdType && target2.ModNPC is PrimordialBase primordial2)
			{
				primordial2.StateTimer = 301;
				target2.netUpdate = true;
				if (proceed)
				{
					((ModNPC)this).NPC.netUpdate = true;
					primordial2.Activate();
					target2.netUpdate = true;
					break;
				}
			}
		}
	}
}
