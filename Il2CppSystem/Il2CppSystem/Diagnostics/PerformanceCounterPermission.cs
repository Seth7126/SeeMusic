using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200039D RID: 925
	[Serializable]
	public sealed class PerformanceCounterPermission : ResourcePermissionBase
	{
		// Token: 0x060033CC RID: 13260 RVA: 0x00107B04 File Offset: 0x00105D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620303, XrefRangeEnd = 620306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermission()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x00107B50 File Offset: 0x00105D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620306, XrefRangeEnd = 620309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermission(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x00107BE0 File Offset: 0x00105DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620309, XrefRangeEnd = 620312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermission(Il2CppReferenceArray<PerformanceCounterPermissionEntry> permissionAccessEntries)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(permissionAccessEntries);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x00107C44 File Offset: 0x00105E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620312, XrefRangeEnd = 620315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermission(PermissionState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x00107CA4 File Offset: 0x00105EA4
		public unsafe PerformanceCounterPermissionEntryCollection PermissionEntries
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620315, XrefRangeEnd = 620318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermission.NativeMethodInfoPtr_get_PermissionEntries_Public_get_PerformanceCounterPermissionEntryCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PerformanceCounterPermissionEntryCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x00107CFC File Offset: 0x00105EFC
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCounterPermission()
		{
			Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "PerformanceCounterPermission");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr);
			PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr, 100669730);
			PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr, 100669731);
			PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr, 100669732);
			PerformanceCounterPermission.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr, 100669733);
			PerformanceCounterPermission.NativeMethodInfoPtr_get_PermissionEntries_Public_get_PerformanceCounterPermissionEntryCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermission>.NativeClassPtr, 100669734);
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x001046BC File Offset: 0x001028BC
		public PerformanceCounterPermission(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002831 RID: 10289
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002832 RID: 10290
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PerformanceCounterPermissionAccess_String_String_0;

		// Token: 0x04002833 RID: 10291
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_PerformanceCounterPermissionEntry_0;

		// Token: 0x04002834 RID: 10292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0;

		// Token: 0x04002835 RID: 10293
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionEntries_Public_get_PerformanceCounterPermissionEntryCollection_0;
	}
}
