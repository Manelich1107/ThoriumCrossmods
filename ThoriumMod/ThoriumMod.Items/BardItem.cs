using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Empowerments;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Prefixes.BardPrefixes;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items;

public abstract class BardItem : ThoriumItem
{
	/// <summary>
	/// Information received from the net when applying empowerments in MultiPlayer.
	/// Should be used in conjunction with <see cref="M:ThoriumMod.Items.BardItem.NetApplyEmpowerments(Terraria.Player,Terraria.BitsByte)" /> on the correct context.
	/// </summary>
	public BitsByte NetInfo;

	/// <summary>
	/// Information sent to <see cref="M:ThoriumMod.Items.BardItem.BardHitNPCEffect(Terraria.Player,Terraria.NPC,Terraria.BitsByte)" /> when this instrument deals damage on melee contact with an NPC.
	/// Should be modified in <see cref="M:ThoriumMod.Items.BardItem.BardOnHitNPC(ThoriumMod.ThoriumPlayer,Terraria.NPC,Terraria.NPC.HitInfo,System.Int32)" />, and the value will be received in the netInfo parameter from <see cref="M:ThoriumMod.Items.BardItem.BardHitNPCEffect(Terraria.Player,Terraria.NPC,Terraria.BitsByte)" />.
	/// Necessary for proper MultiPlayer visual effects syncing.
	/// </summary>
	public BitsByte HitInfo;

	/// <summary>
	/// The List of empowerments this item applies on use, if it is a usable item.
	/// Use Empowerments.AddInfo to add an empowerment to the list.
	/// Use Empowerments.AddGroup to add a single group of empowerments.
	/// You can also provide a name and color for the group, for empowerments applied on specific conditions.
	/// Each empowerment is added as a <see cref="!:(byte type, byte level)" />.
	/// </summary>
	[CloneByReference]
	public EmpowermentList Empowerments;

	/// <summary>
	/// Defines if the instrument can play sounds with pitch based on mouse position.
	/// Defaults to true.
	/// <br />Will only get used if ItemID.Sets.SkipsInitialUseSound is true (which is true by default for all useable items)
	/// </summary>
	public virtual bool CanChangePitch => true;

	/// <summary>
	/// Defines if the instrument plays sound each "use" (which might happen more than once per animation). Set to false to only play the sound at the beginning of the animation.
	/// Defaults to true;
	/// <br />Will only get used if ItemID.Sets.SkipsInitialUseSound is true (which is true by default for all useable items)
	/// </summary>
	public virtual bool PlayOnUse => true;

	/// <summary>
	/// Whether to apply this instrument's empowerments when it is used.
	/// Defaults to true.
	/// </summary>
	public virtual bool EmpowerOnUse => true;

	/// <summary>
	/// Whether to show the empowerments this instrument applies on the tooltip.
	/// Defaults to true.
	/// </summary>
	public virtual bool ShowEmpowerments => true;

	/// <summary>
	/// The type of item this bard item is. This determines how empowerments added to the item are applied, the shown tooltip, etc.
	/// Defaults to <see cref="F:ThoriumMod.Items.BardItemType.Instrument" />.
	/// </summary>
	public virtual BardItemType ItemType => BardItemType.Instrument;

	/// <summary>
	/// The type of instrument a symphonic weapon is treated as. This determines the effects that are applied on melee contact, as well as the icon shown on the tooltip.
	/// Defaults to <see cref="F:ThoriumMod.BardInstrumentType.Other" />.
	/// </summary>
	public virtual BardInstrumentType InstrumentType => BardInstrumentType.Other;

	/// <summary>
	/// Defines the inspiration cost of the item for each use during the item's animation.
	/// Defaults to 0;
	/// </summary>
	public int InspirationCost { get; protected set; }

	/// <summary>
	/// Bonus to empowerment duration applied by prefixes.
	/// </summary>
	public short DurationBonus { get; internal set; }

	[CloneByReference]
	public SoundStyle? PlayedSound { get; private set; }

	public static LocalizedText InstrumentTagText { get; private set; }

	public static LocalizedText ClassTagText { get; private set; }

	public static LocalizedText InspirationCostText { get; private set; }

	/// <summary>
	/// Set default values for bard items. Bard items can't have any vanilla damage type.
	/// </summary>
	public virtual void SetBardDefaults()
	{
	}

