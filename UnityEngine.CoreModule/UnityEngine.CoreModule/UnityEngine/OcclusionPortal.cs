using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B17 RID: 2839
	public sealed class OcclusionPortal : Component
	{
		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06003885 RID: 14469 RVA: 0x000B11FB File Offset: 0x000AF3FB
		// (set) Token: 0x06003887 RID: 14471 RVA: 0x000B122D File Offset: 0x000AF42D
		public bool open
		{
			get
			{
				return OcclusionPortal.get_openDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				OcclusionPortal.set_openDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040024DC RID: 9436
		private static readonly OcclusionPortal.get_openDelegate get_openDelegateField = IL2CPP.ResolveICall<OcclusionPortal.get_openDelegate>("UnityEngine.OcclusionPortal::get_open");

		// Token: 0x040024DD RID: 9437
		private static readonly OcclusionPortal.set_openDelegate set_openDelegateField = IL2CPP.ResolveICall<OcclusionPortal.set_openDelegate>("UnityEngine.OcclusionPortal::set_open");

		// Token: 0x02000B18 RID: 2840
		// (Invoke) Token: 0x06003889 RID: 14473
		private delegate bool get_openDelegate(IntPtr @this);

		// Token: 0x02000B19 RID: 2841
		// (Invoke) Token: 0x0600388B RID: 14475
		private delegate void set_openDelegate(IntPtr @this, bool value);
	}
}
