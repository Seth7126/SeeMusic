using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C53 RID: 3155
	public enum CameraEvent
	{
		// Token: 0x040026CF RID: 9935
		BeforeDepthTexture,
		// Token: 0x040026D0 RID: 9936
		AfterDepthTexture,
		// Token: 0x040026D1 RID: 9937
		BeforeDepthNormalsTexture,
		// Token: 0x040026D2 RID: 9938
		AfterDepthNormalsTexture,
		// Token: 0x040026D3 RID: 9939
		BeforeGBuffer,
		// Token: 0x040026D4 RID: 9940
		AfterGBuffer,
		// Token: 0x040026D5 RID: 9941
		BeforeLighting,
		// Token: 0x040026D6 RID: 9942
		AfterLighting,
		// Token: 0x040026D7 RID: 9943
		BeforeFinalPass,
		// Token: 0x040026D8 RID: 9944
		AfterFinalPass,
		// Token: 0x040026D9 RID: 9945
		BeforeForwardOpaque,
		// Token: 0x040026DA RID: 9946
		AfterForwardOpaque,
		// Token: 0x040026DB RID: 9947
		BeforeImageEffectsOpaque,
		// Token: 0x040026DC RID: 9948
		AfterImageEffectsOpaque,
		// Token: 0x040026DD RID: 9949
		BeforeSkybox,
		// Token: 0x040026DE RID: 9950
		AfterSkybox,
		// Token: 0x040026DF RID: 9951
		BeforeForwardAlpha,
		// Token: 0x040026E0 RID: 9952
		AfterForwardAlpha,
		// Token: 0x040026E1 RID: 9953
		BeforeImageEffects,
		// Token: 0x040026E2 RID: 9954
		AfterImageEffects,
		// Token: 0x040026E3 RID: 9955
		AfterEverything,
		// Token: 0x040026E4 RID: 9956
		BeforeReflections,
		// Token: 0x040026E5 RID: 9957
		AfterReflections,
		// Token: 0x040026E6 RID: 9958
		BeforeHaloAndLensFlares,
		// Token: 0x040026E7 RID: 9959
		AfterHaloAndLensFlares
	}
}
