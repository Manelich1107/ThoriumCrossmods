using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Empowerments;

public class EmpowermentLoader : ModSystem
{
	private static readonly Lazy<Dictionary<byte, Empowerment>> EmpowermentsLazy = new Lazy<Dictionary<byte, Empowerment>>(() => new Dictionary<byte, Empowerment>());

	private static Lazy<List<Empowerment>> EmpowermentsSortedLazy = new Lazy<List<Empowerment>>(() => new List<Empowerment>());

	private static readonly Lazy<IDictionary<string, byte>> IndexesLazy = new Lazy<IDictionary<string, byte>>(() => new Dictionary<string, byte>());

	private static readonly Lazy<IDictionary<Type, byte>> IndexesByTypeLazy = new Lazy<IDictionary<Type, byte>>(() => new Dictionary<Type, byte>());

	private static readonly Lazy<IDictionary<byte, Asset<Texture2D>>> OrbTexturesLazy = new Lazy<IDictionary<byte, Asset<Texture2D>>>(() => new Dictionary<byte, Asset<Texture2D>>());

	public static readonly string LocalizationCategory = "Empowerments";

	private static Dictionary<byte, Empowerment> Empowerments => EmpowermentsLazy.Value;

	public static List<Empowerment> EmpowermentsSorted => EmpowermentsSortedLazy.Value;

	private static IDictionary<string, byte> Indexes => IndexesLazy.Value;

	private static IDictionary<Type, byte> IndexesByType => IndexesByTypeLazy.Value;

	public static IDictionary<byte, Asset<Texture2D>> OrbTextures => OrbTexturesLazy.Value;

	private static Dictionary<byte, LocalizedText> DisplayNames { get; set; }

	private static Dictionary<byte, LocalizedText> Tooltips { get; set; }

	private static List<int> EmpowermentOrder { get; set; }

	/// <summary>
	/// The ID of a special type which is a fallback for various Get methods
	/// </summary>
	public static byte NotImplementedType { get; internal set; }

	public static byte EmpowermentCount => (byte)Empowerments.Count;

	public static LocalizedText ItemTopTooltipText { get; private set; }

	public static LocalizedText ItemTopTooltipHoldShiftText { get; private set; }

	public static LocalizedText EmpowermentNameLevelText { get; private set; }

	public override void OnModLoad()
	{
		DisplayNames = new Dictionary<byte, LocalizedText>();
		Tooltips = new Dictionary<byte, LocalizedText>();
		EmpowermentOrder = new List<int>
		{
			GetEmpowerment<NotImplemented>().EmpowermentType,
			GetEmpowerment<FlatDamage>().EmpowermentType,
			GetEmpowerment<Damage>().EmpowermentType,
			GetEmpowerment<AttackSpeed>().EmpowermentType,
			GetEmpowerment<CriticalStrikeChance>().EmpowermentType,
			GetEmpowerment<JumpHeight>().EmpowermentType,
			GetEmpowerment<MovementSpeed>().EmpowermentType,
			GetEmpowerment<FlightTime>().EmpowermentType,
			GetEmpowerment<AquaticAbility>().EmpowermentType,
			GetEmpowerment<InvincibilityFrames>().EmpowermentType,
			GetEmpowerment<Defense>().EmpowermentType,
			GetEmpowerment<DamageReduction>().EmpowermentType,
			GetEmpowerment<ResourceRegen>().EmpowermentType,
			GetEmpowerment<ResourceMaximum>().EmpowermentType,
			GetEmpowerment<ResourceConsumptionChance>().EmpowermentType,
			GetEmpowerment<ResourceGrabRange>().EmpowermentType,
			GetEmpowerment<LifeRegeneration>().EmpowermentType,
			GetEmpowerment<EmpowermentProlongation>().EmpowermentType
		};
		foreach (KeyValuePair<byte, Empowerment> empowerment in Empowerments)
		{
			Empowerment emp = empowerment.Value;
			int type = emp.EmpowermentType;
			if (!EmpowermentOrder.Contains(type))
			{
				if ((object)((ModType)emp).Mod == ThoriumMod.mod)
				{
					throw new Exception($"Empowerment {((ModType)emp).Name} is not added to the {"EmpowermentOrder"}. Make sure to do so");
				}
				EmpowermentOrder.Add(type);
			}
		}
		Sort(EmpowermentsSortedLazy.Value);
		ItemTopTooltipText = GetLocalizationText("ItemTopTooltip");
		ItemTopTooltipHoldShiftText = GetLocalizationText("ItemTopTooltipHoldShift");
		EmpowermentNameLevelText = GetLocalizationText("EmpowermentNameLevel");
	}

