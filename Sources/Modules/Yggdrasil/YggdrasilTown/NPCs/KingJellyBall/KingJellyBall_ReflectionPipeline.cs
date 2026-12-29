using Everglow.Commons.DataStructures;
using Everglow.Commons.Interfaces;
using Everglow.Commons.ObjectPool;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs.KingJellyBall;

/// <summary>
/// 每帧为所有球冻王准备一次反光。墙面保留背景，普通 NPC 结束时合入地形和角色，
/// 之后只收集前景玩家的精灵。PreDrawFilter 不再采样已经画入球冻王的画面。
/// </summary>
public class KingJellyBall_ReflectionPipeline : Pipeline
{
	private readonly List<(Player Player, int HeadDye, DrawData Sprite)> playerSprites = [];
	private ResourceLocker<RenderTarget2D> background;
	private ResourceLocker<RenderTarget2D> world;
	private RenderTarget2D reflectionSource;

	private static SpriteBatchState Copy => SpriteBatchState.Immediate with { BlendState = BlendState.Opaque };

	public override void Load()
	{
		if (!Main.dedServ)
		{
			On_Main.DoDraw_WallsAndBlacks += CaptureBackground;
			On_Main.DrawNPCs += CaptureWorld;
			On_PlayerDrawLayers.DrawPlayer_RenderAllLayers += CollectPlayerSprites;
		}
	}

	public override void Unload()
	{
		On_Main.DoDraw_WallsAndBlacks -= CaptureBackground;
		On_Main.DrawNPCs -= CaptureWorld;
		On_PlayerDrawLayers.DrawPlayer_RenderAllLayers -= CollectPlayerSprites;
		ReleaseFrame();
	}

	private void ReleaseFrame()
	{
		background?.Release();
		background = null;
		world?.Release();
		world = null;
		playerSprites.Clear();
		reflectionSource = null;
	}

	private static bool DrawingWorld()
	{
		var targets = Main.graphics.GraphicsDevice.GetRenderTargets();
		return targets.Length == 1 && targets[0].RenderTarget == Main.screenTarget;
	}

