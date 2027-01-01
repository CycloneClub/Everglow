namespace Everglow.Yggdrasil.KelpCurtain.VFXs;

public class ToxicToad_PoisonGasPipeline : Pipeline
{
	public override void Load()
	{
		effect = ModAsset.ToxicToad_PoisonGas;
	}

	public override void BeginRender()
	{
		var effect = this.effect.Value;
		var projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);
		var model = Matrix.CreateTranslation(new Vector3(-Main.screenPosition, 0)) * Main.GameViewMatrix.TransformationMatrix;
		effect.Parameters["uTransform"].SetValue(model * projection);
		effect.Parameters["uSpot"].SetValue(Commons.ModAsset.Point.Value);
		effect.Parameters["scaleFactor"].SetValue(1f);
		Ins.Batch.Begin(BlendState.AlphaBlend, DepthStencilState.None, SamplerState.PointWrap, RasterizerState.CullNone);
		effect.CurrentTechnique.Passes[0].Apply();
	}

	public override void EndRender()
	{
		Ins.Batch.End();
	}
}
