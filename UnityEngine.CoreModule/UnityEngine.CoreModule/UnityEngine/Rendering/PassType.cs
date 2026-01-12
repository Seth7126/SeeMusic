using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C57 RID: 3159
	public enum PassType
	{
		// Token: 0x040026FF RID: 9983
		Normal,
		// Token: 0x04002700 RID: 9984
		Vertex,
		// Token: 0x04002701 RID: 9985
		VertexLM,
		// Token: 0x04002702 RID: 9986
		VertexLMRGBM,
		// Token: 0x04002703 RID: 9987
		ForwardBase,
		// Token: 0x04002704 RID: 9988
		ForwardAdd,
		// Token: 0x04002705 RID: 9989
		LightPrePassBase,
		// Token: 0x04002706 RID: 9990
		LightPrePassFinal,
		// Token: 0x04002707 RID: 9991
		ShadowCaster,
		// Token: 0x04002708 RID: 9992
		Deferred = 10,
		// Token: 0x04002709 RID: 9993
		Meta,
		// Token: 0x0400270A RID: 9994
		MotionVectors,
		// Token: 0x0400270B RID: 9995
		ScriptableRenderPipeline,
		// Token: 0x0400270C RID: 9996
		ScriptableRenderPipelineDefaultUnlit,
		// Token: 0x0400270D RID: 9997
		GrabPass
	}
}
