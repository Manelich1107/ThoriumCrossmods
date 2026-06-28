using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class PurifiersCap : ThoriumItem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_BoringSetup_2 _003C0_003E__On_PlayerDrawSet_BoringSetup_2;
	}

	public static readonly Color SkinColorOverride = Color.White;

	public static readonly Color HairColorOverride = new Color(17, 17, 17);

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_PlayerDrawSet_BoringSetup_2;
		if (obj == null)
		{
			hook_BoringSetup_2 val = On_PlayerDrawSet_BoringSetup_2;
			_003C_003EO._003C0_003E__On_PlayerDrawSet_BoringSetup_2 = val;
			obj = (object)val;
		}
		On_PlayerDrawSet.BoringSetup_2 += (hook_BoringSetup_2)obj;
	}

	private static void On_PlayerDrawSet_BoringSetup_2(orig_BoringSetup_2 orig, ref PlayerDrawSet self, Player player, List<DrawData> drawData, List<int> dust, List<int> gore, Vector2 drawPosition, float shadowOpacity, float rotation, Vector2 rotationOrigin)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!player.GetThoriumPlayer().setVanityPurifier)
		{
			orig.Invoke(ref self, player, drawData, dust, gore, drawPosition, shadowOpacity, rotation, rotationOrigin);
			return;
		}
		Color oldSkinColor = player.skinColor;
		Color oldHairColor = player.hairColor;
		try
		{
			player.skinColor = SkinColorOverride;
			player.hairColor = HairColorOverride;
			orig.Invoke(ref self, player, drawData, dust, gore, drawPosition, shadowOpacity, rotation, rotationOrigin);
		}
		finally
		{
			player.skinColor = oldSkinColor;
			player.hairColor = oldHairColor;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.DrawHatHair[((ModItem)this).Item.headSlot] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 18;
		((Entity)((ModItem)this).Item).height = 18;
		((ModItem)this).Item.value = Item.sellPrice(0, 10, 0, 0);
		((ModItem)this).Item.rare = DonatorRarity.Get(5);
		((ModItem)this).Item.vanity = true;
	}

	public override bool IsVanitySet(int head, int body, int legs)
	{
		if (body == EquipLoader.GetEquipSlot(((ModType)this).Mod, "PurifiersUniform", (EquipType)1))
		{
			return legs == EquipLoader.GetEquipSlot(((ModType)this).Mod, "PurifiersCleats", (EquipType)2);
		}
		return false;
	}

	public override void UpdateVanitySet(Player player)
	{
		player.GetThoriumPlayer().setVanityPurifier = true;
	}
}
