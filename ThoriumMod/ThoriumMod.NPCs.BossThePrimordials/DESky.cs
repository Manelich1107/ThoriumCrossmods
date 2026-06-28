using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.ModLoader;

namespace ThoriumMod.NPCs.BossThePrimordials;

public class DESky : CustomSky
{
	private bool isActive;

	private float intensity;

	private bool pulseShift;

	private int pulseAmount;

	public override void Update(GameTime gameTime)
	{
		if (isActive && intensity < 0.2f)
		{
			intensity += 0.02f;
		}
		else if (!isActive && intensity > 0f)
		{
			intensity -= 0.02f;
		}
		if (!pulseShift)
		{
			pulseAmount++;
			if (pulseAmount >= 175)
			{
				pulseShift = true;
			}
		}
		else
		{
			pulseAmount--;
			if (pulseAmount <= 0)
			{
				pulseShift = false;
			}
		}
	}

	public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (maxDepth >= 0f && minDepth < 0f)
		{
			spriteBatch.Draw(((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("NPCs/BossThePrimordials/Noise", (AssetRequestMode)2).Value, new Rectangle(0, 0, Main.screenWidth, Main.screenHeight), Main.DiscoColor * intensity);
		}
	}

	public override float GetCloudAlpha()
	{
		return 0f;
	}

	public override void Activate(Vector2 position, params object[] args)
	{
		isActive = true;
	}

	public override void Deactivate(params object[] args)
	{
		isActive = false;
	}

	public override void Reset()
	{
		isActive = false;
	}

	public override bool IsActive()
	{
		if (!isActive)
		{
			return intensity > 0f;
		}
		return true;
	}
}
