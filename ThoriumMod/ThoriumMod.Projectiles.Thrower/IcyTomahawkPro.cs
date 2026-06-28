using Terraria;

namespace ThoriumMod.Projectiles.Thrower;

public class IcyTomahawkPro : TomahawkProBase
{
	public override int DustType => 37;

	public override int DustAlpha => 125;

	public override float DustScale => 1f;

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (Utils.NextBool(Main.rand, 2))
		{
			target.AddBuff(44, 30, false);
		}
	}
}
