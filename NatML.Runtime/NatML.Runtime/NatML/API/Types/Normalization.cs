using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public sealed class Normalization : Object
	{
		// Token: 0x0600034D RID: 845 RVA: 0x0001101C File Offset: 0x0000F21C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Normalization()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Normalization>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Normalization.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00011068 File Offset: 0x0000F268
		// Note: this type is marked as 'beforefieldinit'.
		static Normalization()
		{
			Il2CppClassPointerStore<Normalization>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "Normalization");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Normalization>.NativeClassPtr);
			Normalization.NativeFieldInfoPtr_mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "mean");
			Normalization.NativeFieldInfoPtr_std = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Normalization>.NativeClassPtr, "std");
			Normalization.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Normalization>.NativeClassPtr, 100663613);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00002833 File Offset: 0x00000A33
		public Normalization(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000110D4 File Offset: 0x0000F2D4
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00011108 File Offset: 0x0000F308
		public unsafe Il2CppStructArray<float> mean
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Normalization.NativeFieldInfoPtr_mean);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Normalization.NativeFieldInfoPtr_mean), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00011130 File Offset: 0x0000F330
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00011164 File Offset: 0x0000F364
		public unsafe Il2CppStructArray<float> std
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Normalization.NativeFieldInfoPtr_std);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Normalization.NativeFieldInfoPtr_std), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeFieldInfoPtr_mean;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeFieldInfoPtr_std;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
