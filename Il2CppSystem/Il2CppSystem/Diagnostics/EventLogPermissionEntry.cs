using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000391 RID: 913
	[Serializable]
	public class EventLogPermissionEntry : Object
	{
		// Token: 0x06003347 RID: 13127 RVA: 0x001046C8 File Offset: 0x001028C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619991, XrefRangeEnd = 619994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermissionEntry(EventLogPermissionAccess permissionAccess, string machineName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permissionAccess;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(machineName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntry.NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06003348 RID: 13128 RVA: 0x00104740 File Offset: 0x00102940
		public unsafe string MachineName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619994, XrefRangeEnd = 619997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntry.NativeMethodInfoPtr_get_MachineName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x0010478C File Offset: 0x0010298C
		public unsafe EventLogPermissionAccess PermissionAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619997, XrefRangeEnd = 620000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntry.NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x001047DC File Offset: 0x001029DC
		// Note: this type is marked as 'beforefieldinit'.
		static EventLogPermissionEntry()
		{
			Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventLogPermissionEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr);
			EventLogPermissionEntry.NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr, 100669621);
			EventLogPermissionEntry.NativeMethodInfoPtr_get_MachineName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr, 100669622);
			EventLogPermissionEntry.NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntry>.NativeClassPtr, 100669623);
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0000257C File Offset: 0x0000077C
		public EventLogPermissionEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027C0 RID: 10176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventLogPermissionAccess_String_0;

		// Token: 0x040027C1 RID: 10177
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_get_String_0;

		// Token: 0x040027C2 RID: 10178
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0;
	}
}
