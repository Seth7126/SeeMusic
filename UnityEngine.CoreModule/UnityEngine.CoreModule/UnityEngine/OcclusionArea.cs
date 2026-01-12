using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B1A RID: 2842
	public sealed class OcclusionArea : Component
	{
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x000B1244 File Offset: 0x000AF444
		// (set) Token: 0x0600388D RID: 14477 RVA: 0x000B125A File Offset: 0x000AF45A
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x000B1264 File Offset: 0x000AF464
		// (set) Token: 0x0600388F RID: 14479 RVA: 0x000B127A File Offset: 0x000AF47A
		public Vector3 size
		{
			get
			{
				Vector3 vector;
				this.get_size_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x06003890 RID: 14480 RVA: 0x000B1284 File Offset: 0x000AF484
		public void get_center_Injected(out Vector3 ret)
		{
			OcclusionArea.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x000B12D8 File Offset: 0x000AF4D8
		public void set_center_Injected(ref Vector3 value)
		{
			OcclusionArea.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x000B12EE File Offset: 0x000AF4EE
		public void get_size_Injected(out Vector3 ret)
		{
			OcclusionArea.get_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x000B1304 File Offset: 0x000AF504
		public void set_size_Injected(ref Vector3 value)
		{
			OcclusionArea.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x040024DE RID: 9438
		private static readonly OcclusionArea.get_center_InjectedDelegate get_center_InjectedDelegateField = IL2CPP.ResolveICall<OcclusionArea.get_center_InjectedDelegate>("UnityEngine.OcclusionArea::get_center_Injected");

		// Token: 0x040024DF RID: 9439
		private static readonly OcclusionArea.set_center_InjectedDelegate set_center_InjectedDelegateField = IL2CPP.ResolveICall<OcclusionArea.set_center_InjectedDelegate>("UnityEngine.OcclusionArea::set_center_Injected");

		// Token: 0x040024E0 RID: 9440
		private static readonly OcclusionArea.get_size_InjectedDelegate get_size_InjectedDelegateField = IL2CPP.ResolveICall<OcclusionArea.get_size_InjectedDelegate>("UnityEngine.OcclusionArea::get_size_Injected");

		// Token: 0x040024E1 RID: 9441
		private static readonly OcclusionArea.set_size_InjectedDelegate set_size_InjectedDelegateField = IL2CPP.ResolveICall<OcclusionArea.set_size_InjectedDelegate>("UnityEngine.OcclusionArea::set_size_Injected");

		// Token: 0x02000B1B RID: 2843
		// (Invoke) Token: 0x06003896 RID: 14486
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B1C RID: 2844
		// (Invoke) Token: 0x06003898 RID: 14488
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B1D RID: 2845
		// (Invoke) Token: 0x0600389A RID: 14490
		private delegate void get_size_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B1E RID: 2846
		// (Invoke) Token: 0x0600389C RID: 14492
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
