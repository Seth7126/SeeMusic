using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020003A1 RID: 929
	[Serializable]
	public class PerformanceCounterPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060033E6 RID: 13286 RVA: 0x001084D8 File Offset: 0x001066D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PerformanceCounterPermissionAttribute(SecurityAction action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x060033E7 RID: 13287 RVA: 0x00108538 File Offset: 0x00106738
		// (set) Token: 0x060033E8 RID: 13288 RVA: 0x00108584 File Offset: 0x00106784
		public unsafe string CategoryName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620363, XrefRangeEnd = 620366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_CategoryName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_CategoryName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x060033E9 RID: 13289 RVA: 0x001085E0 File Offset: 0x001067E0
		// (set) Token: 0x060033EA RID: 13290 RVA: 0x0010862C File Offset: 0x0010682C
		public unsafe string MachineName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620366, XrefRangeEnd = 620369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_MachineName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x060033EB RID: 13291 RVA: 0x00108688 File Offset: 0x00106888
		// (set) Token: 0x060033EC RID: 13292 RVA: 0x001086D8 File Offset: 0x001068D8
		public unsafe PerformanceCounterPermissionAccess PermissionAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620369, XrefRangeEnd = 620372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_PerformanceCounterPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x0010872C File Offset: 0x0010692C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620372, XrefRangeEnd = 620375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IPermission CreatePermission()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPermission>(intPtr3) : null;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00108790 File Offset: 0x00106990
		// Note: this type is marked as 'beforefieldinit'.
		static PerformanceCounterPermissionAttribute()
		{
			Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "PerformanceCounterPermissionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669750);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_CategoryName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669751);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_CategoryName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669752);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_MachineName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669753);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669754);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669755);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_PerformanceCounterPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669756);
			PerformanceCounterPermissionAttribute.NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PerformanceCounterPermissionAttribute>.NativeClassPtr, 100669757);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x00105050 File Offset: 0x00103250
		public PerformanceCounterPermissionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400284C RID: 10316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0;

		// Token: 0x0400284D RID: 10317
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryName_Public_get_String_0;

		// Token: 0x0400284E RID: 10318
		private static readonly IntPtr NativeMethodInfoPtr_set_CategoryName_Public_set_Void_String_0;

		// Token: 0x0400284F RID: 10319
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_get_String_0;

		// Token: 0x04002850 RID: 10320
		private static readonly IntPtr NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0;

		// Token: 0x04002851 RID: 10321
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionAccess_Public_get_PerformanceCounterPermissionAccess_0;

		// Token: 0x04002852 RID: 10322
		private static readonly IntPtr NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_PerformanceCounterPermissionAccess_0;

		// Token: 0x04002853 RID: 10323
		private static readonly IntPtr NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0;
	}
}
