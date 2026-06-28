using Terraria;

namespace ThoriumMod.Projectiles;

public class GhastlyEffect2 : GhastlyEffect
{
	public override int DustType => 15;

	public override float Rotation => -0.01f;

	public override void SafeAI(Entity target)
	{
		if (flyOut < 40)
		{
			flyOut += 4;
		}
	}

	public override void ModifyDust(Dust dust)
	{
		base.ModifyDust(dust);
		dust.scale = 1f;
		dust.alpha = 200;
	}
}
