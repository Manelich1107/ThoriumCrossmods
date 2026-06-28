using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Core.Sheaths;

public class GardenersSheathData : SheathData
{
	public override float DamageMultiplier => 12f;

	public override float MultihitPenalty => 0.33f;

	public override int HitDustType => 107;

	public override int DustType => 107;

	public override int DustAlpha => 0;

	public override float DustScale => 1.35f;

	protected override void OnHit(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (hitCount == 0)
		{
			IEntitySource source_OnHit = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
			Vector2 mouse = player.GetMousePositionLineOfSight();
			player.DoSpecialTeleport(mouse, ThoriumTeleportType.GardenersSheath, broadcast: true);
			Projectile.NewProjectile(source_OnHit, ((Entity)player).Center, Vector2.Zero, ModContent.ProjectileType<GardenersSheathPro>(), damageDone / 2, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}
}
