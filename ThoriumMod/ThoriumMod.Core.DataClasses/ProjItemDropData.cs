using System;
using Terraria;
using Terraria.Localization;

namespace ThoriumMod.Core.DataClasses;

/// <summary>
/// A data class containing information about the item drop from a destroyed projectile
/// </summary>
/// <param name="itemType">The item type to drop</param>
/// <param name="chance">Chance to drop the item given the special condition</param>
/// <param name="dropContext">The context in which an item should be dropped</param>
/// <param name="dropCondition">Any special condition tied to the projectile state. null for "true"</param>
/// <param name="nPCDropCondition">Any bonus condition tied to the NPC state, exclusive for OnHitNPC dropContext. null for "true"<para>dropCondition is checked prior still</para></param>
/// <param name="postDropAction">Gets invoked after dropping the item</param>
/// <param name="postNPCDropAction">Gets invoked after dropping the item, NPC version for OnHitNPC dropContext</param>
public record ProjItemDropData(int itemType, float chance = 1f, DropContext dropContext = DropContext.Kill, Func<Projectile, bool> dropCondition = null, Func<NPC, bool> nPCDropCondition = null, Action<Projectile> postDropAction = null, Action<NPC> postNPCDropAction = null)
{
	/// <summary>
	/// Checks if the item can drop. Rolls the chance aswell. Checks for onHitNPCDropCondition if the dropContext is OnHitNPC
	/// </summary>
	/// <param name="projectile">The projectile to spawn this from</param>
	/// <param name="npc">The NPC that it hit</param>
	public bool CanDropItem(Projectile projectile, NPC npc)
	{
		if (CanDropItem(projectile) && dropContext.HasFlag(DropContext.OnHitNPC))
		{
			return nPCDropCondition?.Invoke(npc) ?? true;
		}
		return false;
	}

	/// <summary>
	/// Checks if the item can drop. Rolls the chance aswell
	/// </summary>
	/// <param name="projectile">The projectile to spawn this from</param>
	public bool CanDropItem(Projectile projectile)
	{
		if (itemType > 0)
		{
			Func<Projectile, bool> func = dropCondition;
			if (func == null || func(projectile))
			{
				if (!(chance >= 1f))
				{
					return Utils.NextFloat(Main.rand) < chance;
				}
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Spawns the item associated with this data. Invokes postDropAction. Invokes postNPCDropAction for OnHitNPC dropContext
	/// </summary>
	/// <param name="projectile">The projectile</param>
	/// <param name="npc">The npc it hit</param>
	public void DropItem(Projectile projectile, NPC npc)
	{
		DropItem(projectile);
		if (dropContext.HasFlag(DropContext.OnHitNPC))
		{
			postNPCDropAction?.Invoke(npc);
		}
	}

	/// <summary>
	/// Spawns the item associated with this data. Invokes postDropAction
	/// </summary>
	/// <param name="projectile">The projectile</param>
	public void DropItem(Projectile projectile)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		int index = Item.NewItem(((Entity)projectile).GetSource_DropAsItem((string)null), projectile.getRect(), itemType, 1, false, 0, false, false);
		if (Main.netMode == 1 && index >= 0)
		{
			NetMessage.SendData(21, -1, -1, (NetworkText)null, index, 1f, 0f, 0f, 0, 0, 0);
		}
		postDropAction?.Invoke(projectile);
	}
}
