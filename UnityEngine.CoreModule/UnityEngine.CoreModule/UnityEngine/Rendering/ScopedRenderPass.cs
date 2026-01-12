using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000C6E RID: 3182
	public struct ScopedRenderPass
	{
		// Token: 0x06003C89 RID: 15497 RVA: 0x000B506C File Offset: 0x000B326C
		public void Dispose()
		{
			this.m_Context.EndRenderPass();
		}

		// Token: 0x04002744 RID: 10052
		public ScriptableRenderContext m_Context;
	}
}
