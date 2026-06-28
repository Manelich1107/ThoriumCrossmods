using FargowiltasSouls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Items;

namespace ThoriumRework.FargoAccessoryEffects;

[ExtendsFromMod(new string[] { "FargowiltasSouls" })]
[JITWhenModsEnabled(new string[] { "FargowiltasSouls" })]
public class StarScoutReticle : AccessoryEffect
{
	private bool[] dash = new bool[255];

	public override Header ToggleHeader => (Header)(object)Header.GetHeader<ValkyrienSkyStone>();

	public override int ToggleItemType => ModContent.ItemType<global::ThoriumRework.Items.StarScoutReticle>();

	public override void PostUpdateEquips(Player player)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		bool nerf = false;
		if (player.dashType == 0)
		{
			player.dashType = 2;
			player.eocDash = 0;
			nerf = true;
		}
		if (FargoExtensionMethods.FargoSouls(player).IsInADashState == dash[((Entity)player).whoAmI])
		{
			return;
		}
		if (!dash[((Entity)player).whoAmI])
		{
			Vector2 oldPos = ((Entity)player).Center;
			Vector2 vector = ((Entity)player).position;
			Vector2 velocity = ((Entity)player).velocity;
			for (int i = 0; i < 150; i++)
			{
				velocity = Utils.SafeNormalize(oldPos + ((Entity)player).velocity * 16f - (vector + ((Entity)player).Size / 2f), Vector2.Zero) * 12f;
				Vector2 value = Collision.TileCollision(vector, velocity, ((Entity)player).width, ((Entity)player).height, true, true, (int)player.gravDir);
				vector += value;
			}
			player.Teleport(vector, -1, 0);
			if (nerf)
			{
				((Entity)player).velocity = ((Entity)player).velocity * 0.5f;
			}
			NetMessage.SendData(65, -1, -1, (NetworkText)null, 0, (float)((Entity)player).whoAmI, vector.X, vector.Y, -1, 0, 0);
			for (int j = 0; (float)j < Vector2.Distance(oldPos, ((Entity)player).Center) / 16f; j++)
			{
				int d = Dust.NewDust(((Entity)player).position + (oldPos - ((Entity)player).Center) + Vector2.Normalize(((Entity)player).velocity) * (float)j / ((Vector2)(ref ((Entity)player).velocity)).Length() * (nerf ? 8f : 16f) * 16f, ((Entity)player).width, ((Entity)player).height, 278, 0f, 0f, 0, new Color(189, 48, 255), 1.3f);
				Main.dust[d].velocity = ((Entity)player).velocity * (nerf ? 2f : 1f);
				Main.dust[d].noGravity = true;
				Main.dust[d].shader = GameShaders.Armor.GetSecondaryShader(player.cFace, player);
			}
			SoundEngine.PlaySound(ref SoundID.Item8, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		}
		dash[((Entity)player).whoAmI] = FargoExtensionMethods.FargoSouls(player).IsInADashState;
	}
}
