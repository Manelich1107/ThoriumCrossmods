using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class CyberneticSphereBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		player.mount.SetMount(ModContent.MountType<CyberneticSphereMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.transformCyberneticSphere = true;
		thoriumPlayer.transformation = true;
		player.noFallDmg = true;
		Vector2 newPositionU = ((Entity)player).position;
		Vector2 newPositionR = ((Entity)player).position;
		Vector2 newPositionL = ((Entity)player).position;
		newPositionU.Y = ((Entity)player).Center.Y - (float)((Entity)player).height - 8f;
		newPositionR.X = ((Entity)player).Center.X + (float)((Entity)player).width - 6f;
		newPositionL.X = ((Entity)player).Center.X - (float)((Entity)player).width + 6f;
		if (Collision.SolidCollision(newPositionU, ((Entity)player).width, ((Entity)player).height) && !Collision.SolidCollision(((Entity)player).position, ((Entity)player).width, ((Entity)player).height + 4) && ((!Collision.SolidCollision(newPositionR, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == 1) || (!Collision.SolidCollision(newPositionL, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == -1)))
		{
			((Entity)player).velocity.Y = -5f;
		}
		if (Collision.SolidCollision(newPositionR, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == 1)
		{
			((Entity)player).velocity.X = 2f;
		}
		if (Collision.SolidCollision(newPositionL, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == -1)
		{
			((Entity)player).velocity.X = -2f;
		}
	}
}
