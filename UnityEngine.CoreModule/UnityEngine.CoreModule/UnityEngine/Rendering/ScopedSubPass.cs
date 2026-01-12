using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C6F RID: 3183
	public struct ScopedSubPass
	{
		// Token: 0x06003C8A RID: 15498 RVA: 0x000B5098 File Offset: 0x000B3298
		public void Dispose()
		{
			this.m_Context.EndSubPass();
		}

		// Token: 0x04002745 RID: 10053
		public ScriptableRenderContext m_Context;
	}
}
