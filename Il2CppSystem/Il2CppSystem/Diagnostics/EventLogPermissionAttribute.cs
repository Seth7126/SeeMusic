using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000393 RID: 915
	[Serializable]
	public class EventLogPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003359 RID: 13145 RVA: 0x00104D98 File Offset: 0x00102F98
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermissionAttribute(SecurityAction action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionAttribute.NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x00104DF8 File Offset: 0x00102FF8
		// (set) Token: 0x0600335B RID: 13147 RVA: 0x00104E44 File Offset: 0x00103044
		public unsafe string MachineName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620033, XrefRangeEnd = 620036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionAttribute.NativeMethodInfoPtr_get_MachineName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionAttribute.NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x00104EA0 File Offset: 0x001030A0
		// (set) Token: 0x0600335D RID: 13149 RVA: 0x00104EF0 File Offset: 0x001030F0
		public unsafe EventLogPermissionAccess PermissionAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620036, XrefRangeEnd = 620039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionAttribute.NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionAttribute.NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_EventLogPermissionAccess_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x00104F44 File Offset: 0x00103144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620039, XrefRangeEnd = 620042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IPermission CreatePermission()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventLogPermissionAttribute.NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPermission>(intPtr3) : null;
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x00104FA8 File Offset: 0x001031A8
		// Note: this type is marked as 'beforefieldinit'.
		static EventLogPermissionAttribute()
		{
			Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventLogPermissionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr);
			EventLogPermissionAttribute.NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669635);
			EventLogPermissionAttribute.NativeMethodInfoPtr_get_MachineName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669636);
			EventLogPermissionAttribute.NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669637);
			EventLogPermissionAttribute.NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669638);
			EventLogPermissionAttribute.NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_EventLogPermissionAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669639);
			EventLogPermissionAttribute.NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionAttribute>.NativeClassPtr, 100669640);
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x00105050 File Offset: 0x00103250
		public EventLogPermissionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027CE RID: 10190
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SecurityAction_0;

		// Token: 0x040027CF RID: 10191
		private static readonly IntPtr NativeMethodInfoPtr_get_MachineName_Public_get_String_0;

		// Token: 0x040027D0 RID: 10192
		private static readonly IntPtr NativeMethodInfoPtr_set_MachineName_Public_set_Void_String_0;

		// Token: 0x040027D1 RID: 10193
		private static readonly IntPtr NativeMethodInfoPtr_get_PermissionAccess_Public_get_EventLogPermissionAccess_0;

		// Token: 0x040027D2 RID: 10194
		private static readonly IntPtr NativeMethodInfoPtr_set_PermissionAccess_Public_set_Void_EventLogPermissionAccess_0;

		// Token: 0x040027D3 RID: 10195
		private static readonly IntPtr NativeMethodInfoPtr_CreatePermission_Public_Virtual_IPermission_0;
	}
}
