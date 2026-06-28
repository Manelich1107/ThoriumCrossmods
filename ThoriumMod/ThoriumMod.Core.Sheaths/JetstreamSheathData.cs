using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Core.Sheaths;

public class JetstreamSheathData : SheathData
{
	public static readonly int SlashCount = 4;

	public override SoundStyle? HitSound => SoundID.Item71;

	public override float DamageMultiplier => 2.5f;

	public override int HitDustType => 235;

	public override int DustType => 235;

	public override int DustAlpha => 0;

	public override float DustScale => 1.5f;

	protected override void OnHit(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (hitCount == 0)
		{
			Vector2 center = ((Entity)player).Center + new Vector2((float)(((Entity)player).direction * 10 * 16), 0f);
			float radius = 320f;
			JetstreamSheathChainEntitySource jetstreamSheathChainEntitySource = new JetstreamSheathChainEntitySource((Entity)(object)player, (Entity)(object)target, center, radius, ((Entity)target).whoAmI);
			int damage = ((HitInfo)(ref hit)).SourceDamage;
			int slashChainType = ModContent.ProjectileType<JetstreamSheathChainPro>();
			Projectile.NewProjectile((IEntitySource)(object)jetstreamSheathChainEntitySource, ((Entity)target).Center, Vector2.Zero, slashChainType, damage, 0f, ((Entity)player).whoAmI, 0f, 0f, 0f);
		}
	}
}
