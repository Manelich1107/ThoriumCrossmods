using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Projectiles;

namespace ThoriumMod.Core.Sheaths;

public class WrithingSheathData : SheathData
{
	public static readonly int VoidBladeCount = 8;

	public override float DamageMultiplier => 8f;

	public override SoundStyle? HitSound => SoundID.Item43;

	public override int HitDustType => ModContent.DustType<VoidHeartDust>();

	public override int DustType => 173;

	public override int DustAlpha => 255;

	public override float DustScale => 1.5f;

	public override bool PreApplyDamageFormula(Player player, NPC target, ref HitModifiers modifiers, int hitCount)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (hitCount == 0)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
			ref StatModifier critDamage = ref modifiers.CritDamage;
			critDamage -= 1f;
		}
		return false;
	}

	protected override void OnHit(Player player, NPC target, HitInfo hit, int damageDone, int hitCount)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (hitCount == 0)
		{
			IEntitySource source = ((Entity)player).GetSource_OnHit((Entity)(object)target, (string)null);
			int voidBladeType = ModContent.ProjectileType<WrithingSheathPro>();
			int damage = ((HitInfo)(ref hit)).SourceDamage / VoidBladeCount;
			int targetWhoAmI = ((Entity)target).whoAmI;
			for (int k = 0; k < VoidBladeCount; k++)
			{
				Projectile.NewProjectile(source, ((Entity)player).Center.X + (float)(-40 * ((Entity)player).direction) + (float)Main.rand.Next(-45, 46), ((Entity)player).Center.Y - (float)Main.rand.Next(-10, 51), 0f, 0f, voidBladeType, damage, 1f, ((Entity)player).whoAmI, (float)targetWhoAmI, 0f, 0f);
			}
		}
	}
}
