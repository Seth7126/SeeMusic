using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.LookDev
{
	// Token: 0x020001A3 RID: 419
	public sealed class Sky : ValueType
	{
		// Token: 0x06001331 RID: 4913 RVA: 0x0005E308 File Offset: 0x0005C508
		// Note: this type is marked as 'beforefieldinit'.
		static Sky()
		{
			Il2CppClassPointerStore<Sky>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.LookDev", "Sky");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Sky>.NativeClassPtr);
			Sky.NativeFieldInfoPtr_cubemap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sky>.NativeClassPtr, "cubemap");
			Sky.NativeFieldInfoPtr_longitudeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sky>.NativeClassPtr, "longitudeOffset");
			Sky.NativeFieldInfoPtr_exposure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sky>.NativeClassPtr, "exposure");
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0000415B File Offset: 0x0000235B
		public Sky(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0005E374 File Offset: 0x0005C574
		public Sky()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Sky>.NativeClassPtr))
		{
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x0005E388 File Offset: 0x0005C588
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x0005E3BC File Offset: 0x0005C5BC
		public unsafe Cubemap cubemap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_cubemap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Cubemap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_cubemap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0005E3E4 File Offset: 0x0005C5E4
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x0005E40C File Offset: 0x0005C60C
		public unsafe float longitudeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_longitudeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_longitudeOffset)) = value;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x0005E430 File Offset: 0x0005C630
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x0005E458 File Offset: 0x0005C658
		public unsafe float exposure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_exposure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sky.NativeFieldInfoPtr_exposure)) = value;
			}
		}

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeFieldInfoPtr_cubemap;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeFieldInfoPtr_longitudeOffset;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeFieldInfoPtr_exposure;
	}
}
