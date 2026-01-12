using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Security.Claims;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003EF RID: 1007
	[Serializable]
	public class WindowsIdentity : ClaimsIdentity
	{
		// Token: 0x06003124 RID: 12580 RVA: 0x001145F8 File Offset: 0x001127F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316426, XrefRangeEnd = 1316447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsIdentity(IntPtr userToken, string type, WindowsAccountType acctType, bool isAuthenticated)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userToken;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acctType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAuthenticated;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_String_WindowsAccountType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003125 RID: 12581 RVA: 0x00114694 File Offset: 0x00112894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316447, XrefRangeEnd = 1316449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsIdentity(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x00114714 File Offset: 0x00112914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316449, XrefRangeEnd = 1316451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x00114758 File Offset: 0x00112958
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1316472, RefRangeEnd = 1316477, XrefRangeStart = 1316451, XrefRangeEnd = 1316472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WindowsIdentity GetCurrent()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_GetCurrent_Public_Static_WindowsIdentity_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WindowsIdentity>(intPtr3) : null;
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x001147A0 File Offset: 0x001129A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316477, XrefRangeEnd = 1316483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual WindowsImpersonationContext Impersonate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsIdentity.NativeMethodInfoPtr_Impersonate_Public_Virtual_New_WindowsImpersonationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WindowsImpersonationContext>(intPtr3) : null;
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x00114804 File Offset: 0x00112A04
		public unsafe override string AuthenticationType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_Final_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x00114850 File Offset: 0x00112A50
		public unsafe override string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316483, XrefRangeEnd = 1316488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsIdentity.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x001148A8 File Offset: 0x00112AA8
		public unsafe SecurityIdentifier Owner
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1316494, RefRangeEnd = 1316496, XrefRangeStart = 1316488, XrefRangeEnd = 1316494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_get_Owner_Public_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x00114900 File Offset: 0x00112B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316496, XrefRangeEnd = 1316539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x0011495C File Offset: 0x00112B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316539, XrefRangeEnd = 1316560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x001149D4 File Offset: 0x00112BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316560, XrefRangeEnd = 1316577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToken(IntPtr token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_SetToken_Private_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x00114A28 File Offset: 0x00112C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetCurrentToken()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_GetCurrentToken_Internal_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x00114A6C File Offset: 0x00112C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316577, XrefRangeEnd = 1316578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTokenName(IntPtr token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsIdentity.NativeMethodInfoPtr_GetTokenName_Private_Static_String_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x00114ABC File Offset: 0x00112CBC
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsIdentity()
		{
			Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "WindowsIdentity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr);
			WindowsIdentity.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_token");
			WindowsIdentity.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_type");
			WindowsIdentity.NativeFieldInfoPtr__account = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_account");
			WindowsIdentity.NativeFieldInfoPtr__authenticated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_authenticated");
			WindowsIdentity.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_name");
			WindowsIdentity.NativeFieldInfoPtr__info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "_info");
			WindowsIdentity.NativeFieldInfoPtr_invalidWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, "invalidWindows");
			WindowsIdentity.NativeMethodInfoPtr__ctor_Public_Void_IntPtr_String_WindowsAccountType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670232);
			WindowsIdentity.NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670233);
			WindowsIdentity.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670234);
			WindowsIdentity.NativeMethodInfoPtr_GetCurrent_Public_Static_WindowsIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670235);
			WindowsIdentity.NativeMethodInfoPtr_Impersonate_Public_Virtual_New_WindowsImpersonationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670236);
			WindowsIdentity.NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_Final_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670237);
			WindowsIdentity.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670238);
			WindowsIdentity.NativeMethodInfoPtr_get_Owner_Public_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670239);
			WindowsIdentity.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670240);
			WindowsIdentity.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670241);
			WindowsIdentity.NativeMethodInfoPtr_SetToken_Private_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670242);
			WindowsIdentity.NativeMethodInfoPtr_GetCurrentToken_Internal_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670243);
			WindowsIdentity.NativeMethodInfoPtr_GetTokenName_Private_Static_String_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsIdentity>.NativeClassPtr, 100670244);
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x00114C7C File Offset: 0x00112E7C
		public WindowsIdentity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06003133 RID: 12595 RVA: 0x00114C88 File Offset: 0x00112E88
		// (set) Token: 0x06003134 RID: 12596 RVA: 0x00114CB0 File Offset: 0x00112EB0
		public unsafe IntPtr _token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__token)) = value;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003135 RID: 12597 RVA: 0x00114CD4 File Offset: 0x00112ED4
		// (set) Token: 0x06003136 RID: 12598 RVA: 0x00114CFD File Offset: 0x00112EFD
		public unsafe string _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06003137 RID: 12599 RVA: 0x00114D24 File Offset: 0x00112F24
		// (set) Token: 0x06003138 RID: 12600 RVA: 0x00114D4C File Offset: 0x00112F4C
		public unsafe WindowsAccountType _account
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__account);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__account)) = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06003139 RID: 12601 RVA: 0x00114D70 File Offset: 0x00112F70
		// (set) Token: 0x0600313A RID: 12602 RVA: 0x00114D98 File Offset: 0x00112F98
		public unsafe bool _authenticated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__authenticated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__authenticated)) = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x00114DBC File Offset: 0x00112FBC
		// (set) Token: 0x0600313C RID: 12604 RVA: 0x00114DE5 File Offset: 0x00112FE5
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x00114E0C File Offset: 0x0011300C
		// (set) Token: 0x0600313E RID: 12606 RVA: 0x00114E40 File Offset: 0x00113040
		public unsafe SerializationInfo _info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsIdentity.NativeFieldInfoPtr__info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x00114E68 File Offset: 0x00113068
		// (set) Token: 0x06003140 RID: 12608 RVA: 0x00114E86 File Offset: 0x00113086
		public unsafe static IntPtr invalidWindows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WindowsIdentity.NativeFieldInfoPtr_invalidWindows, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsIdentity.NativeFieldInfoPtr_invalidWindows, (void*)(&value));
			}
		}

		// Token: 0x04002B24 RID: 11044
		private static readonly IntPtr NativeFieldInfoPtr__token;

		// Token: 0x04002B25 RID: 11045
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04002B26 RID: 11046
		private static readonly IntPtr NativeFieldInfoPtr__account;

		// Token: 0x04002B27 RID: 11047
		private static readonly IntPtr NativeFieldInfoPtr__authenticated;

		// Token: 0x04002B28 RID: 11048
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04002B29 RID: 11049
		private static readonly IntPtr NativeFieldInfoPtr__info;

		// Token: 0x04002B2A RID: 11050
		private static readonly IntPtr NativeFieldInfoPtr_invalidWindows;

		// Token: 0x04002B2B RID: 11051
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IntPtr_String_WindowsAccountType_Boolean_0;

		// Token: 0x04002B2C RID: 11052
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002B2D RID: 11053
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002B2E RID: 11054
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrent_Public_Static_WindowsIdentity_0;

		// Token: 0x04002B2F RID: 11055
		private static readonly IntPtr NativeMethodInfoPtr_Impersonate_Public_Virtual_New_WindowsImpersonationContext_0;

		// Token: 0x04002B30 RID: 11056
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthenticationType_Public_Virtual_Final_get_String_0;

		// Token: 0x04002B31 RID: 11057
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0;

		// Token: 0x04002B32 RID: 11058
		private static readonly IntPtr NativeMethodInfoPtr_get_Owner_Public_get_SecurityIdentifier_0;

		// Token: 0x04002B33 RID: 11059
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04002B34 RID: 11060
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002B35 RID: 11061
		private static readonly IntPtr NativeMethodInfoPtr_SetToken_Private_Void_IntPtr_0;

		// Token: 0x04002B36 RID: 11062
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentToken_Internal_Static_IntPtr_0;

		// Token: 0x04002B37 RID: 11063
		private static readonly IntPtr NativeMethodInfoPtr_GetTokenName_Private_Static_String_IntPtr_0;
	}
}
