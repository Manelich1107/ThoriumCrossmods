using Terraria;

namespace ThoriumMod.Projectiles;

public class DevilEffect2 : DevilEffect
{
	public override string Texture => "ThoriumMod/Empty";

	public override float Rotation => 0.05f;

	public override void ModifyDust(Dust dust)
	{
		base.ModifyDust(dust);
		dust.scale = 1f;
	}

	public override void SafeAI(Entity target)
	{
		if (flyOut < 40)
		{
			flyOut += 4;
		}
	}
}
