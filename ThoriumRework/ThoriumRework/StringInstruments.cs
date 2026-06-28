using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ThoriumRework;

public class StringInstruments : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstatiation)
	{
		Mod thorium = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium))
		{
			ModItem modItem = item.ModItem;
			if (((modItem != null) ? ((ModType)modItem).Mod.Name : null) == "ThoriumMod" && item.type != thorium.Find<ModItem>("GrandPiano").Type && thorium.Call(new object[2] { "IsBardWeapon", item }) is (bool, byte) { Item1: not false, Item2: 3 })
			{
				return true;
			}
		}
		return false;
	}

	public override void SetDefaults(Item item)
	{
		Mod thorium = ModLoader.GetMod("ThoriumMod");
		if (item.type == thorium.Find<ModItem>("Nocturne").Type || item.type == thorium.Find<ModItem>("ScholarsHarp").Type || item.type == thorium.Find<ModItem>("SirensLyre").Type)
		{
			if (ModLoader.HasMod("Look"))
			{
				item.holdStyle = 0;
			}
		}
		else
		{
			item.holdStyle = 5;
			item.useStyle = 12;
		}
	}

	public override void HoldItemFrame(Item item, Player player)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		Mod thorium = ModLoader.GetMod("ThoriumMod");
		if (item.type == thorium.Find<ModItem>("Nocturne").Type || item.type == thorium.Find<ModItem>("ScholarsHarp").Type || item.type == thorium.Find<ModItem>("SirensLyre").Type)
		{
			if (ModLoader.HasMod("Look") && player.compositeFrontArm.enabled && player.itemAnimation > 0)
			{
				float attackTime = (float)player.itemAnimation / (float)player.itemAnimationMax;
				player.compositeFrontArm.stretch = (CompositeArmStretchAmount)((attackTime > 0.66f || attackTime < 0.33f) ? 3 : 2);
				player.compositeFrontArm.rotation -= attackTime * ((float)Math.PI / 4f) * 0.1f * (float)((Entity)player).direction * player.gravDir;
			}
		}
		else
		{
			Vector2 holdOffset = default(Vector2);
			((Vector2)(ref holdOffset))._002Ector(-12f, 12f);
			if (item.type == thorium.Find<ModItem>("AcousticGuitar").Type || item.type == thorium.Find<ModItem>("Calaveras").Type || item.type == thorium.Find<ModItem>("SkywareLute").Type || item.type == thorium.Find<ModItem>("YewWoodLute").Type)
			{
				((Vector2)(ref holdOffset))._002Ector(-8f, 8f);
			}
			player.itemLocation += holdOffset * player.Directions;
		}
	}

	public override void UseItemFrame(Item item, Player player)
	{
		((GlobalItem)this).HoldItemFrame(item, player);
	}
}