	public override void PostSetupRecipes()
	{
		foreach (Empowerment emp in Empowerments.Values)
		{
			DisplayNames[emp.EmpowermentType] = emp.DisplayName;
			Tooltips[emp.EmpowermentType] = emp.Tooltip;
		}
	}

	public override void OnModUnload()
	{
		Empowerments.Clear();
		OrbTextures.Clear();
		Indexes.Clear();
		IndexesByType.Clear();
		DisplayNames.Clear();
		Tooltips.Clear();
		EmpowermentOrder.Clear();
	}

	private LocalizedText GetLocalizationText(string suffix)
	{
		return ((ModType)this).Mod.GetLocalization(LocalizationCategory + "." + suffix, (Func<string>)null);
	}

	/// <summary>
	/// Returns all Empowerments ignoring the one of type <see cref="P:ThoriumMod.Empowerments.EmpowermentLoader.NotImplementedType" />
	/// </summary>
	/// <returns></returns>
	public static IEnumerable<Empowerment> GetAllEmpowerments()
	{
		return EmpowermentsSorted.Where((Empowerment e) => e.EmpowermentType != NotImplementedType);
	}

	/// <summary>
	/// Gets the Empowerment instance corresponding to the name. Returns null if no Empowerment with the given name is found.
	/// </summary>
	/// <param name="name">The internal name of the empowerment.</param>
	public static Empowerment GetEmpowerment(string name)
	{
		if (!Indexes.TryGetValue(name, out var index))
		{
			return null;
		}
		return Empowerments[index];
	}

	/// <summary>
	/// Same as the other GetEmpowerment, but assumes that the class name and internal name are the same.
	/// </summary>
	/// <typeparam name="T">The Type of the empowerment.</typeparam>
	public static T GetEmpowerment<T>() where T : Empowerment
	{
		byte index;
		return (T)(IndexesByType.TryGetValue(typeof(T), out index) ? Empowerments[index] : null);
	}

	/// <summary>
	/// Gets the Empowerment instance corresponding to the type. Returns null if no Empowerment with the given type is found.
	/// </summary>
	/// <param name="type">The type ID of the empowerment.</param>
	public static Empowerment GetEmpowerment(byte type)
	{
		if (type >= EmpowermentCount)
		{
			return null;
		}
		return Empowerments[type];
	}

	/// <summary>
	/// Gets the internal ID / type of the Empowerment corresponding to the name. Returns <see cref="P:ThoriumMod.Empowerments.EmpowermentLoader.NotImplementedType" /> if no Empowerment with the given name is found.
	/// </summary>
	/// <param name="name">The internal name of the empowerment.</param>
	public static byte EmpowermentType(string name)
	{
		if (!Indexes.TryGetValue(name, out var index))
		{
			return NotImplementedType;
		}
		return index;
	}

	/// <summary>
	/// Same as the other EmpowermentType, but assumes that the class name and internal name are the same.
	/// </summary>
	/// <typeparam name="T">The Type of the empowerment.</typeparam>
	public static byte EmpowermentType<T>() where T : Empowerment
	{
		if (!IndexesByType.TryGetValue(typeof(T), out var index))
		{
			return NotImplementedType;
		}
		return index;
	}

	/// <summary>
	/// Gets the display name of the empowerment given the type ID.
	/// </summary>
	/// <param name="type">The type ID of the empowerment</param>
	public static LocalizedText GetDisplayName(byte type)
	{
		if (type >= EmpowermentCount)
		{
			type = NotImplementedType;
		}
		return DisplayNames[type];
	}

	/// <summary>
	/// Gets the tooltip of the empowerment given the type ID.
	/// </summary>
	/// <param name="type">The type ID of the empowerment</param>
	public static LocalizedText GetTooltip(byte type)
	{
		if (type >= EmpowermentCount)
		{
			type = NotImplementedType;
		}
		return Tooltips[type];
	}

