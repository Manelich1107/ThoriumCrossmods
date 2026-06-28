using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.NPCs;

namespace ThoriumMod.Projectiles;

public class GraniteEradicatorArm : TentacleArmBase
{
	public override int AttachedType => ModContent.NPCType<GraniteEradicator>();

	public override float MaxAngleSpeed => 0.05f;

	public override float MinLength => 25f;

	public override float MaxLength => 75f;

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		if (Main.expertMode && Utils.NextBool(Main.rand, 3))
		{
			target.AddBuff(ModContent.BuffType<GraniteSurge>(), 300, false, false);
		}
	}

	public override Color? GetSegmentColor(Vector2 pos, int segmentIndex, int segmentCount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (segmentIndex == segmentCount)
		{
			return base.GetSegmentColor(pos, segmentIndex, segmentCount);
		}
		return Color.White;
	}

	public override void ModifyArmCut(Vector2 armStretch, ref float amountToCut, ref bool playSound)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		amountToCut = base.Length;
		for (int k = 0; k < 15; k++)
		{
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position + armStretch, 1, 1, 240, 0f, -1f, 0, default(Color), 1f);
			obj.velocity *= 1.5f;
			obj.noGravity = true;
		}
	}
}
