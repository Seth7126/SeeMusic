using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200040F RID: 1039
	public class NativeObjectSecurity : CommonObjectSecurity
	{
		// Token: 0x060032BD RID: 12989 RVA: 0x0011CFCC File Offset: 0x0011B1CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318097, RefRangeEnd = 1318099, XrefRangeStart = 1318096, XrefRangeEnd = 1318097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeObjectSecurity(bool isContainer, ResourceType resourceType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resourceType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x0011D03C File Offset: 0x0011B23C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318121, RefRangeEnd = 1318124, XrefRangeStart = 1318099, XrefRangeEnd = 1318121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeObjectSecurity(bool isContainer, ResourceType resourceType, NativeObjectSecurity.ExceptionFromErrorCode exceptionFromErrorCode, Object exceptionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resourceType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptionFromErrorCode);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptionContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_ExceptionFromErrorCode_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x0011D0DC File Offset: 0x0011B2DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318135, RefRangeEnd = 1318138, XrefRangeStart = 1318124, XrefRangeEnd = 1318135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeObjectSecurity(bool isContainer, ResourceType resourceType, SafeHandle handle, AccessControlSections includeSections)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resourceType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x0011D178 File Offset: 0x0011B378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318138, XrefRangeEnd = 1318149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeObjectSecurity(bool isContainer, ResourceType resourceType, SafeHandle handle, AccessControlSections includeSections, NativeObjectSecurity.ExceptionFromErrorCode exceptionFromErrorCode, Object exceptionContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resourceType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptionFromErrorCode);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptionContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_ExceptionFromErrorCode_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x0011D244 File Offset: 0x0011B444
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318154, RefRangeEnd = 1318156, XrefRangeStart = 1318149, XrefRangeEnd = 1318154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearAccessControlSectionsModified()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_ClearAccessControlSectionsModified_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x0011D288 File Offset: 0x0011B488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318156, XrefRangeEnd = 1318167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception DefaultExceptionFromErrorCode(int errorCode, string name, SafeHandle handle, Object context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_DefaultExceptionFromErrorCode_Internal_Static_Exception_Int32_String_SafeHandle_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x0011D32C File Offset: 0x0011B52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318167, XrefRangeEnd = 1318176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseExceptionOnFailure(int errorCode, string name, SafeHandle handle, Object context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_RaiseExceptionOnFailure_Private_Void_Int32_String_SafeHandle_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x0011D3C8 File Offset: 0x0011B5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318176, XrefRangeEnd = 1318202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int InternalGet(SafeHandle handle, AccessControlSections includeSections)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NativeObjectSecurity.NativeMethodInfoPtr_InternalGet_Internal_Virtual_New_Int32_SafeHandle_AccessControlSections_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060032C5 RID: 12997 RVA: 0x0011D450 File Offset: 0x0011B650
		public unsafe ResourceType ResourceType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_get_ResourceType_Internal_get_ResourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x0011D4A0 File Offset: 0x0011B6A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318226, RefRangeEnd = 1318227, XrefRangeStart = 1318202, XrefRangeEnd = 1318226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Win32GetHelper(NativeObjectSecurity.GetSecurityInfoNativeCall nativeCall, AccessControlSections includeSections)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nativeCall);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_Win32GetHelper_Private_Int32_GetSecurityInfoNativeCall_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x0011D51C File Offset: 0x0011B71C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318227, XrefRangeEnd = 1318230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSecurityInfo(SafeHandle handle, ResourceType resourceType, SecurityInfos securityInfos, out IntPtr owner, out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resourceType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref securityInfos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &owner;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &group;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dacl;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sacl;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &descriptor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_GetSecurityInfo_Private_Static_Int32_SafeHandle_ResourceType_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x0011D600 File Offset: 0x0011B800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318230, XrefRangeEnd = 1318232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr LocalFree(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_LocalFree_Private_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x0011D654 File Offset: 0x0011B854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318232, XrefRangeEnd = 1318234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSecurityDescriptorLength(IntPtr descriptor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref descriptor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_GetSecurityDescriptorLength_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x0011D6A8 File Offset: 0x0011B8A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318234, XrefRangeEnd = 1318236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidSecurityDescriptor(IntPtr descriptor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref descriptor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.NativeMethodInfoPtr_IsValidSecurityDescriptor_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x0011D6FC File Offset: 0x0011B8FC
		// Note: this type is marked as 'beforefieldinit'.
		static NativeObjectSecurity()
		{
			Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "NativeObjectSecurity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr);
			NativeObjectSecurity.NativeFieldInfoPtr_exception_from_error_code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, "exception_from_error_code");
			NativeObjectSecurity.NativeFieldInfoPtr_resource_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, "resource_type");
			NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670450);
			NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_ExceptionFromErrorCode_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670451);
			NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670452);
			NativeObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_ExceptionFromErrorCode_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670453);
			NativeObjectSecurity.NativeMethodInfoPtr_ClearAccessControlSectionsModified_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670454);
			NativeObjectSecurity.NativeMethodInfoPtr_DefaultExceptionFromErrorCode_Internal_Static_Exception_Int32_String_SafeHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670455);
			NativeObjectSecurity.NativeMethodInfoPtr_RaiseExceptionOnFailure_Private_Void_Int32_String_SafeHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670456);
			NativeObjectSecurity.NativeMethodInfoPtr_InternalGet_Internal_Virtual_New_Int32_SafeHandle_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670457);
			NativeObjectSecurity.NativeMethodInfoPtr_get_ResourceType_Internal_get_ResourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670458);
			NativeObjectSecurity.NativeMethodInfoPtr_Win32GetHelper_Private_Int32_GetSecurityInfoNativeCall_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670459);
			NativeObjectSecurity.NativeMethodInfoPtr_GetSecurityInfo_Private_Static_Int32_SafeHandle_ResourceType_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670460);
			NativeObjectSecurity.NativeMethodInfoPtr_LocalFree_Private_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670461);
			NativeObjectSecurity.NativeMethodInfoPtr_GetSecurityDescriptorLength_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670462);
			NativeObjectSecurity.NativeMethodInfoPtr_IsValidSecurityDescriptor_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, 100670463);
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x0011D86C File Offset: 0x0011BA6C
		public NativeObjectSecurity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060032CD RID: 13005 RVA: 0x0011D878 File Offset: 0x0011BA78
		// (set) Token: 0x060032CE RID: 13006 RVA: 0x0011D8AC File Offset: 0x0011BAAC
		public unsafe NativeObjectSecurity.ExceptionFromErrorCode exception_from_error_code
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.NativeFieldInfoPtr_exception_from_error_code);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeObjectSecurity.ExceptionFromErrorCode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.NativeFieldInfoPtr_exception_from_error_code), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060032CF RID: 13007 RVA: 0x0011D8D4 File Offset: 0x0011BAD4
		// (set) Token: 0x060032D0 RID: 13008 RVA: 0x0011D8FC File Offset: 0x0011BAFC
		public unsafe ResourceType resource_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.NativeFieldInfoPtr_resource_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.NativeFieldInfoPtr_resource_type)) = value;
			}
		}

		// Token: 0x04002C93 RID: 11411
		private static readonly IntPtr NativeFieldInfoPtr_exception_from_error_code;

		// Token: 0x04002C94 RID: 11412
		private static readonly IntPtr NativeFieldInfoPtr_resource_type;

		// Token: 0x04002C95 RID: 11413
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_0;

		// Token: 0x04002C96 RID: 11414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_ExceptionFromErrorCode_Object_0;

		// Token: 0x04002C97 RID: 11415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_0;

		// Token: 0x04002C98 RID: 11416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_ResourceType_SafeHandle_AccessControlSections_ExceptionFromErrorCode_Object_0;

		// Token: 0x04002C99 RID: 11417
		private static readonly IntPtr NativeMethodInfoPtr_ClearAccessControlSectionsModified_Private_Void_0;

		// Token: 0x04002C9A RID: 11418
		private static readonly IntPtr NativeMethodInfoPtr_DefaultExceptionFromErrorCode_Internal_Static_Exception_Int32_String_SafeHandle_Object_0;

		// Token: 0x04002C9B RID: 11419
		private static readonly IntPtr NativeMethodInfoPtr_RaiseExceptionOnFailure_Private_Void_Int32_String_SafeHandle_Object_0;

		// Token: 0x04002C9C RID: 11420
		private static readonly IntPtr NativeMethodInfoPtr_InternalGet_Internal_Virtual_New_Int32_SafeHandle_AccessControlSections_0;

		// Token: 0x04002C9D RID: 11421
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceType_Internal_get_ResourceType_0;

		// Token: 0x04002C9E RID: 11422
		private static readonly IntPtr NativeMethodInfoPtr_Win32GetHelper_Private_Int32_GetSecurityInfoNativeCall_AccessControlSections_0;

		// Token: 0x04002C9F RID: 11423
		private static readonly IntPtr NativeMethodInfoPtr_GetSecurityInfo_Private_Static_Int32_SafeHandle_ResourceType_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0;

		// Token: 0x04002CA0 RID: 11424
		private static readonly IntPtr NativeMethodInfoPtr_LocalFree_Private_Static_IntPtr_IntPtr_0;

		// Token: 0x04002CA1 RID: 11425
		private static readonly IntPtr NativeMethodInfoPtr_GetSecurityDescriptorLength_Private_Static_Int32_IntPtr_0;

		// Token: 0x04002CA2 RID: 11426
		private static readonly IntPtr NativeMethodInfoPtr_IsValidSecurityDescriptor_Private_Static_Boolean_IntPtr_0;

		// Token: 0x02000410 RID: 1040
		public sealed class ExceptionFromErrorCode : MulticastDelegate
		{
			// Token: 0x060032D1 RID: 13009 RVA: 0x0011D920 File Offset: 0x0011BB20
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1318084, RefRangeEnd = 1318087, XrefRangeStart = 1318078, XrefRangeEnd = 1318084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExceptionFromErrorCode(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity.ExceptionFromErrorCode>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.ExceptionFromErrorCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060032D2 RID: 13010 RVA: 0x0011D998 File Offset: 0x0011BB98
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Exception Invoke(int errorCode, string name, SafeHandle handle, Object context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref errorCode;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.ExceptionFromErrorCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Exception_Int32_String_SafeHandle_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}

			// Token: 0x060032D3 RID: 13011 RVA: 0x0011DA48 File Offset: 0x0011BC48
			// Note: this type is marked as 'beforefieldinit'.
			static ExceptionFromErrorCode()
			{
				Il2CppClassPointerStore<NativeObjectSecurity.ExceptionFromErrorCode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, "ExceptionFromErrorCode");
				NativeObjectSecurity.ExceptionFromErrorCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.ExceptionFromErrorCode>.NativeClassPtr, 100670464);
				NativeObjectSecurity.ExceptionFromErrorCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Exception_Int32_String_SafeHandle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.ExceptionFromErrorCode>.NativeClassPtr, 100670465);
			}

			// Token: 0x060032D4 RID: 13012 RVA: 0x00005EF1 File Offset: 0x000040F1
			public ExceptionFromErrorCode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060032D5 RID: 13013 RVA: 0x0011DA86 File Offset: 0x0011BC86
			public static implicit operator NativeObjectSecurity.ExceptionFromErrorCode(Func<int, string, SafeHandle, Object, Exception> A_0)
			{
				return DelegateSupport.ConvertDelegate<NativeObjectSecurity.ExceptionFromErrorCode>(A_0);
			}

			// Token: 0x060032D6 RID: 13014 RVA: 0x0011DA8E File Offset: 0x0011BC8E
			public static NativeObjectSecurity.ExceptionFromErrorCode operator +(NativeObjectSecurity.ExceptionFromErrorCode A_0, NativeObjectSecurity.ExceptionFromErrorCode A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NativeObjectSecurity.ExceptionFromErrorCode>();
			}

			// Token: 0x060032D7 RID: 13015 RVA: 0x0011DA9C File Offset: 0x0011BC9C
			public static NativeObjectSecurity.ExceptionFromErrorCode operator -(NativeObjectSecurity.ExceptionFromErrorCode A_0, NativeObjectSecurity.ExceptionFromErrorCode A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NativeObjectSecurity.ExceptionFromErrorCode>();
				}
				return delegate2;
			}

			// Token: 0x04002CA3 RID: 11427
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002CA4 RID: 11428
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Exception_Int32_String_SafeHandle_Object_0;
		}

		// Token: 0x02000411 RID: 1041
		public sealed class GetSecurityInfoNativeCall : MulticastDelegate
		{
			// Token: 0x060032D8 RID: 13016 RVA: 0x0011DAB0 File Offset: 0x0011BCB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318087, XrefRangeEnd = 1318093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetSecurityInfoNativeCall(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity.GetSecurityInfoNativeCall>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.GetSecurityInfoNativeCall.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060032D9 RID: 13017 RVA: 0x0011DB28 File Offset: 0x0011BD28
			[CallerCount(0)]
			public unsafe int Invoke(SecurityInfos securityInfos, out IntPtr owner, out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref securityInfos;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &owner;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &group;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dacl;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sacl;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &descriptor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.GetSecurityInfoNativeCall.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060032DA RID: 13018 RVA: 0x0011DBEE File Offset: 0x0011BDEE
			// Note: this type is marked as 'beforefieldinit'.
			static GetSecurityInfoNativeCall()
			{
				Il2CppClassPointerStore<NativeObjectSecurity.GetSecurityInfoNativeCall>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, "GetSecurityInfoNativeCall");
				NativeObjectSecurity.GetSecurityInfoNativeCall.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.GetSecurityInfoNativeCall>.NativeClassPtr, 100670466);
				NativeObjectSecurity.GetSecurityInfoNativeCall.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.GetSecurityInfoNativeCall>.NativeClassPtr, 100670467);
			}

			// Token: 0x060032DB RID: 13019 RVA: 0x00005EF1 File Offset: 0x000040F1
			public GetSecurityInfoNativeCall(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04002CA5 RID: 11429
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04002CA6 RID: 11430
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0;
		}

		// Token: 0x02000412 RID: 1042
		[ObfuscatedName("System.Security.AccessControl.NativeObjectSecurity/<>c__DisplayClass19_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSahaNaUnique : Object
		{
			// Token: 0x060032DC RID: 13020 RVA: 0x0011DC2C File Offset: 0x0011BE2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSahaNaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060032DD RID: 13021 RVA: 0x0011DC78 File Offset: 0x0011BE78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318093, XrefRangeEnd = 1318096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _InternalGet_b__0(SecurityInfos securityInfos, out IntPtr owner, out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref securityInfos;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &owner;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &group;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dacl;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sacl;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &descriptor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeMethodInfoPtr__InternalGet_b__0_Internal_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060032DE RID: 13022 RVA: 0x0011DD40 File Offset: 0x0011BF40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSahaNaUnique()
			{
				Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeObjectSecurity>.NativeClassPtr, "<>c__DisplayClass19_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr);
				NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr, "handle");
				NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_field_Public_NativeObjectSecurity_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr, "<>4__this");
				NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr, 100670468);
				NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeMethodInfoPtr__InternalGet_b__0_Internal_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique>.NativeClassPtr, 100670469);
			}

			// Token: 0x060032DF RID: 13023 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedSahaNaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B05 RID: 2821
			// (get) Token: 0x060032E0 RID: 13024 RVA: 0x0011DDBC File Offset: 0x0011BFBC
			// (set) Token: 0x060032E1 RID: 13025 RVA: 0x0011DDF0 File Offset: 0x0011BFF0
			public unsafe SafeHandle handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_handle);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeHandle>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_handle), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B06 RID: 2822
			// (get) Token: 0x060032E2 RID: 13026 RVA: 0x0011DE18 File Offset: 0x0011C018
			// (set) Token: 0x060032E3 RID: 13027 RVA: 0x0011DE4C File Offset: 0x0011C04C
			public unsafe NativeObjectSecurity field_Public_NativeObjectSecurity_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_field_Public_NativeObjectSecurity_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeObjectSecurity>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeObjectSecurity.ObjectCompilerGeneratedNPrivateSealedSahaNaUnique.NativeFieldInfoPtr_field_Public_NativeObjectSecurity_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002CA7 RID: 11431
			private static readonly IntPtr NativeFieldInfoPtr_handle;

			// Token: 0x04002CA8 RID: 11432
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_NativeObjectSecurity_0;

			// Token: 0x04002CA9 RID: 11433
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04002CAA RID: 11434
			private static readonly IntPtr NativeMethodInfoPtr__InternalGet_b__0_Internal_Int32_SecurityInfos_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_byref_IntPtr_0;
		}
	}
}
