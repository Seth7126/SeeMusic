using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Security.Permissions;

namespace Il2CppSystem.Security
{
	// Token: 0x02000379 RID: 889
	[Serializable]
	public class PermissionSet : Object
	{
		// Token: 0x06002B00 RID: 11008 RVA: 0x000F714C File Offset: 0x000F534C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1310277, RefRangeEnd = 1310283, XrefRangeStart = 1310270, XrefRangeEnd = 1310277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PermissionSet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x000F7198 File Offset: 0x000F5398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310283, XrefRangeEnd = 1310284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PermissionSet(PermissionState state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B02 RID: 11010 RVA: 0x000F71F8 File Offset: 0x000F53F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310284, XrefRangeEnd = 1310285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PermissionSet(IPermission perm)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(perm);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_IPermission_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x000F725C File Offset: 0x000F545C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310285, XrefRangeEnd = 1310287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000F72D4 File Offset: 0x000F54D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310310, RefRangeEnd = 1310311, XrefRangeStart = 1310287, XrefRangeEnd = 1310310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Demand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000F7318 File Offset: 0x000F5518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310315, RefRangeEnd = 1310316, XrefRangeStart = 1310311, XrefRangeEnd = 1310315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CasOnlyDemand(int skip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skip;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_CasOnlyDemand_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000F736C File Offset: 0x000F556C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310316, XrefRangeEnd = 1310317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000F73C4 File Offset: 0x000F55C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310345, RefRangeEnd = 1310346, XrefRangeStart = 1310317, XrefRangeEnd = 1310345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000F7414 File Offset: 0x000F5614
		[CallerCount(0)]
		public unsafe bool IsUnrestricted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_IsUnrestricted_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000F7464 File Offset: 0x000F5664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1310346, XrefRangeEnd = 1310347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x000F74BC File Offset: 0x000F56BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310396, RefRangeEnd = 1310397, XrefRangeStart = 1310347, XrefRangeEnd = 1310396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SecurityElement ToXml()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_ToXml_Public_Virtual_New_SecurityElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityElement>(intPtr3) : null;
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x000F7520 File Offset: 0x000F5720
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x000F757C File Offset: 0x000F577C
		public unsafe virtual bool IsSynchronized
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002B0D RID: 11021 RVA: 0x000F75D8 File Offset: 0x000F57D8
		public unsafe virtual Object SyncRoot
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x000F763C File Offset: 0x000F583C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PermissionSet.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x000F7698 File Offset: 0x000F5898
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1310402, RefRangeEnd = 1310403, XrefRangeStart = 1310397, XrefRangeEnd = 1310402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x000F770C File Offset: 0x000F590C
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PermissionSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x000F7768 File Offset: 0x000F5968
		// Note: this type is marked as 'beforefieldinit'.
		static PermissionSet()
		{
			Il2CppClassPointerStore<PermissionSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security", "PermissionSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr);
			PermissionSet.NativeFieldInfoPtr_psUnrestricted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "psUnrestricted");
			PermissionSet.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "state");
			PermissionSet.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "list");
			PermissionSet.NativeFieldInfoPtr__declsec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "_declsec");
			PermissionSet.NativeFieldInfoPtr__ignored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "_ignored");
			PermissionSet.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, "action");
			PermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669525);
			PermissionSet.NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669526);
			PermissionSet.NativeMethodInfoPtr__ctor_Internal_Void_IPermission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669527);
			PermissionSet.NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669528);
			PermissionSet.NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669529);
			PermissionSet.NativeMethodInfoPtr_CasOnlyDemand_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669530);
			PermissionSet.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669531);
			PermissionSet.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669532);
			PermissionSet.NativeMethodInfoPtr_IsUnrestricted_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669533);
			PermissionSet.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669534);
			PermissionSet.NativeMethodInfoPtr_ToXml_Public_Virtual_New_SecurityElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669535);
			PermissionSet.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669536);
			PermissionSet.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669537);
			PermissionSet.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669538);
			PermissionSet.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669539);
			PermissionSet.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669540);
			PermissionSet.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PermissionSet>.NativeClassPtr, 100669541);
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x0000215C File Offset: 0x0000035C
		public PermissionSet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002B13 RID: 11027 RVA: 0x000F7964 File Offset: 0x000F5B64
		// (set) Token: 0x06002B14 RID: 11028 RVA: 0x000F798F File Offset: 0x000F5B8F
		public unsafe static Il2CppReferenceArray<Object> psUnrestricted
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PermissionSet.NativeFieldInfoPtr_psUnrestricted, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PermissionSet.NativeFieldInfoPtr_psUnrestricted, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x000F79A4 File Offset: 0x000F5BA4
		// (set) Token: 0x06002B16 RID: 11030 RVA: 0x000F79CC File Offset: 0x000F5BCC
		public unsafe PermissionState state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002B17 RID: 11031 RVA: 0x000F79F0 File Offset: 0x000F5BF0
		// (set) Token: 0x06002B18 RID: 11032 RVA: 0x000F7A24 File Offset: 0x000F5C24
		public unsafe ArrayList list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x000F7A4C File Offset: 0x000F5C4C
		// (set) Token: 0x06002B1A RID: 11034 RVA: 0x000F7A74 File Offset: 0x000F5C74
		public unsafe bool _declsec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr__declsec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr__declsec)) = value;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002B1B RID: 11035 RVA: 0x000F7A98 File Offset: 0x000F5C98
		// (set) Token: 0x06002B1C RID: 11036 RVA: 0x000F7ACC File Offset: 0x000F5CCC
		public unsafe Il2CppStructArray<bool> _ignored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr__ignored);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PermissionSet.NativeFieldInfoPtr__ignored), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002B1D RID: 11037 RVA: 0x000F7AF4 File Offset: 0x000F5CF4
		// (set) Token: 0x06002B1E RID: 11038 RVA: 0x000F7B1F File Offset: 0x000F5D1F
		public unsafe static Il2CppReferenceArray<Object> action
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PermissionSet.NativeFieldInfoPtr_action, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PermissionSet.NativeFieldInfoPtr_action, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002674 RID: 9844
		private static readonly IntPtr NativeFieldInfoPtr_psUnrestricted;

		// Token: 0x04002675 RID: 9845
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04002676 RID: 9846
		private static readonly IntPtr NativeFieldInfoPtr_list;

		// Token: 0x04002677 RID: 9847
		private static readonly IntPtr NativeFieldInfoPtr__declsec;

		// Token: 0x04002678 RID: 9848
		private static readonly IntPtr NativeFieldInfoPtr__ignored;

		// Token: 0x04002679 RID: 9849
		private static readonly IntPtr NativeFieldInfoPtr_action;

		// Token: 0x0400267A RID: 9850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400267B RID: 9851
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PermissionState_0;

		// Token: 0x0400267C RID: 9852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IPermission_0;

		// Token: 0x0400267D RID: 9853
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_New_Void_Array_Int32_0;

		// Token: 0x0400267E RID: 9854
		private static readonly IntPtr NativeMethodInfoPtr_Demand_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400267F RID: 9855
		private static readonly IntPtr NativeMethodInfoPtr_CasOnlyDemand_Internal_Void_Int32_0;

		// Token: 0x04002680 RID: 9856
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04002681 RID: 9857
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

		// Token: 0x04002682 RID: 9858
		private static readonly IntPtr NativeMethodInfoPtr_IsUnrestricted_Public_Boolean_0;

		// Token: 0x04002683 RID: 9859
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04002684 RID: 9860
		private static readonly IntPtr NativeMethodInfoPtr_ToXml_Public_Virtual_New_SecurityElement_0;

		// Token: 0x04002685 RID: 9861
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;

		// Token: 0x04002686 RID: 9862
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04002687 RID: 9863
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0;

		// Token: 0x04002688 RID: 9864
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04002689 RID: 9865
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400268A RID: 9866
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
