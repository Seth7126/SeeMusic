using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200038F RID: 911
	[Serializable]
	public sealed class EventLogPermission : ResourcePermissionBase
	{
		// Token: 0x06003340 RID: 13120 RVA: 0x00104448 File Offset: 0x00102648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619976, XrefRangeEnd = 619979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermission()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x00104494 File Offset: 0x00102694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619979, XrefRangeEnd = 619982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermission(EventLogPermissionAccess permissionAccess, string machineName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permissionAccess;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(machineName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x0010450C File Offset: 0x0010270C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619982, XrefRangeEnd = 619985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermission(Il2CppReferenceArray<EventLogPermissionEntry> permissionAccessEntries)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(permissionAccessEntries);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x00104570 File Offset: 0x00102770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619985, XrefRangeEnd = 619988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermission(PermissionState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x001045D0 File Offset: 0x001027D0
		public unsafe EventLogPermissionEntryCollection PermissionEntries
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619988, XrefRangeEnd = 619991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermission.NativeMethodInfoPtr_get_PermissionEntries_Public_get_EventLogPermissionEntryCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventLogPermissionEntryCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x00104628 File Offset: 0x00102828
		// Note: this type is marked as 'beforefieldinit'.
		static EventLogPermission()
		{
			Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventLogPermission");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr);
			EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr, 100669616);
			EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr, 100669617);
			EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr, 100669618);
			EventLogPermission.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr, 100669619);
			EventLogPermission.NativeMethodInfoPtr_get_PermissionEntries_Public_get_EventLogPermissionEntryCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermission>.NativeClassPtr, 100669620);
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x001046BC File Offset: 0x001028BC
		public EventLogPermission(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027B4 RID: 10164
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040027B5 RID: 10165
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0;

		// Token: 0x040027B6 RID: 10166
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0;

		// Token: 0x040027B7 RID: 10167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0;

		// Token: 0x040027B8 RID: 10168
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionEntries_Public_get_EventLogPermissionEntryCollection_0;
	}
}
