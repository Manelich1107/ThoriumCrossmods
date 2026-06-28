using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.PetPreviewHandler;

public class PetPreviewSystem : ModSystem
{
	public delegate int[] ForcePetProjectileDelegate(Player player, Item item);

	private delegate Projectile CreatePetProjectileDummyDelegate(int projectileId);

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_PreparePetProjectiles _003C0_003E__On_UICharacter_PreparePetProjectiles;
	}

	private static Dictionary<int, List<(int, bool)>> MainProjToProjs { get; set; }

	private static Dictionary<int, ForcePetProjectileDelegate> ItemToForceProjs { get; set; }

	private static FieldInfo PetProjectilesField { get; set; }

	private static FieldInfo PlayerField { get; set; }

	private static MethodInfo CreatePetProjectileDummyMethod { get; set; }

	public override void OnModLoad()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		MainProjToProjs = new Dictionary<int, List<(int, bool)>>();
		ItemToForceProjs = new Dictionary<int, ForcePetProjectileDelegate>();
		Type? typeFromHandle = typeof(UICharacter);
		PetProjectilesField = typeFromHandle.GetField("_petProjectiles", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		PlayerField = typeFromHandle.GetField("_player", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		CreatePetProjectileDummyMethod = typeFromHandle.GetMethod("PreparePetProjectiles_CreatePetProjectileDummy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		object obj = _003C_003EO._003C0_003E__On_UICharacter_PreparePetProjectiles;
		if (obj == null)
		{
			hook_PreparePetProjectiles val = On_UICharacter_PreparePetProjectiles;
			_003C_003EO._003C0_003E__On_UICharacter_PreparePetProjectiles = val;
			obj = (object)val;
		}
		On_UICharacter.PreparePetProjectiles += (hook_PreparePetProjectiles)obj;
	}

	public override void Unload()
	{
		MainProjToProjs = null;
		ItemToForceProjs = null;
		PetProjectilesField = null;
		PlayerField = null;
		CreatePetProjectileDummyMethod = null;
	}

	/// <summary>
	/// If <paramref name="item" /> is equipped on the player, force override the pet projectile via <paramref name="gen" />, even if it doesn't exist.
	/// </summary>
	public static void ForceProjs(int item, ForcePetProjectileDelegate gen)
	{
		ItemToForceProjs[item] = gen;
	}

	/// <summary>
	/// <paramref name="proj" /> will appear alongside <paramref name="mainProj" /> (via <see cref="F:Terraria.ID.ProjectileID.Sets.CharacterPreviewAnimations" />)
	/// <br /><paramref name="behind" /> dictates if <paramref name="proj" /> should appear behind or infront of <paramref name="mainProj" />
	/// </summary>
	public static void AddToMainProj(int mainProj, int proj, bool behind = true)
	{
		if (mainProj != proj)
		{
			if (!MainProjToProjs.ContainsKey(mainProj))
			{
				MainProjToProjs[mainProj] = new List<(int, bool)>();
			}
			MainProjToProjs[mainProj].Add((proj, behind));
		}
	}

	private static void On_UICharacter_PreparePetProjectiles(orig_PreparePetProjectiles orig, UICharacter self)
	{
		orig.Invoke(self);
		try
		{
			ForceRegisterProjs(self);
			RegisterSecondaryProjs(self);
		}
		catch
		{
			((Mod)ThoriumMod.mod).Logger.Warn((object)"Error during On_UICharacter_PreparePetProjectiles");
		}
	}

	private static void ForceRegisterProjs(UICharacter self)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (ItemToForceProjs.Count == 0)
		{
			return;
		}
		Player _player = (Player)PlayerField.GetValue(self);
		if (((BitsByte)(ref _player.hideMisc))[0])
		{
			return;
		}
		Item item = _player.miscEquips[0];
		if (!item.IsAir && ItemToForceProjs.TryGetValue(item.type, out var gen))
		{
			CreatePetProjectileDummyDelegate CreatePetProjectileDummy = CreatePetProjectileDummyMethod.CreateDelegate<CreatePetProjectileDummyDelegate>(self);
			IEnumerable<Projectile> projs = from t in gen(_player, item)
				select CreatePetProjectileDummy(t);
			PetProjectilesField.SetValue(self, projs.ToArray());
		}
	}

	private static void RegisterSecondaryProjs(UICharacter self)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (MainProjToProjs.Count == 0)
		{
			return;
		}
		Projectile[] _petProjectiles = (Projectile[])PetProjectilesField.GetValue(self);
		if (_petProjectiles.Length == 0)
		{
			return;
		}
		_ = (Player)PlayerField.GetValue(self);
		Projectile main = _petProjectiles[0];
		if (!MainProjToProjs.TryGetValue(main.type, out var pets) || pets.Count == 0)
		{
			return;
		}
		List<Projectile> list = _petProjectiles.ToList();
		CreatePetProjectileDummyDelegate CreatePetProjectileDummy = CreatePetProjectileDummyMethod.CreateDelegate<CreatePetProjectileDummyDelegate>(self);
		int index = 0;
		foreach (var pet in pets)
		{
			index++;
			Projectile proj = CreatePetProjectileDummy(pet.Item1);
			((Entity)proj).whoAmI = index;
			if (pet.Item2)
			{
				list.Insert(0, proj);
			}
			else
			{
				list.Add(proj);
			}
		}
		PetProjectilesField.SetValue(self, list.ToArray());
	}
}
