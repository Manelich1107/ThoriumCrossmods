using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.Textures;

[Autoload(/*Could not decode attribute arguments.*/)]
public class SharedTextureSystem : ModSystem
{
	private static Asset<Texture2D> buffProgressBar;

	public override void Load()
	{
		buffProgressBar = ((ModType)this).Mod.Assets.Request<Texture2D>("Buffs/BuffProgressBar_Texture", (AssetRequestMode)2);
	}

	public override void Unload()
	{
		buffProgressBar = null;
	}

	/// <summary>
	/// Draws a progress bar below the buff
	/// </summary>
	public static void DrawBuffProgressBar(SpriteBatch spriteBatch, BuffDrawParams drawParams, float percent)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = buffProgressBar.Value;
		Rectangle frame = Utils.Frame(texture, 1, 3, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector(drawParams.Position.X + 16f, drawParams.Position.Y + 40f);
		frame.Y = 0;
		spriteBatch.Draw(texture, position, (Rectangle?)frame, drawParams.DrawColor, 0f, origin, 1f, (SpriteEffects)0, 0f);
		bool max = percent >= 1f;
		int fill = (int)((float)texture.Width * percent);
		frame.Width = fill;
		frame.Y = (max ? (frame.Height * 2) : frame.Height);
		spriteBatch.Draw(texture, position, (Rectangle?)frame, drawParams.DrawColor, 0f, origin, 1f, (SpriteEffects)0, 0f);
	}
}
