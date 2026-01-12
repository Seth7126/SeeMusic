using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000415 RID: 1045
	public class ObjectSecurity : Object
	{
		// Token: 0x060032FB RID: 13051 RVA: 0x0011E714 File Offset: 0x0011C914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318274, XrefRangeEnd = 1318289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSecurity(CommonSecurityDescriptor securityDescriptor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(securityDescriptor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_CommonSecurityDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x0011E778 File Offset: 0x0011C978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318289, XrefRangeEnd = 1318311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectSecurity(bool isContainer, bool isDS)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x0011E7E8 File Offset: 0x0011C9E8
		// (set) Token: 0x060032FE RID: 13054 RVA: 0x0011E838 File Offset: 0x0011CA38
		public unsafe AccessControlSections AccessControlSectionsModified
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1318313, RefRangeEnd = 1318322, XrefRangeStart = 1318311, XrefRangeEnd = 1318313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_get_AccessControlSectionsModified_Internal_get_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1318323, RefRangeEnd = 1318332, XrefRangeStart = 1318322, XrefRangeEnd = 1318323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_set_AccessControlSectionsModified_Internal_set_Void_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B14 RID: 2836
		// (set) Token: 0x060032FF RID: 13055 RVA: 0x0011E88C File Offset: 0x0011CA8C
		public unsafe bool AccessRulesModified
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318332, XrefRangeEnd = 1318336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_set_AccessRulesModified_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06003300 RID: 13056 RVA: 0x0011E8E0 File Offset: 0x0011CAE0
		public unsafe bool IsContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_get_IsContainer_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x0011E930 File Offset: 0x0011CB30
		public unsafe bool IsDS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_get_IsDS_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (set) Token: 0x06003302 RID: 13058 RVA: 0x0011E980 File Offset: 0x0011CB80
		public unsafe bool OwnerModified
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318336, XrefRangeEnd = 1318340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_set_OwnerModified_Protected_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x0011E9D4 File Offset: 0x0011CBD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318349, RefRangeEnd = 1318350, XrefRangeStart = 1318340, XrefRangeEnd = 1318349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentityReference GetOwner(Type targetType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_GetOwner_Public_IdentityReference_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentityReference>(intPtr3) : null;
			}
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x0011EA44 File Offset: 0x0011CC44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318359, RefRangeEnd = 1318361, XrefRangeStart = 1318350, XrefRangeEnd = 1318359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetSecurityDescriptorBinaryForm()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_GetSecurityDescriptorBinaryForm_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x0011EA9C File Offset: 0x0011CC9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318361, XrefRangeEnd = 1318380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PurgeAccessRules(IdentityReference identity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectSecurity.NativeMethodInfoPtr_PurgeAccessRules_Public_Virtual_New_Void_IdentityReference_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x0011EB00 File Offset: 0x0011CD00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318387, RefRangeEnd = 1318388, XrefRangeStart = 1318380, XrefRangeEnd = 1318387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOwner(IdentityReference identity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_SetOwner_Public_Void_IdentityReference_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x0011EB5C File Offset: 0x0011CD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318388, XrefRangeEnd = 1318399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSecurityDescriptorBinaryForm(Il2CppStructArray<byte> binaryForm, AccessControlSections includeSections)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_SetSecurityDescriptorBinaryForm_Public_Void_Il2CppStructArray_1_Byte_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x0011EBC8 File Offset: 0x0011CDC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318427, RefRangeEnd = 1318429, XrefRangeStart = 1318399, XrefRangeEnd = 1318427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopySddlForm(CommonSecurityDescriptor sourceDescriptor, AccessControlSections includeSections)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceDescriptor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeSections;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_CopySddlForm_Private_Void_CommonSecurityDescriptor_AccessControlSections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x0011EC34 File Offset: 0x0011CE34
		[CallerCount(0)]
		public unsafe virtual bool ModifyAccess(AccessControlModification modification, AccessRule rule, out bool modified)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref modification;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &modified;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectSecurity.NativeMethodInfoPtr_ModifyAccess_Protected_Abstract_Virtual_New_Boolean_AccessControlModification_AccessRule_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x0011ECD0 File Offset: 0x0011CED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318429, XrefRangeEnd = 1318431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_Reading_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x0011ED14 File Offset: 0x0011CF14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318431, XrefRangeEnd = 1318433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_ReadLock_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x0011ED58 File Offset: 0x0011CF58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318433, XrefRangeEnd = 1318435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadUnlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_ReadUnlock_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x0011ED9C File Offset: 0x0011CF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318435, XrefRangeEnd = 1318436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Writing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_Writing_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x0011EDE0 File Offset: 0x0011CFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318436, XrefRangeEnd = 1318438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteLock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_WriteLock_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x0011EE24 File Offset: 0x0011D024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318438, XrefRangeEnd = 1318440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteUnlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_WriteUnlock_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x0011EE68 File Offset: 0x0011D068
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1318448, RefRangeEnd = 1318453, XrefRangeStart = 1318440, XrefRangeEnd = 1318448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SecurityIdentifier SidFromIR(IdentityReference identity)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_SidFromIR_Internal_Static_SecurityIdentifier_IdentityReference_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x0011EEC8 File Offset: 0x0011D0C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318453, XrefRangeEnd = 1318457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAccessControlSectionsModified(AccessControlSections mask, bool modified)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mask;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref modified;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectSecurity.NativeMethodInfoPtr_SetAccessControlSectionsModified_Private_Void_AccessControlSections_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x0011EF30 File Offset: 0x0011D130
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectSecurity()
		{
			Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "ObjectSecurity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr);
			ObjectSecurity.NativeFieldInfoPtr_descriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, "descriptor");
			ObjectSecurity.NativeFieldInfoPtr_sections_modified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, "sections_modified");
			ObjectSecurity.NativeFieldInfoPtr_rw_lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, "rw_lock");
			ObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_CommonSecurityDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670485);
			ObjectSecurity.NativeMethodInfoPtr__ctor_Protected_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670486);
			ObjectSecurity.NativeMethodInfoPtr_get_AccessControlSectionsModified_Internal_get_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670487);
			ObjectSecurity.NativeMethodInfoPtr_set_AccessControlSectionsModified_Internal_set_Void_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670488);
			ObjectSecurity.NativeMethodInfoPtr_set_AccessRulesModified_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670489);
			ObjectSecurity.NativeMethodInfoPtr_get_IsContainer_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670490);
			ObjectSecurity.NativeMethodInfoPtr_get_IsDS_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670491);
			ObjectSecurity.NativeMethodInfoPtr_set_OwnerModified_Protected_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670492);
			ObjectSecurity.NativeMethodInfoPtr_GetOwner_Public_IdentityReference_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670493);
			ObjectSecurity.NativeMethodInfoPtr_GetSecurityDescriptorBinaryForm_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670494);
			ObjectSecurity.NativeMethodInfoPtr_PurgeAccessRules_Public_Virtual_New_Void_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670495);
			ObjectSecurity.NativeMethodInfoPtr_SetOwner_Public_Void_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670496);
			ObjectSecurity.NativeMethodInfoPtr_SetSecurityDescriptorBinaryForm_Public_Void_Il2CppStructArray_1_Byte_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670497);
			ObjectSecurity.NativeMethodInfoPtr_CopySddlForm_Private_Void_CommonSecurityDescriptor_AccessControlSections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670498);
			ObjectSecurity.NativeMethodInfoPtr_ModifyAccess_Protected_Abstract_Virtual_New_Boolean_AccessControlModification_AccessRule_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670499);
			ObjectSecurity.NativeMethodInfoPtr_Reading_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670500);
			ObjectSecurity.NativeMethodInfoPtr_ReadLock_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670501);
			ObjectSecurity.NativeMethodInfoPtr_ReadUnlock_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670502);
			ObjectSecurity.NativeMethodInfoPtr_Writing_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670503);
			ObjectSecurity.NativeMethodInfoPtr_WriteLock_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670504);
			ObjectSecurity.NativeMethodInfoPtr_WriteUnlock_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670505);
			ObjectSecurity.NativeMethodInfoPtr_SidFromIR_Internal_Static_SecurityIdentifier_IdentityReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670506);
			ObjectSecurity.NativeMethodInfoPtr_SetAccessControlSectionsModified_Private_Void_AccessControlSections_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectSecurity>.NativeClassPtr, 100670507);
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectSecurity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06003314 RID: 13076 RVA: 0x0011F168 File Offset: 0x0011D368
		// (set) Token: 0x06003315 RID: 13077 RVA: 0x0011F19C File Offset: 0x0011D39C
		public unsafe CommonSecurityDescriptor descriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_descriptor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommonSecurityDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_descriptor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06003316 RID: 13078 RVA: 0x0011F1C4 File Offset: 0x0011D3C4
		// (set) Token: 0x06003317 RID: 13079 RVA: 0x0011F1EC File Offset: 0x0011D3EC
		public unsafe AccessControlSections sections_modified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_sections_modified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_sections_modified)) = value;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06003318 RID: 13080 RVA: 0x0011F210 File Offset: 0x0011D410
		// (set) Token: 0x06003319 RID: 13081 RVA: 0x0011F244 File Offset: 0x0011D444
		public unsafe ReaderWriterLock rw_lock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_rw_lock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReaderWriterLock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectSecurity.NativeFieldInfoPtr_rw_lock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002CC1 RID: 11457
		private static readonly IntPtr NativeFieldInfoPtr_descriptor;

		// Token: 0x04002CC2 RID: 11458
		private static readonly IntPtr NativeFieldInfoPtr_sections_modified;

		// Token: 0x04002CC3 RID: 11459
		private static readonly IntPtr NativeFieldInfoPtr_rw_lock;

		// Token: 0x04002CC4 RID: 11460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_CommonSecurityDescriptor_0;

		// Token: 0x04002CC5 RID: 11461
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Boolean_Boolean_0;

		// Token: 0x04002CC6 RID: 11462
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessControlSectionsModified_Internal_get_AccessControlSections_0;

		// Token: 0x04002CC7 RID: 11463
		private static readonly IntPtr NativeMethodInfoPtr_set_AccessControlSectionsModified_Internal_set_Void_AccessControlSections_0;

		// Token: 0x04002CC8 RID: 11464
		private static readonly IntPtr NativeMethodInfoPtr_set_AccessRulesModified_Protected_set_Void_Boolean_0;

		// Token: 0x04002CC9 RID: 11465
		private static readonly IntPtr NativeMethodInfoPtr_get_IsContainer_Protected_get_Boolean_0;

		// Token: 0x04002CCA RID: 11466
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDS_Protected_get_Boolean_0;

		// Token: 0x04002CCB RID: 11467
		private static readonly IntPtr NativeMethodInfoPtr_set_OwnerModified_Protected_set_Void_Boolean_0;

		// Token: 0x04002CCC RID: 11468
		private static readonly IntPtr NativeMethodInfoPtr_GetOwner_Public_IdentityReference_Type_0;

		// Token: 0x04002CCD RID: 11469
		private static readonly IntPtr NativeMethodInfoPtr_GetSecurityDescriptorBinaryForm_Public_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002CCE RID: 11470
		private static readonly IntPtr NativeMethodInfoPtr_PurgeAccessRules_Public_Virtual_New_Void_IdentityReference_0;

		// Token: 0x04002CCF RID: 11471
		private static readonly IntPtr NativeMethodInfoPtr_SetOwner_Public_Void_IdentityReference_0;

		// Token: 0x04002CD0 RID: 11472
		private static readonly IntPtr NativeMethodInfoPtr_SetSecurityDescriptorBinaryForm_Public_Void_Il2CppStructArray_1_Byte_AccessControlSections_0;

		// Token: 0x04002CD1 RID: 11473
		private static readonly IntPtr NativeMethodInfoPtr_CopySddlForm_Private_Void_CommonSecurityDescriptor_AccessControlSections_0;

		// Token: 0x04002CD2 RID: 11474
		private static readonly IntPtr NativeMethodInfoPtr_ModifyAccess_Protected_Abstract_Virtual_New_Boolean_AccessControlModification_AccessRule_byref_Boolean_0;

		// Token: 0x04002CD3 RID: 11475
		private static readonly IntPtr NativeMethodInfoPtr_Reading_Private_Void_0;

		// Token: 0x04002CD4 RID: 11476
		private static readonly IntPtr NativeMethodInfoPtr_ReadLock_Protected_Void_0;

		// Token: 0x04002CD5 RID: 11477
		private static readonly IntPtr NativeMethodInfoPtr_ReadUnlock_Protected_Void_0;

		// Token: 0x04002CD6 RID: 11478
		private static readonly IntPtr NativeMethodInfoPtr_Writing_Private_Void_0;

		// Token: 0x04002CD7 RID: 11479
		private static readonly IntPtr NativeMethodInfoPtr_WriteLock_Protected_Void_0;

		// Token: 0x04002CD8 RID: 11480
		private static readonly IntPtr NativeMethodInfoPtr_WriteUnlock_Protected_Void_0;

		// Token: 0x04002CD9 RID: 11481
		private static readonly IntPtr NativeMethodInfoPtr_SidFromIR_Internal_Static_SecurityIdentifier_IdentityReference_0;

		// Token: 0x04002CDA RID: 11482
		private static readonly IntPtr NativeMethodInfoPtr_SetAccessControlSectionsModified_Private_Void_AccessControlSections_Boolean_0;
	}
}
