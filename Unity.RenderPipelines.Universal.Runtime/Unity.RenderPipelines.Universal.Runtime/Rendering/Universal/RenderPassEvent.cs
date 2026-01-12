using System;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200011D RID: 285
	public enum RenderPassEvent
	{
		// Token: 0x04000BC0 RID: 3008
		BeforeRendering,
		// Token: 0x04000BC1 RID: 3009
		BeforeRenderingShadows = 50,
		// Token: 0x04000BC2 RID: 3010
		AfterRenderingShadows = 100,
		// Token: 0x04000BC3 RID: 3011
		BeforeRenderingPrePasses = 150,
		// Token: 0x04000BC4 RID: 3012
		BeforeRenderingPrepasses,
		// Token: 0x04000BC5 RID: 3013
		AfterRenderingPrePasses = 200,
		// Token: 0x04000BC6 RID: 3014
		BeforeRenderingGbuffer = 210,
		// Token: 0x04000BC7 RID: 3015
		AfterRenderingGbuffer = 220,
		// Token: 0x04000BC8 RID: 3016
		BeforeRenderingDeferredLights = 230,
		// Token: 0x04000BC9 RID: 3017
		AfterRenderingDeferredLights = 240,
		// Token: 0x04000BCA RID: 3018
		BeforeRenderingOpaques = 250,
		// Token: 0x04000BCB RID: 3019
		AfterRenderingOpaques = 300,
		// Token: 0x04000BCC RID: 3020
		BeforeRenderingSkybox = 350,
		// Token: 0x04000BCD RID: 3021
		AfterRenderingSkybox = 400,
		// Token: 0x04000BCE RID: 3022
		BeforeRenderingTransparents = 450,
		// Token: 0x04000BCF RID: 3023
		AfterRenderingTransparents = 500,
		// Token: 0x04000BD0 RID: 3024
		BeforeRenderingPostProcessing = 550,
		// Token: 0x04000BD1 RID: 3025
		AfterRenderingPostProcessing = 600,
		// Token: 0x04000BD2 RID: 3026
		AfterRendering = 1000
	}
}
