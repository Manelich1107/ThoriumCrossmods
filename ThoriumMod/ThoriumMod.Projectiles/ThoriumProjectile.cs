using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public abstract class ThoriumProjectile : ModProjectile
{
	public int fadeOutTime;

	public int fadeOutSpeed;

	public int fadeInTime;

	public int fadeInSpeed;

	public int spawnedTimeLeft;

	public int tileBounceStyle;

	public float xRotationSpeed;

	public bool forwardRotation;

	public float rotationOffset = (float)Math.PI / 2f;

	public bool hoverProjectile;

	public bool hoverProjectileState;

	public int hoverProjectileAmount;

	public bool isThrowerCaltrop = true;

	public int lifeStealHealer;

	public int lifeSteal;

	public void NetHitNPCEffect(NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (Sets.NeedsUUID[((ModProjectile)this).Projectile.type] && (Main.netMode == 2 || (Main.netMode == 1 && ((ModProjectile)this).Projectile.owner == Main.myPlayer)))
		{
			ModPacket packet = ((ModType)this).Mod.GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)63);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(((ModProjectile)this).Projectile.type);
			((BinaryWriter)(object)packet).Write((byte)((ModProjectile)this).Projectile.owner);
			((BinaryWriter)(object)packet).Write7BitEncodedInt(((ModProjectile)this).Projectile.identity);
			((BinaryWriter)(object)packet).Write((byte)((Entity)target).whoAmI);
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(netInfo));
			((BinaryWriter)(object)packet).Write(BitsByte.op_Implicit(netInfo2));
			packet.Send(-1, ((ModProjectile)this).Projectile.owner);
			if (Main.netMode == 2)
			{
				return;
			}
		}
		HitNPCEffect(target, netInfo, netInfo2);
	}

	public virtual void HitNPCEffect(NPC target, BitsByte netInfo, BitsByte netInfo2)
	{
	}
}
