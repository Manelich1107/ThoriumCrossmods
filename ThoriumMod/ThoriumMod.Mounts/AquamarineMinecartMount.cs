using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;

namespace ThoriumMod.Mounts;

internal class AquamarineMinecartMount : ModMount
{
	public override void SetStaticDefaults()
	{
		Sets.Cart[((ModMount)this).Type] = true;
		Sets.FacePlayersVelocity[((ModMount)this).Type] = true;
		Mount.SetAsMinecart(((ModMount)this).MountData, ModContent.BuffType<AquamarineMinecartBuff>(), ((ModMount)this).MountData.frontTexture, 0, 0);
		((ModMount)this).MountData.spawnDust = 213;
	}

	public override void UpdateEffects(Player player)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.NextBool(Main.rand, 10))
		{
			Vector2 vector = Utils.NextVector2Square(Main.rand, -1f, 1f) * new Vector2(22f, 10f);
			Vector2 vector2 = new Vector2(0f, 10f) * player.Directions;
			Vector2 pos = ((Entity)player).Center + vector2 + vector;
			pos = player.RotatedRelativePoint(pos, false, true);
			Dust obj = Dust.NewDustPerfect(pos, 92, (Vector2?)null, 0, default(Color), 1f);
			obj.noGravity = true;
			obj.fadeIn = 0.6f;
			obj.scale = 0.4f;
			obj.velocity *= 0.25f;
			obj.shader = GameShaders.Armor.GetSecondaryShader(player.cMinecart, player);
		}
	}
}
