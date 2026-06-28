using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Donate;

public class ScytheofUndoingPlayer : ModPlayer
{
	public bool Held => ((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<ScytheofUndoing>();

	public bool Inventory => ((ModPlayer)this).Player.HasItem(ModContent.ItemType<ScytheofUndoing>());

	public override void OnEnterWorld()
	{
		if (Inventory)
		{
			ScytheofUndoingSystem.OnEnterWorld(((ModPlayer)this).Player);
		}
	}

	public override void OnHitNPCWithProj(Projectile proj, NPC target, HitInfo hit, int damageDone)
	{
		if (!ScytheofUndoing.IsProjForMessage(proj.type))
		{
			return;
		}
		bool isHostile = target.IsHostile();
		if (!((Entity)target).active && isHostile && !target.IsBossOrRelated())
		{
			ScytheofUndoingSystem.TryCreate(((ModPlayer)this).Player, ScytheofUndoingMessageSource.EnemyKill);
			return;
		}
		ScytheofUndoingMessageSource? source = null;
		if (target.type == 488)
		{
			source = ScytheofUndoingMessageSource.AttackingDummy;
		}
		else if (target.IsBossOrRelated())
		{
			source = ScytheofUndoingMessageSource.AttackingBoss;
		}
		else if (isHostile)
		{
			source = ScytheofUndoingMessageSource.Attacking;
		}
		if (source.HasValue)
		{
			ScytheofUndoingSystem.TryCreate(((ModPlayer)this).Player, source.Value);
		}
	}

	public override void PostBuyItem(NPC vendor, Item[] shopInventory, Item item)
	{
		if (Inventory)
		{
			ScytheofUndoingSystem.TryCreate(((ModPlayer)this).Player, ScytheofUndoingMessageSource.BuyItem);
		}
	}
}
