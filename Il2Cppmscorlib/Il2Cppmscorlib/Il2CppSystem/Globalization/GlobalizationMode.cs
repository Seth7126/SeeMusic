using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200067E RID: 1662
	public static class GlobalizationMode : Object
	{
		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x06004E83 RID: 20099 RVA: 0x001A9EF8 File Offset: 0x001A80F8
		public unsafe static bool Invariant
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1350932, XrefRangeEnd = 1350936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlobalizationMode.NativeMethodInfoPtr_get_Invariant_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x001A9F3C File Offset: 0x001A813C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetGlobalizationInvariantMode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlobalizationMode.NativeMethodInfoPtr_GetGlobalizationInvariantMode_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x001A9F80 File Offset: 0x001A8180
		// Note: this type is marked as 'beforefieldinit'.
		static GlobalizationMode()
		{
			Il2CppClassPointerStore<GlobalizationMode>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "GlobalizationMode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlobalizationMode>.NativeClassPtr);
			GlobalizationMode.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalizationMode>.NativeClassPtr, "<Invariant>k__BackingField");
			GlobalizationMode.NativeMethodInfoPtr_get_Invariant_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlobalizationMode>.NativeClassPtr, 100673824);
			GlobalizationMode.NativeMethodInfoPtr_GetGlobalizationInvariantMode_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlobalizationMode>.NativeClassPtr, 100673825);
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x0000215C File Offset: 0x0000035C
		public GlobalizationMode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06004E87 RID: 20103 RVA: 0x001A9FEC File Offset: 0x001A81EC
		// (set) Token: 0x06004E88 RID: 20104 RVA: 0x001AA00A File Offset: 0x001A820A
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(GlobalizationMode.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GlobalizationMode.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x040042D6 RID: 17110
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x040042D7 RID: 17111
		private static readonly IntPtr NativeMethodInfoPtr_get_Invariant_Internal_Static_get_Boolean_0;

		// Token: 0x040042D8 RID: 17112
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalizationInvariantMode_Private_Static_Boolean_0;
	}
}
