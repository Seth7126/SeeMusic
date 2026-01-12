using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200039F RID: 927
	[Serializable]
	public class PerformanceCounterPermissionEntry : Object
	{
		// Token: 0x060033D3 RID: 13267 RVA: 0x00107D90 File Offset: 0x00105F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620318, XrefRangeEnd = 620321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermissionEntry(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permissionAccess;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(machineName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(categoryName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntry.NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x00107E20 File Offset: 0x00106020
		public unsafe string CategoryName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620321, XrefRangeEnd = 620324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_CategoryName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x00107E6C File Offset: 0x0010606C
		public unsafe string MachineName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620324, XrefRangeEnd = 620327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_MachineName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x00107EB8 File Offset: 0x001060B8
		public unsafe PerformanceCounterPermissionAccess PermissionAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620327, XrefRangeEnd = 620330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x00107F08 File Offset: 0x00106108
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCounterPermissionEntry()
		{
			Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "PerformanceCounterPermissionEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr);
			PerformanceCounterPermissionEntry.NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr, 100669735);
			PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_CategoryName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr, 100669736);
			PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_MachineName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr, 100669737);
			PerformanceCounterPermissionEntry.NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionEntry>.NativeClassPtr, 100669738);
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x0000257C File Offset: 0x0000077C
		public PerformanceCounterPermissionEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400283D RID: 10301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0;

		// Token: 0x0400283E RID: 10302
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryName_Public_get_String_0;

		// Token: 0x0400283F RID: 10303
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_get_String_0;

		// Token: 0x04002840 RID: 10304
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0;
	}
}