	/// <summary>
	/// Adds the given Empowerment instance with the provided name.
	/// </summary>
	internal static void AddEmpowerment(Empowerment empowerment)
	{
		string name = ((ModType)empowerment).Name;
		byte id = (empowerment.EmpowermentType = EmpowermentCount);
		Indexes[name] = id;
		Type type = ((object)empowerment).GetType();
		if (IndexesByType.ContainsKey(type))
		{
			IndexesByType[type] = NotImplementedType;
		}
		else
		{
			IndexesByType[type] = id;
		}
		ModTypeLookup<Empowerment>.Register(empowerment);
		Empowerments.Add(id, empowerment);
		EmpowermentsSorted.Add(empowerment);
		if (!Main.dedServ)
		{
			OrbTextures.Add(id, ModContent.Request<Texture2D>(((ModTexturedType)empowerment).Texture, (AssetRequestMode)2));
		}
	}

	internal static IList<Empowerment> Sort(List<Empowerment> empowerments)
	{
		empowerments.Sort((Empowerment e1, Empowerment e2) => EmpowermentOrder.IndexOf(e1.EmpowermentType) - EmpowermentOrder.IndexOf(e2.EmpowermentType));
		return empowerments;
	}

	internal static IList<(byte type, byte level)> Sort(int itemType, List<(byte type, byte level)> empowerments)
	{
		empowerments.Sort(((byte type1, byte level1) c1, (byte type2, byte level2) c2) => EmpowermentOrder.IndexOf(c1.type1) - EmpowermentOrder.IndexOf(c2.type2));
		return empowerments;
	}

	internal static void SetupEmpowerments(ThoriumPlayer thoriumPlayer)
	{
		thoriumPlayer.Empowerments = new EmpowermentData(EmpowermentsSorted);
	}

	/// <summary>
	/// Applies the Empowerment corresponding to the Type to the given target.
	/// </summary>
	/// <typeparam name="T">The Type of the empowerment.</typeparam>
	/// <param name="bard">The player that's applying the empowerment.</param>
	/// <param name="target">The player that's receiving the empowerment.</param>
	/// <param name="level">The level of the empowerment.</param>
	/// <param name="duration">The duration of the empowerment.</param>
	/// <returns>Returns true if the empowerment its successfully applied.</returns>
	internal static bool ApplyEmpowerment<T>(ThoriumPlayer bard, ThoriumPlayer target, byte level, short duration) where T : Empowerment
	{
		if (IndexesByType.TryGetValue(typeof(T), out var index))
		{
			return ApplyEmpowerment(bard, target, index, level, duration);
		}
		return false;
	}

