using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.Riffs;

public class ScourgesFretsWormFrontLayer : ModSystem
{
	public override void Load()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		On_Main.DrawPlayers_AfterProjectiles += new hook_DrawPlayers_AfterProjectiles(DrawWormFrontLayer);
	}

	public override void Unload()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		On_Main.DrawPlayers_AfterProjectiles -= new hook_DrawPlayers_AfterProjectiles(DrawWormFrontLayer);
	}

	private void DrawWormFrontLayer(orig_DrawPlayers_AfterProjectiles orig, Main self)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		orig.Invoke(self);
		Main.spriteBatch.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		Projectile[] projectile = Main.projectile;
		foreach (Projectile p in projectile)
		{
			if (((Entity)p).active && p.type == ModContent.ProjectileType<ScourgesFretsWorm>() && p.ModProjectile is ScourgesFretsWorm worm)
			{
				worm.DrawBelowPlayer(Main.spriteBatch);
			}
		}
		Main.spriteBatch.End();
	}
}
