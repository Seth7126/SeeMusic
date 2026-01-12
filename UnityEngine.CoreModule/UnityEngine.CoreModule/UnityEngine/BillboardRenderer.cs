using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B60 RID: 2912
	public sealed class BillboardRenderer : Renderer
	{
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x0600394A RID: 14666 RVA: 0x000B1D24 File Offset: 0x000AFF24
		// (set) Token: 0x0600394C RID: 14668 RVA: 0x000B1D79 File Offset: 0x000AFF79
		public BillboardAsset billboard
		{
			get
			{
				IntPtr intPtr = BillboardRenderer.get_billboardDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BillboardAsset>(intPtr2) : null;
			}
			set
			{
				BillboardRenderer.set_billboardDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400251B RID: 9499
		private static readonly BillboardRenderer.get_billboardDelegate get_billboardDelegateField = IL2CPP.ResolveICall<BillboardRenderer.get_billboardDelegate>("UnityEngine.BillboardRenderer::get_billboard");

		// Token: 0x0400251C RID: 9500
		private static readonly BillboardRenderer.set_billboardDelegate set_billboardDelegateField = IL2CPP.ResolveICall<BillboardRenderer.set_billboardDelegate>("UnityEngine.BillboardRenderer::set_billboard");

		// Token: 0x02000B61 RID: 2913
		// (Invoke) Token: 0x0600394E RID: 14670
		private delegate IntPtr get_billboardDelegate(IntPtr @this);

		// Token: 0x02000B62 RID: 2914
		// (Invoke) Token: 0x06003950 RID: 14672
		private delegate void set_billboardDelegate(IntPtr @this, IntPtr value);
	}
}