	/// <summary>
	/// Runs only if the player has enough inspiration to use the item.
	/// </summary>
	public virtual bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}

	/// <summary>
	/// Allows changing playing speed. Any values that make useTime or useAnimation too low will be adjusted so the item remains usable.
	/// </summary>
	public virtual float PlayingSpeedMultiplier(Player player)
	{
		return 1f;
	}

	/// <summary>
	/// Allows to control if this item can be played.
	/// </summary>
	public virtual bool CanPlayInstrument(Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows to change certain values like UseSound.
	/// </summary>
	public virtual void BardUseAnimation(Player player)
	{
	}

	/// <summary>
	/// Allows you to do stuff when this item is held.
	/// </summary>
	public virtual void BardHoldItem(Player player)
	{
	}

	/// <summary>
	/// Allows to modify the damage, knockback, etc., that this symphonic weapon does on melee contact with an NPC.
	/// </summary>
	public virtual void BardModifyHitNPC(ThoriumPlayer bard, NPC target, ref HitModifiers modifiers)
	{
	}

	/// <summary>
	/// Allows you create special effects for this instrument on melee contact with an NPC.
	/// </summary>
	public virtual void BardOnHitNPC(ThoriumPlayer bard, NPC target, HitInfo hit, int damageDone)
	{
	}

	/// <summary>
	/// Allows you to show visual effects for this instrument on melee contact with an NPC.
	/// Use in conjunction with <see cref="F:ThoriumMod.Items.BardItem.HitInfo" /> on <see cref="M:ThoriumMod.Items.BardItem.BardOnHitNPC(ThoriumMod.ThoriumPlayer,Terraria.NPC,Terraria.NPC.HitInfo,System.Int32)" /> to properly sync effects.
	/// </summary>
	/// <param name="player">The player using the instrument.</param>
	/// <param name="target">The target NPC.</param>
	/// <param name="netInfo">The information that decides if there are effects to show.</param>
	public virtual void BardHitNPCEffect(Player player, NPC target, BitsByte netInfo)
	{
	}

	/// <summary>
	/// Allows you to modify the inspiration cost of the item per use during the animation.
	/// </summary>
	/// <param name="player">The player using the instrument.</param>
	/// <param name="cost">The inspiration cost. Defaults to the value of <see cref="P:ThoriumMod.Items.BardItem.InspirationCost" />.</param>
	public virtual void ModifyInspirationCost(Player player, ref int cost)
	{
	}

	/// <summary>
	/// Allows you to decide whether to apply a specific empowerment group. The groups order is the order in which they were assigned in SetStaticDefaults.
	/// Returns true by default.
	/// </summary>
	/// <param name="player">The player using the instrument.</param>
	/// <param name="target">The player receiving the empowerment.</param>
	/// <param name="group">The index of the empowerment group on the list of groups.</param>
	/// <param name="empowerment">The index of the empowerment on the current group.</param>
	public virtual bool CanApplyEmpowerment(Player player, Player target, int group, int empowerment)
	{
		return true;
	}

	/// <summary>
	/// Allows you to directly modify the pool of empowerments applied to the target. The empowerments added wont show on the tooltip of the instrument.
	/// </summary>
	/// <param name="player">The player using the instrument.</param>
	/// <param name="target">The player receiving the empowerments.</param>
	/// <param name="empPool">The pool of empowerments to apply.</param>
	public virtual void ModifyEmpowermentPool(Player player, Player target, EmpowermentPool empPool)
	{
	}

	/// <summary>
	/// Allows you to modify the range in which empowerments can be applied with this item.
	/// </summary>
	/// <param name="player">The player using the instrument.</param>
	/// <param name="target">The player receiving the empowerment.</param>
	/// <param name="range">The range in which empowerments are applied.</param>
	public virtual void GetEmpowermentRange(Player player, Player target, ref float range)
	{
	}

	/// <summary>
	/// Allows you to modify the duration and level of an empowerment when this item applies them.
	/// </summary>
	/// <param name="player">The player applying the empowerment.</param>
	/// <param name="target">The player receiving the empowerment.</param>
	/// <param name="type">The type ID of the empowerment.</param>
	/// <param name="level">The level of the empowerment being applied.</param>
	/// <param name="duration">The duration of the empowerment.</param>
	public virtual void ModifyEmpowerment(ThoriumPlayer player, ThoriumPlayer target, byte type, ref byte level, ref short duration)
	{
	}

	/// <summary>
	/// Useful for doing visual or sound effects that should happen on all clients for each use during the item's animation. Doesn't run on the server.
	/// </summary>
	public virtual void OnPlayInstrument(Player player)
	{
	}

	/// <summary>
	/// Allows changing the damage of the instrument after normal damage bonuses are applied.
	/// </summary>
	public virtual void ModifyInstrumentDamage(ThoriumPlayer bard, ref StatModifier damage)
	{
	}

	/// <summary>
	/// Allows changing the crit chance of the instrument after normal crit chance bonuses are applied.
	/// </summary>
	public virtual void GetInstrumentCrit(ThoriumPlayer bard, ref float crit)
	{
	}

	public virtual void BardTooltips(List<TooltipLine> tooltips)
	{
	}

	/// <summary>
	/// Allows modifying this item's tooltip in general. Always called, compared to <see cref="M:ThoriumMod.Items.BardItem.BardTooltips(System.Collections.Generic.List{Terraria.ModLoader.TooltipLine})" />
	/// </summary>
	public virtual void BardModifyTooltips(List<TooltipLine> tooltips)
	{
	}

	public sealed override void AutoStaticDefaults()
	{
		((ModItem)this).AutoStaticDefaults();
		if (((ModItem)this).Item.useStyle != 0)
		{
			Empowerments = EmpowermentList.CreateList(((ModItem)this).Item.type);
			Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
		}
		string category = "Common.Tooltips.Bard.";
		if (InstrumentTagText == null)
		{
			InstrumentTagText = ((ModType)this).Mod.GetLocalization(category + "InstrumentTag", (Func<string>)null);
		}
		if (ClassTagText == null)
		{
			ClassTagText = ((ModType)this).Mod.GetLocalization(category + "ClassTag", (Func<string>)null);
		}
		if (InspirationCostText == null)
		{
			InspirationCostText = ((ModType)this).Mod.GetLocalization(category + "InspirationCost", (Func<string>)null);
		}
	}

	/// <summary>
	/// Calls SetBardDefaults, then sets bard damage.
	/// </summary>
	public sealed override void SetDefaults()
	{
		SetBardDefaults();
		PlayedSound = ((ModItem)this).Item.UseSound;
		((ModItem)this).Item.UseSound = null;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	/// <summary>
	/// Applies symphonic damage bonuses then custom bonuses for the weapon
	/// </summary>
	public sealed override void ModifyWeaponDamage(Player player, ref StatModifier damage)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		base.ModifyWeaponDamage(player, ref damage);
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if (bard.accPitchHelper)
		{
			damage *= 0f;
		}
		ModifyInstrumentDamage(bard, ref damage);
	}

	/// <summary>
	/// Applies symphonic crit chance bonuses then custom bonuses for the weapon
	/// </summary>
	public sealed override void ModifyWeaponCrit(Player player, ref float crit)
	{
		((ModItem)this).ModifyWeaponCrit(player, ref crit);
		ThoriumPlayer bard = player.GetThoriumPlayer();
		GetInstrumentCrit(bard, ref crit);
	}

	/// <summary>
	/// Applies symphonic speed bonuses then custom bonuses for the weapon
	/// </summary>
	public sealed override float UseSpeedMultiplier(Player player)
	{
		return PlayingSpeedMultiplier(player);
	}

	/// <summary>
	/// Checks if the player can play the instrument, then if they have enough inspiration.
	/// </summary>
	public sealed override bool CanUseItem(Player player)
	{
		if (!CanPlayInstrument(player))
		{
			return false;
		}
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if (!bard.accPitchHelper)
		{
			return bard.bardResource >= GetInspirationCost(player);
		}
		return true;
	}

	/// <summary>
	/// Consumes inspiration on the first frame of the animation
	/// </summary>
	public sealed override void UseAnimation(Player player)
	{
		BardUseAnimation(player);
		if (((ModItem)this).Item.UseSound.HasValue)
		{
			PlayedSound = ((ModItem)this).Item.UseSound;
			((ModItem)this).Item.UseSound = null;
		}
		ConsumeInspiration(player, GetInspirationCost(player));
		if (Main.myPlayer == ((Entity)player).whoAmI && ItemType == BardItemType.Instrument && !PlayOnUse && Sets.SkipsInitialUseSound[((ModItem)this).Item.type])
		{
			PlayInstrument(player);
		}
	}

	/// <summary>
	/// Applies empowerments on use
	/// </summary>
	private void UseItem_Inner(Player player)
	{
		if (ItemType != BardItemType.Instrument)
		{
			return;
		}
		if (EmpowerOnUse)
		{
			if (((Entity)player).whoAmI == Main.myPlayer)
			{
				ApplyEmpowerments(player);
			}
			if (((Entity)player).whoAmI == Main.myPlayer && Main.netMode != 0)
			{
				ThoriumNetHandler.PlayInstrumentEmpowermentSend(player, ((ModItem)this).Item.type);
			}
		}
		if (Main.netMode != 2)
		{
			OnPlayInstrument(player);
		}
		if (Main.myPlayer == ((Entity)player).whoAmI && PlayOnUse && Sets.SkipsInitialUseSound[((ModItem)this).Item.type])
		{
			PlayInstrument(player);
		}
	}

	public sealed override bool? UseItem(Player player)
	{
		bool? flag = BardUseItem(player);
		if (flag != false)
		{
			UseItem_Inner(player);
		}
		return flag ?? base.UseItem(player);
	}

	public virtual bool? BardUseItem(Player player)
	{
		return null;
	}

	public sealed override void HoldItem(Player player)
	{
		BardHoldItem(player);
	}

	/// <summary>
	/// Applies equipment effects that change damage dealt on hit.
	/// </summary>
	public sealed override void ModifyHitNPC(Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = player.GetThoriumPlayer();
		BardModifyHitNPC(bard, target, ref modifiers);
		if (InstrumentType == BardInstrumentType.Percussion)
		{
			StatModifier critDamageBonus = bard.bardPercussionCritDamage;
			modifiers.CritDamage = ((StatModifier)(ref modifiers.CritDamage)).CombineWith(critDamageBonus);
		}
	}

	/// <summary>
	/// Applies equipment effects that do something on hit.
	/// </summary>
	public sealed override void OnHitNPC(Player player, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = player.GetThoriumPlayer();
		IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
		Item heldItem = player.HeldItem;
		int projSpawnDamage = ((heldItem != null && !heldItem.IsAir) ? player.GetWeaponDamage(player.HeldItem, false) : ((HitInfo)(ref hit)).SourceDamage);
		bool tuneEffect = false;
		bool muteEffect = false;
		bool noteEffect = false;
		if (InstrumentType == BardInstrumentType.Percussion)
		{
			if (hit.Crit && (bard.accPercussionTuner1 || bard.accPercussionTuner2))
			{
				tuneEffect = true;
				if (bard.accPercussionTuner2)
				{
					target.AddBuff(ModContent.BuffType<Stunned>(), 90, false);
				}
				else if (bard.accPercussionTuner1)
				{
					target.AddBuff(ModContent.BuffType<Stunned>(), 60, false);
				}
			}
			if (bard.accKickPedal.Active && Utils.NextFloat(Main.rand) < (float)KickPetal.Chance / 100f)
			{
				int petalType = ModContent.ProjectileType<KickPetalPro>();
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile petal = Main.projectile[i];
					if (((Entity)petal).active && petal.owner == ((Entity)player).whoAmI && petal.ai[1] != 1f && petal.type == petalType)
					{
						petal.ai[1] = 1f;
						petal.NetSync();
						break;
					}
				}
			}
		}
		else if (InstrumentType == BardInstrumentType.Brass)
		{
			if (hit.Crit && (bard.accBrassMute1 || bard.accBrassMute2))
			{
				muteEffect = true;
				float angleDiff = 0.0875f;
				float speedMult = Utils.NextFloat(Main.rand) * 0.2f + 0.95f;
				Vector2 velocity = Utils.RotatedBy(((Entity)player).velocity, (double)(0f - angleDiff), default(Vector2)) * speedMult * new Vector2(1f, 1.45f);
				if (bard.accBrassMute2)
				{
					for (int j = -2; j <= 2; j++)
					{
						bool isEven = j % 2 == 0;
						Projectile.NewProjectile(source, ((Entity)target).Center, velocity, isEven ? ModContent.ProjectileType<MuteBurst1>() : ModContent.ProjectileType<MuteBurst2>(), (int)((float)projSpawnDamage * (isEven ? 1.5f : 1.75f)), isEven ? 2f : 4f, ((Entity)player).whoAmI, 0f, 0f, 0f);
						velocity = Utils.RotatedBy(velocity, (double)(angleDiff / 2f), default(Vector2));
					}
				}
				else if (bard.accBrassMute1)
				{
					for (int k = -1; k <= 1; k++)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, velocity, ModContent.ProjectileType<MuteBurst1>(), (int)((float)projSpawnDamage * 1.5f), 2f, ((Entity)player).whoAmI, 0f, 0f, 0f);
						velocity = Utils.RotatedBy(velocity, (double)angleDiff, default(Vector2));
					}
				}
				if (bard.accBrassCap && Utils.NextFloat(Main.rand) < (float)BrassCap.TuneChance / 100f)
				{
					target.AddBuff(ModContent.BuffType<Tuned>(), 300, false);
					Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<BongoEffect>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
					for (int l = 0; l < 10; l++)
					{
						Dust.NewDustDirect(((Entity)target).Center, 10, 10, 87, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 75, default(Color), 1f).noGravity = true;
					}
				}
			}
		}
		else if (InstrumentType == BardInstrumentType.Wind && bard.accFabergeEgg && target.IsBossOrRelated())
		{
			bard.accFabergeEggHit++;
			if (bard.accFabergeEggHit >= 25)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<FabergeEggPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				bard.accFabergeEggHit = 0;
			}
		}
		int note1 = ModContent.ProjectileType<MixtapeNote>();
		int note2 = ModContent.ProjectileType<MixtapeNote2>();
		if (bard.accMixtape || bard.accDissTrack)
		{
			if (bard.accMixtape)
			{
				target.AddBuff(ModContent.BuffType<Singed>(), 120, false);
			}
			if (bard.accDissTrack)
			{
				target.AddBuff(153, 120, false);
			}
			if (hit.Crit)
			{
				noteEffect = true;
				int shot = Main.rand.Next(3);
				if (bard.accMixtape)
				{
					int mixTapeDamage = (int)((float)projSpawnDamage * ((float)MixTape.AccDamage / 100f));
					for (int m = 0; m < 6; m++)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f)), note1, mixTapeDamage, 2f, ((Entity)player).whoAmI, (float)shot, 0f, 0f);
					}
				}
				if (bard.accDissTrack)
				{
					int dissTrackDamage = (int)((float)projSpawnDamage * ((float)DissTrack.AccDamage / 100f));
					for (int n = 0; n < 10; n++)
					{
						Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -10f, 10f), Utils.NextFloat(Main.rand, -10f, 10f)), note2, dissTrackDamage, 3f, ((Entity)player).whoAmI, (float)shot, 0f, 0f);
					}
				}
			}
		}
		if (bard.setJester && hit.Crit)
		{
			for (int num = 0; num < Main.maxProjectiles; num++)
			{
				Projectile bell = Main.projectile[num];
				if (((Entity)bell).active && bell.owner == ((Entity)player).whoAmI && bell.type == ModContent.ProjectileType<JestersBell>())
				{
					bell.Kill();
				}
			}
			float maxRange = 500 + bard.bardRangeBoost;
			maxRange *= maxRange;
			for (int num2 = 0; num2 < Main.maxNPCs; num2++)
			{
				NPC victim = Main.npc[num2];
				if (victim.CanBeChasedBy((object)null, false) && ((Entity)victim).DistanceSQ(((Entity)player).Center) < maxRange)
				{
					victim.AddBuff(ModContent.BuffType<DistortedTimeEnemy>(), 90, false);
				}
			}
			tuneEffect = true;
			Projectile.NewProjectile(source, ((Entity)player).Center.X, ((Entity)player).Center.Y - 50f, 0f, 0f, ModContent.ProjectileType<JestersBell>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (bard.accShockAbsorber.Active && target.IsHostile())
		{
			bard.accShockAbsorberStorage += (ushort)Math.Min(damageDone, 65535);
		}
		BitsByte effects = default(BitsByte);
		((BitsByte)(ref effects))._002Ector(tuneEffect, muteEffect, noteEffect, false, false, false, false, false);
		HitInfo = BitsByte.op_Implicit((byte)0);
		BardOnHitNPC(bard, target, hit, damageDone);
		if (BitsByte.op_Implicit(effects) > 0 || BitsByte.op_Implicit(NetInfo) > 0)
		{
			NetHitNPCEffect(player, target, effects, HitInfo);
		}
		BitsByte empowerBools = default(BitsByte);
		((BitsByte)(ref empowerBools))._002Ector(hit.Crit, bard.accAutoTuner && Utils.NextFloat(Main.rand) < (float)AutoTuner.LevelIncreaseChance / 100f, false, false, false, false, false, false);
		EmpowermentLoader.OnHitEmpowerments(player, target, empowerBools);
		if (((Entity)target).active)
		{
			return;
		}
		if (InstrumentType == BardInstrumentType.Wind && bard.accFabergeEgg)
		{
			Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<FabergeEggPro>(), 0, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
		if (bard.accFullScore)
		{
			int clapDamage = (int)((float)(projSpawnDamage * FullScore.AccDamage) / 100f);
			int clapType = ModContent.ProjectileType<ClapPro>();
			for (int num3 = 0; num3 < 4; num3++)
			{
				int clap = Projectile.NewProjectile(source, ((Entity)target).Center.X + (float)Main.rand.Next(-20, 21), ((Entity)target).Center.Y + (float)Main.rand.Next(-20, 21), 0f, 0f, clapType, clapDamage, 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				Main.projectile[clap].timeLeft = 20 + 15 * num3;
			}
		}
		if (target.damage <= 0 || !target.HasOnDeathEffects() || target.SpawnedFromStatue)
		{
			return;
		}
		float noteChance = 0.1f + bard.bardResourceDrop;
		if (!(Utils.NextFloat(Main.rand) <= noteChance))
		{
			return;
		}
		int item;
		if (!bard.armInspirator)
		{
			item = ((!bard.setNoble) ? Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNote>(), 1, false, 0, false, false) : Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNoteNoble>(), 1, false, 0, false, false));
		}
		else
		{
			item = Item.NewItem(source, ((Entity)target).Hitbox, ModContent.ItemType<InspirationNoteRhapsodist>(), 1, false, 0, false, false);
			Item obj = Main.item[item];
			if (((obj != null) ? obj.ModItem : null) is InspirationNoteRhapsodist note3)
			{
				note3.OwnerRangeBonus = bard.bardRangeBoost;
				note3.OwnerDurationBonus = bard.bardBuffDuration;
			}
		}
		if (Main.netMode == 1)
		{
			NetMessage.SendData(21, -1, -1, (NetworkText)null, item, 1f, 0f, 0f, 0, 0, 0);
		}
	}

	/// <summary>
	/// Does visual and sound effects that should be shown on all clients in MP.
	/// </summary>
	public sealed override void HitNPCEffect(Player player, NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (((BitsByte)(ref netInfo))[0])
		{
			SoundEngine.PlaySound(ref SoundID.Item35, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
		}
		if (((BitsByte)(ref netInfo))[1])
		{
			SoundEngine.PlaySound(ref SoundID.Item42, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		}
		if (((BitsByte)(ref netInfo))[2])
		{
			SoundEngine.PlaySound(ref SoundID.Item73, (Vector2?)((Entity)target).Center, (SoundUpdateCallback)null);
		}
		BardHitNPCEffect(player, target, netInfo2);
	}

	/// <summary>
	/// Allows modifying the shot projectile.
	/// </summary>
	public sealed override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return BardShoot(player, source, position, velocity, type, damage, knockback);
	}

	/// <summary>
	/// Adds Bard related tooltips, then custom tooltips for the item.
	/// </summary>
	public sealed override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		base.ModifyTooltips(tooltips);
		Player player = Main.LocalPlayer;
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if (ThoriumConfigClient.Instance.ShowInstrumentTypeTags && InstrumentType != BardInstrumentType.Other)
		{
			int index = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
			if (index != -1)
			{
				tooltips.Insert(index + 1, new TooltipLine(((ModType)this).Mod, "InstrumentTagText", InstrumentTagText.Format(new object[1] { ThoriumLocalization.GetEnumText(InstrumentType) }))
				{
					OverrideColor = new Color(0, 255, 128)
				});
			}
		}
		if (ThoriumConfigClient.Instance.ShowClassTags)
		{
			int index2 = tooltips.FindIndex((TooltipLine tt) => tt.Mod.Equals("Terraria") && tt.Name.Equals("ItemName"));
			if (index2 != -1)
			{
				tooltips.Insert(index2 + 1, new TooltipLine(((ModType)this).Mod, "ClassTagText", ((object)ClassTagText).ToString())
				{
					OverrideColor = new Color(0, 255, 128)
				});
			}
		}
		int cost = GetInspirationCost(player);
		if (cost > 0 && !BigInstrumentItemBase.BigInstruments.ContainsKey(((ModItem)this).Item.type))
		{
			if (bard.accPitchHelper)
			{
				cost = 0;
			}
			int index3 = tooltips.FindIndex((TooltipLine tt) => (tt.Mod.Equals("Terraria") || tt.Mod.Equals("ThoriumMod")) && ((((ModItem)this).Item.damage > 0 && tt.Name.Equals("Knockback")) || tt.Name.Equals("Tooltip0")));
			if (index3 != -1)
			{
				tooltips.Insert(index3 + ((((ModItem)this).Item.damage > 0) ? 1 : 0), new TooltipLine(((ModType)this).Mod, "InspirationCostText", InspirationCostText.Format(new object[1] { cost })));
			}
		}
		if (((ModItem)this).Item.useStyle != 0 && ShowEmpowerments)
		{
			string keybind = PlayerInput.GenerateInputTag_ForCurrentGamemode(false, "SmartSelect");
			bool pressed = keybind == string.Empty || PlayerInput.Triggers.Current.SmartSelect;
			bool showFull = ThoriumConfigClient.Instance.ShowFullEmpowermentTooltip || pressed;
			bool showIcons = ThoriumConfigClient.Instance.ShowEmpowermentOrbsInTooltip;
			Empowerments.ModifyTooltips(tooltips, ItemType, showFull, showIcons, keybind);
			BardTooltips(tooltips);
		}
		BardModifyTooltips(tooltips);
	}

	/// <summary>
	/// Allow custom bard prefixes.
	/// </summary>
	public override int ChoosePrefix(UnifiedRandom rand)
	{
		if (BardPrefix.DoConditionsApply(((ModItem)this).Item))
		{
			return Utils.Next<int>(rand, (IList<int>)BardPrefix.BardPrefixes);
		}
		return ((ModItem)this).ChoosePrefix(rand);
	}

	/// <summary>
	/// Inspiration reach grab range increase
	/// </summary>
	public override void GrabRange(Player player, ref int grabRange)
	{
		if (ItemType == BardItemType.InspirationNote)
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			if (thoriumPlayer.buffInspirationReachPotion)
			{
				grabRange += 500 - Player.defaultItemGrabRange;
			}
			if (thoriumPlayer.empowerGrabRange > 1f && thoriumPlayer.bardResource < thoriumPlayer.bardResourceMax2)
			{
				grabRange += (int)((float)Player.defaultItemGrabRange * (thoriumPlayer.empowerGrabRange - 1f));
			}
		}
	}

	/// <summary>
	/// Inspiration reach grab style
	/// </summary>
	public override bool GrabStyle(Player player)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (ItemType == BardItemType.InspirationNote && player.GetThoriumPlayer().buffInspirationReachPotion)
		{
			float speed = 10f;
			Vector2 direction = Utils.SafeNormalize(((Entity)player).Center - ((Entity)((ModItem)this).Item).Center, -Vector2.UnitY);
			int accelMult = 5;
			((Entity)((ModItem)this).Item).velocity = (((Entity)((ModItem)this).Item).velocity * (float)(accelMult - 1) + direction * speed) / (float)accelMult;
			return false;
		}
		return ((ModItem)this).GrabStyle(player);
	}

	/// <summary>
	/// Returns the actual inspiration cost of the item, depending on the amount of uses during the animation.
	/// </summary>
	public int GetInspirationCost(Player player)
	{
		int cost = InspirationCost;
		ModifyInspirationCost(player, ref cost);
		int animationTime = CombinedHooks.TotalAnimationTime((float)((ModItem)this).Item.useAnimation, player, ((ModItem)this).Item);
		int useTime = CombinedHooks.TotalUseTime((float)((ModItem)this).Item.useTime, player, ((ModItem)this).Item);
		if (cost > 0)
		{
			return cost * (int)Math.Ceiling((double)animationTime / (double)useTime);
		}
		return 0;
	}

	/// <summary>
	/// Plays the instrument's sound with given pitch (or the player's client-sided pitch), and runs special effects on instrument play.
	/// Synced through the network when run.
	/// </summary>
	public void PlayInstrument(Player player, float pitch = 0f)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (Sets.SkipsInitialUseSound[((ModItem)this).Item.type])
		{
			if (CanChangePitch && ((Entity)player).whoAmI == Main.myPlayer && PlayedSound.HasValue)
			{
				ModifyPitch(((Entity)player).Center, Main.MouseWorld, ref pitch);
			}
			if (PlayedSound.HasValue)
			{
				PlaySound(player, PlayedSound.Value, pitch);
			}
			if (Main.netMode == 2 || (Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer))
			{
				ModPacket packet = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet).Write((byte)55);
				((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
				((BinaryWriter)(object)packet).Write(pitch);
				packet.Send(-1, ((Entity)player).whoAmI);
			}
		}
	}

	/// <summary>
	/// A quick way to check and consume inspiration, similar to player.CheckMana.
	/// </summary>
	public static bool ConsumeInspiration(Player player, int cost, bool pay = true)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if (cost <= 0 || bard.accPitchHelper)
		{
			return true;
		}
		if (bard.bardResource < cost)
		{
			return false;
		}
		if (pay)
		{
			bard.inspirationRegenTimer = -60f;
			bard.inspirationRegenBase = 0f;
			if (((Entity)player).whoAmI == Main.myPlayer && bard.inspirationConsume > 0f && (bard.inspirationConsume >= 1f || Utils.NextFloat(Main.rand) < bard.inspirationConsume))
			{
				CombatText.NewText(((Entity)player).Hitbox, new Color(225, 200, 255), ((object)ThoriumPlayer.FreebieText).ToString(), false, true);
				bard.netBardResource = true;
			}
			else
			{
				bard.bardResource -= cost;
			}
		}
		return true;
	}

	/// <summary>
	/// Applies empowerments from this item to nearby players.
	/// Should only be called on MultiPlayer contexts that run on all clients.
	/// </summary>
	/// <param name="player">The player applying the empowerments.</param>
	public void ApplyEmpowerments(Player player)
	{
		if (!player.GetThoriumPlayer().accPitchHelper)
		{
			ApplyEmpowerments(player, Main.LocalPlayer);
		}
	}

	/// <summary>
	/// Applies empowerments from this item to nearby players.
	/// Should only be called on MultiPlayer contexts that only run on the client of the player that applies the empowerments.
	/// You only really need to run this for random empowerment applications that should be consistent on all clients.
	/// </summary>
	/// <param name="player">The player applying the empowerments.</param>
	/// <param name="info">The information to be sent to other clients that determines empowerment application.</param>
	public void NetApplyEmpowerments(Player player, BitsByte info)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (player.GetThoriumPlayer().accPitchHelper)
		{
			return;
		}
		if ((Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer) || Main.netMode == 2)
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)59);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(((ModItem)this).Item.type);
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(info));
			packet.Send(-1, ((Entity)player).whoAmI);
			if (Main.netMode == 2)
			{
				return;
			}
		}
		NetInfo = info;
		ApplyEmpowerments(player);
	}

	private void ApplyEmpowerments(Player player, Player target)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer bard = player.GetThoriumPlayer();
		if (Main.netMode == 2 || !((Entity)target).active || target.dead || bard.accPitchHelper || (((Entity)target).whoAmI != ((Entity)player).whoAmI && target.hostile && (target.team != player.team || target.team == 0)))
		{
			return;
		}
		float maxRange = 500 + bard.bardRangeBoost;
		GetEmpowermentRange(player, target, ref maxRange);
		if (maxRange <= 0f)
		{
			return;
		}
		maxRange *= maxRange;
		if (((Entity)target).DistanceSQ(((Entity)player).Center) > maxRange)
		{
			return;
		}
		EmpowermentPool empPool = new EmpowermentPool();
		if (Empowerments != null)
		{
			for (int i = 0; i < Empowerments.Count; i++)
			{
				for (int j = 0; j < Empowerments[i].Count; j++)
				{
					if (CanApplyEmpowerment(player, target, i, j))
					{
						empPool.Add(Empowerments[i][j]);
					}
				}
			}
		}
		ModifyEmpowermentPool(player, target, empPool);
		if (empPool.Count == 0)
		{
			return;
		}
		ThoriumPlayer bardTarget = target.GetThoriumPlayer();
		short duration = (short)((float)(300 + bard.bardBuffDuration + DurationBonus) * bard.bardBuffDurationX);
		foreach (var item in (IEnumerable<(byte, byte)>)empPool)
		{
			byte type = item.Item1;
			byte tempLevel = item.Item2;
			short tempDuration = duration;
			ModifyEmpowerment(bard, bardTarget, type, ref tempLevel, ref tempDuration);
			EmpowermentLoader.ApplyEmpowerment(bard, bardTarget, type, tempLevel, tempDuration);
		}
	}

	internal static void ModifyPitch(Vector2 from, Vector2 to, ref float pitch)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Vector2 toMouse = to - from;
		toMouse /= new Vector2((float)Main.screenWidth * 0.4f, (float)Main.screenHeight * 0.4f);
		pitch = ((Vector2)(ref toMouse)).Length();
		if (pitch > 1f)
		{
			pitch = 1f;
		}
		pitch = pitch * 2f - 1f;
	}

	/// <summary>
	/// Plays a sound at the given players' Center, with the given pitch.
	/// Sound volume is affected by bard instrument config options.
	/// </summary>
	/// <param name="player">The player that's making the sound.</param>
	/// <param name="soundStyle">The sound to play.</param>
	/// <param name="pitch">The pitch of the sound.</param>
	internal static void PlaySound(Player player, SoundStyle soundStyle, float pitch)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = ((SoundStyle)(ref soundStyle)).WithVolumeScale((((Entity)player).whoAmI == Main.myPlayer) ? ThoriumConfigClient.Instance.InstrumentSoundVolume : ThoriumConfigClient.Instance.OthersInstrumentSoundVolume);
		val = ((SoundStyle)(ref val)).WithPitchOffset(pitch);
		SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
	}
}