	/// <summary>
	/// Applies the Empowerment corresponding to the typeID to the given target.
	/// </summary>
	/// <param name="bard">The player that's applying the empowerment.</param>
	/// <param name="target">The player that's receiving the empowerment.</param>
	/// <param name="type">The typeID of the empowerment.</param>
	/// <param name="level">The level of the empowerment.</param>
	/// <param name="duration">The duration of the empowerment.</param>
	/// <returns>Returns true if the empowerment its successfully applied.</returns>
	internal static bool ApplyEmpowerment(ThoriumPlayer bard, ThoriumPlayer target, byte type, byte level, short duration)
	{
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		Empowerment empowerment = Empowerments[type];
		EmpowermentTimer empTimer = target.Empowerments.Timers[type];
		byte originalLevel = level;
		ModifyMP3Level(target, empowerment, ref level);
		Player targetPlayer = ((ModPlayer)target).Player;
		bool targetIsMyPlayer = ((Entity)targetPlayer).whoAmI == Main.myPlayer;
		bool num = Main.netMode == 2 || (Main.netMode == 1 && !targetIsMyPlayer);
		if (level > empowerment.MaxLevel)
		{
			level = empowerment.MaxLevel;
		}
		if (!num)
		{
			duration += target.bardBuffReceivedDuration;
		}
		bool upgradeLevel = empTimer.level < level;
		if (num || (upgradeLevel && empTimer.level > 0) || (empTimer.delay == 0 && (upgradeLevel || (empTimer.level == level && empTimer.timer < duration))))
		{
			short delay = (short)Math.Min(duration / 2, 60);
			short realDuration = duration;
			byte realLevel = level;
			empowerment.ModifyApplication(target, ref realLevel, ref realDuration, ref delay);
			empTimer.level = realLevel;
			empTimer.timer = realDuration;
			empTimer.delay = delay;
			if (empTimer.timer > 0 && !target.Empowerments.ActiveEmpowerments.Contains(empTimer.Type))
			{
				target.Empowerments.ActiveEmpowerments.Add(empTimer.Type);
			}
			if (upgradeLevel && empTimer.level != 0 && Main.netMode != 2)
			{
				if (empTimer.level == empowerment.MaxLevel)
				{
					for (int i = 0; i < 5; i++)
					{
						Dust.NewDustDirect(((Entity)targetPlayer).position, ((Entity)targetPlayer).width, ((Entity)targetPlayer).height, 87, (float)Main.rand.Next(-6, 7), (float)Main.rand.Next(-6, 7), 0, default(Color), 1.25f).noGravity = true;
					}
				}
				if ((ThoriumConfigClient.Instance.ShowEmpowermentNotice && targetIsMyPlayer) || (ThoriumConfigClient.Instance.ShowOthersEmpowermentNotice && !targetIsMyPlayer))
				{
					string text = ((object)GetEmpowerment(NotImplementedType).Tooltip).ToString();
					Color color = Color.Gray;
					empowerment.GetCombatText(bard, empTimer.level, ref text, ref color);
					int index = CombatText.NewText(((Entity)targetPlayer).Hitbox, color, text, false, false);
					if (index < 100)
					{
						CombatText ctext = Main.combatText[index];
						ctext.velocity = ((Entity)targetPlayer).velocity + Utils.RotateRandom(-ctext.velocity, 1.5707963705062866) * new Vector2(1.3f, 0.9f);
						ctext.lifeTime += ctext.lifeTime / 2;
					}
				}
			}
			if ((Main.netMode == 1 && !targetIsMyPlayer) || Main.netMode == 0)
			{
				return true;
			}
			ModPacket packet = ((Mod)ThoriumMod.mod).GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)58);
			((BinaryWriter)(object)packet).Write((byte)((Entity)((ModPlayer)bard).Player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)((Entity)targetPlayer).whoAmI);
			((BinaryWriter)(object)packet).Write(type);
			((BinaryWriter)(object)packet).Write(originalLevel);
			((BinaryWriter)(object)packet).Write(duration);
			packet.Send(-1, ((Entity)targetPlayer).whoAmI);
			return true;
		}
		return false;
	}

	internal static void OnHitEmpowerments(Player player, NPC npc, BitsByte netInfo)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		if (!npc.IsHostile())
		{
			return;
		}
		if ((Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer) || Main.netMode == 2)
		{
			ModPacket packet = ((Mod)ThoriumMod.mod).GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)60);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			((BinaryWriter)(object)packet).Write((byte)((Entity)npc).whoAmI);
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(netInfo));
			packet.Send(-1, ((Entity)player).whoAmI);
			if (Main.netMode == 2)
			{
				return;
			}
		}
		Player target = Main.LocalPlayer;
		if (target.dead || (((Entity)target).whoAmI != ((Entity)player).whoAmI && target.hostile && (target.team != player.team || target.team == 0)))
		{
			return;
		}
		ThoriumPlayer bard = player.GetThoriumPlayer();
		float maxRange = 500 + bard.bardRangeBoost;
		if (maxRange <= 0f)
		{
			return;
		}
		maxRange *= maxRange;
		if (((Entity)target).DistanceSQ(((Entity)player).Center) > maxRange)
		{
			return;
		}
		ThoriumPlayer bardTarget = target.GetThoriumPlayer();
		EmpowermentPool empPool = new EmpowermentPool();
		if (bard.armJesterCrimson && Utils.NextFloat(Main.rand) < (float)JestersShirt.EffectChance / 100f)
		{
			empPool.Add(EmpowermentType<LifeRegeneration>(), 1);
		}
		if (bard.armJesterCorruption && Utils.NextFloat(Main.rand) < (float)JestersShirt2.EffectChance / 100f)
		{
			empPool.Add(EmpowermentType<FlatDamage>(), 1);
		}
		bool num = ((BitsByte)(ref netInfo))[0];
		bool isAutoTuned = ((BitsByte)(ref netInfo))[1] && bard.accAutoTunerTimer <= 0;
		bool ornateEffect = num && bard.setOrnate && bard.setOrnateTimer <= 0;
		if (ornateEffect || isAutoTuned)
		{
			EmpowermentData emps = bardTarget.Empowerments;
			EmpowermentPool empPoolCopy = new EmpowermentPool(empPool);
			foreach (byte empType in bardTarget.Empowerments.ActiveEmpowerments)
			{
				Empowerment emp = GetEmpowerment(empType);
				EmpowermentTimer empTimer = emps.Timers[empType];
				if (empTimer.level > 0 && empTimer.fade && (empTimer.level < emp.MaxLevel || empTimer.delay == 0))
				{
					empPoolCopy.Add(empType, empTimer.level);
				}
			}
			if (empPoolCopy.Count == 0)
			{
				return;
			}
			List<(byte, byte)> empList = empPoolCopy.ToList();
			if (ornateEffect)
			{
				int index = Main.rand.Next(empList.Count);
				empPool.Add(empList[index].Item1, 4);
				bard.setOrnateTimer = OrnateHat.SetTriggerInterval * 60;
				empList.RemoveAt(index);
			}
			if (isAutoTuned)
			{
				while (empList.Count > 0)
				{
					var (type, level) = Utils.Next<(byte, byte)>(Main.rand, (IList<(byte, byte)>)empList);
					if (level > 3)
					{
						empList.Remove((type, level));
						continue;
					}
					empPool.Add(type, (byte)(level + 1));
					bard.accAutoTunerTimer = (int)(AutoTuner.CooldownSeconds * 60f);
					break;
				}
				if (empList.Count == 0)
				{
					isAutoTuned = false;
				}
			}
		}
		if (empPool.Count == 0)
		{
			return;
		}
		short duration = (short)((float)(300 + bard.bardBuffDuration) * bard.bardBuffDurationX);
		foreach (var (type2, level2) in (IEnumerable<(byte, byte)>)empPool)
		{
			ApplyEmpowerment(bard, bardTarget, type2, level2, duration);
		}
		if (isAutoTuned)
		{
			SoundEngine.PlaySound(ref SoundID.Item94, (Vector2?)((Entity)npc).Center, (SoundUpdateCallback)null);
			int numDusts = 40;
			for (int i = 0; i < numDusts; i++)
			{
				Vector2 offset = Utils.RotatedBy(-Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f) / (float)numDusts), default(Vector2)), (double)Utils.ToRotation(((Entity)npc).velocity), default(Vector2));
				Dust obj = Dust.NewDustPerfect(((Entity)npc).Center + offset * 30f, 89, (Vector2?)(offset * 3f), 0, default(Color), 1f);
				obj.scale = 1f;
				obj.noGravity = true;
				Dust obj2 = Dust.NewDustPerfect(((Entity)npc).Center + offset * 20f, 87, (Vector2?)(offset * 3f), 0, default(Color), 1f);
				obj2.scale = 1f;
				obj2.noGravity = true;
				Dust obj3 = Dust.NewDustPerfect(((Entity)npc).Center + offset * 10f, 90, (Vector2?)(offset * 3f), 0, default(Color), 1f);
				obj3.scale = 1f;
				obj3.noGravity = true;
			}
		}
	}

	internal static void UpdateEmpowerments(ThoriumPlayer thoriumPlayer, EmpowermentData data)
	{
		data.Update();
		foreach (EmpowermentTimer timer in data.Timers.Values)
		{
			byte level = timer.level;
			if (level > 0)
			{
				Empowerments[timer.Type].Update(thoriumPlayer, level);
				GlobalUpdate(thoriumPlayer, level);
			}
		}
	}

	internal static void ModifyMP3Level(ThoriumPlayer thoriumPlayer, Empowerment empowerment, ref byte level)
	{
		thoriumPlayer.musicPlayerLevels.TryGetValue(empowerment.InstrumentType, out var value);
		level = (byte)(level + value);
	}

	private static void GlobalUpdate(ThoriumPlayer thoriumPlayer, int level)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Player player = ((ModPlayer)thoriumPlayer).Player;
		if (thoriumPlayer.setShootingStar)
		{
			ref StatModifier damage = ref player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage += (float)ShootingStarHat.SetSymphonicDamageBonus / 100f;
			thoriumPlayer.inspirationRegenBonus += (float)ShootingStarHat.SetInspirationRegenBonus / 100f;
		}
		if (thoriumPlayer.accHeadset)
		{
			player.moveSpeed += (float)Headset.MovementSpeed / 100f;
			player.GetAttackSpeed((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += (float)Headset.AttackSpeed / 100f;
		}
	}

	internal static void UpdateDeadEmpowerments(EmpowermentData data)
	{
		foreach (EmpowermentTimer value in data.Timers.Values)
		{
			byte num = (value.level = 0);
			short timer = num;
			value.delay = num;
			value.percent = (value.timer = timer);
		}
		data.ActiveEmpowerments.Clear();
	}
}
