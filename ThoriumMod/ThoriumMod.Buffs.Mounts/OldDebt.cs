using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Mounts;
using ThoriumMod.Projectiles.Boss;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs.Mounts;

public class OldDebt : ModBuff
{
	public static readonly int DamageReduction = 10;

	public int timer;

	public override void SetStaticDefaults()
	{
		Main.buffNoTimeDisplay[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Main.buffNoSave[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		player.mount.SetMount(ModContent.MountType<ThunderMount>(), player, false);
		player.buffTime[buffIndex] = 10;
		player.GetThoriumPlayer().thoriumEndurance += (float)DamageReduction / 100f;
		player.noFallDmg = true;
		timer++;
		if (timer < 0)
		{
			return;
		}
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (((Entity)player).DistanceSQ(((Entity)npc).Center) < 1000000f && npc.CanBeChasedBy((object)null, false))
			{
				index = i;
			}
		}
		if (index != -1)
		{
			NPC target = Main.npc[index];
			if (Collision.CanHit(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ((Entity)target).position, ((Entity)target).width, ((Entity)target).height))
			{
				float speed = 15f;
				Vector2 vector = ((Entity)target).Center - ((Entity)player).Center;
				float mag = ((Vector2)(ref vector)).Length();
				if (mag > speed)
				{
					mag = speed / mag;
					vector *= mag;
				}
				int direction = ((((Entity)player).direction == 1) ? 4 : (-4));
				for (int u = 0; u < 15; u++)
				{
					Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width + direction, ((Entity)player).height, 15, (float)Main.rand.Next(-10, 10), (float)Main.rand.Next(-10, 10), 0, default(Color), 1.5f).noGravity = true;
				}
				Projectile obj = Projectile.NewProjectileDirect(player.GetSource_Buff(buffIndex), new Vector2(((Entity)player).Center.X + (float)direction, ((Entity)player).Center.Y), vector, ModContent.ProjectileType<GrandThunderBirdZap>(), 100, 3f, ((Entity)player).whoAmI, 0f, 0f, 0f);
				obj.friendly = true;
				obj.hostile = false;
			}
		}
		timer = -30;
	}
}
