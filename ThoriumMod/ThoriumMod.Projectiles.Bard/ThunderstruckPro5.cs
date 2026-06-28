using Microsoft.Xna.Framework;

namespace ThoriumMod.Projectiles.Bard;

public class ThunderstruckPro5 : ThunderstruckPro2
{
	public override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
	}
}