	// 镜墙从 DrawWoF 开始分离前景。此处只存背景，地形随后由原版正常绘制。
	private void CaptureBackground(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
	{
		ReleaseFrame();
		orig(self);
		if (Main.drawToScreen || Main.gameMenu || Main.mapFullscreen || Ins.VisualQuality.Low
			|| !self.DrawCacheNPCProjectiles.Exists(i => Main.npc[i].ModNPC is KingJellyBall) || !DrawingWorld())
		{
			return;
		}

		background = Ins.RenderTargetPool.GetRenderTarget2D();
		using var scope = Copy.BeginScope(Main.spriteBatch);
		CopyTo(background.Resource, Main.screenTarget);
		CopyTo(Main.screenTarget, background.Resource);
	}

	// 普通 NPC、地形和坐下的玩家已经绘制，DrawCacheNPCProjectiles 中的球冻王还未绘制。
	private void CaptureWorld(On_Main.orig_DrawNPCs orig, Main self, bool behindTiles)
	{
		orig(self, behindTiles);
		if (behindTiles || background == null || world != null || !DrawingWorld())
		{
			return;
		}

		var batch = Main.spriteBatch;
		world = Ins.RenderTargetPool.GetRenderTarget2D();
		using var scope = Copy.BeginScope(batch);
		CopyTo(Main.screenTargetSwap, Main.screenTarget);
		try
		{
			CopyTo(world.Resource, background.Resource);
			using var overlay = SpriteBatchState.Immediate.BeginScope(batch);
			batch.Draw(Main.screenTargetSwap, Vector2.Zero, Color.White);
		}
		finally
		{
			CopyTo(Main.screenTarget, Main.screenTargetSwap);
			background.Release();
			background = null;
		}
	}

	// 只复制本帧已完成变换的精灵。重跑 DrawPlayers 会再次触发手持弹幕和 PostDrawPlayers 特效。
	private void CollectPlayerSprites(On_PlayerDrawLayers.orig_DrawPlayer_RenderAllLayers orig, ref PlayerDrawSet info)
	{
		if (world != null && IsForegroundPlayer(in info) && DrawingWorld())
		{
			foreach (var sprite in info.DrawDataCache)
			{
				if (sprite.texture != null)
				{
					playerSprites.Add((info.drawPlayer, info.cHead, sprite));
				}
			}
		}
		orig(ref info);
	}

	private static bool IsForegroundPlayer(in PlayerDrawSet info)
	{
		return !info.headOnlyRender && info.shadow == 0 && info.drawPlayer.active && !info.drawPlayer.isLockedToATile;
	}

	private void DrawPlayerSprites(bool mask)
	{
		var state = SpriteBatchState.Immediate with { TransformMatrix = Main.Transform, SamplerState = Main.DefaultSamplerState };
		using var scope = state.BeginScope(Main.spriteBatch);
		foreach (var (player, headDye, sprite) in playerSprites)
		{
			if (sprite.texture.IsDisposed || sprite.texture == Main.screenTarget || sprite.texture == Main.screenTargetSwap)
			{
				continue;
			}
			var data = sprite;
			if (mask)
			{
				// 用玩家轮廓擦掉反光，前景玩家不会被球面高光盖住。
				data.color = new Color(0, 0, 0, (int)data.color.A);
			}
			else
			{
				data.sourceRect ??= data.texture.Bounds;
				PlayerDrawHelper.SetShaderForData(player, headDye, ref data);
			}
			data.Draw(Main.spriteBatch);
		}
		if (!mask)
		{
			Main.pixelShader.CurrentTechnique.Passes[0].Apply();
		}
	}

	private static void CopyTo(RenderTarget2D target, Texture2D texture)
	{
		Main.graphics.GraphicsDevice.SetRenderTarget(target);
		Main.spriteBatch.Draw(texture, Vector2.Zero, Color.White);
	}

	public override void Render(IEnumerable<IVisual> visuals)
	{
		try
		{
			if (world?.Resource is not { IsDisposed: false } scene)
			{
				return;
			}
			var device = Main.graphics.GraphicsDevice;
			var targets = device.GetRenderTargets();
			if (targets.Length != 1 || targets[0].RenderTarget is not RenderTarget2D screen
				|| (screen != Main.screenTarget && screen != Main.screenTargetSwap))
			{
				return;
			}

			if (playerSprites.Count == 0)
			{
				DrawReflections(visuals, scene);
			}
			else
			{
				CompositePlayers(visuals, screen, scene);
			}
		}
		finally
		{
			ReleaseFrame();
		}
	}

	private void CompositePlayers(IEnumerable<IVisual> visuals, RenderTarget2D screen, RenderTarget2D scene)
	{
		var batch = Main.spriteBatch;
		var source = screen == Main.screenTarget ? Main.screenTargetSwap : Main.screenTarget;
		var original = Ins.RenderTargetPool.GetRenderTarget2D();
		try
		{
			using (Copy.BeginScope(batch))
			{
				CopyTo(original.Resource, screen);
				CopyTo(source, scene);
			}
			DrawPlayerSprites(mask: false);

			// 取样图已完成，复用原场景纹理存放独立的反光层。
			Main.graphics.GraphicsDevice.SetRenderTarget(scene);
			Main.graphics.GraphicsDevice.Clear(Color.Transparent);
			DrawReflections(visuals, source);
			DrawPlayerSprites(mask: true);
		}
		finally
		{
			try
			{
				using var restore = Copy.BeginScope(batch);
				CopyTo(screen, original.Resource);
			}
			finally
			{
				original.Release();
			}
		}

		using var overlay = SpriteBatchState.Immediate.BeginScope(batch);
		batch.Draw(scene, Vector2.Zero, new Color(255, 255, 255, 0));
	}

	private void DrawReflections(IEnumerable<IVisual> visuals, RenderTarget2D source)
	{
		reflectionSource = source;
		BeginRender();
		try
		{
			foreach (var visual in visuals)
			{
				visual.Draw();
			}
		}
		finally
		{
			EndRender();
		}
	}

	public override void BeginRender()
	{
		Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearClamp,
			DepthStencilState.None, RasterizerState.CullNone);
		Effect reflection = ModAsset.KingJellyBall_SurfaceReflection.Value;
		var viewport = Main.graphics.GraphicsDevice.Viewport;
		var projection = Matrix.CreateOrthographicOffCenter(0, viewport.Width, viewport.Height, 0, 0, 500);
		reflection.Parameters["uModel"].SetValue(Matrix.CreateTranslation(new Vector3(-Main.screenPosition, 0)));
		reflection.Parameters["uViewProj"].SetValue(Main.GameViewMatrix.TransformationMatrix * projection);
		reflection.Parameters["uScreenTransform"].SetValue(Main.GameViewMatrix.TransformationMatrix);
		reflection.Parameters["uViewportSize"].SetValue(new Vector2(viewport.Width, viewport.Height));
		reflection.Parameters["uFresnelF0"].SetValue(new Vector3(0.17f));
		reflection.Parameters["uKs"].SetValue(Vector3.One);
		reflection.CurrentTechnique.Passes["Test"].Apply();
		Main.graphics.GraphicsDevice.Textures[0] = reflectionSource;
	}

	public override void EndRender() => Main.spriteBatch.End();
}
