using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000413 RID: 1043
	public sealed class ObjectAce : QualifiedAce
	{
		// Token: 0x060032E4 RID: 13028 RVA: 0x0011DE74 File Offset: 0x0011C074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318236, XrefRangeEnd = 1318241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectAce(AceFlags aceFlags, AceQualifier qualifier, int accessMask, SecurityIdentifier sid, ObjectAceFlags flags, Guid type, Guid inheritedType, bool isCallback, Il2CppStructArray<byte> opaque)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aceFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref qualifier;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accessMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sid);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritedType;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCallback;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(opaque);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_ObjectAceFlags_Guid_Guid_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x0011DF74 File Offset: 0x0011C174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318241, XrefRangeEnd = 1318257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectAce(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060032E6 RID: 13030 RVA: 0x0011DFEC File Offset: 0x0011C1EC
		public unsafe override int BinaryLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318257, XrefRangeEnd = 1318258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x0011E03C File Offset: 0x0011C23C
		// (set) Token: 0x060032E8 RID: 13032 RVA: 0x0011E08C File Offset: 0x0011C28C
		public unsafe Guid InheritedObjectAceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_InheritedObjectAceType_Public_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_set_InheritedObjectAceType_Public_set_Void_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x0011E0E0 File Offset: 0x0011C2E0
		public unsafe bool InheritedObjectAceTypePresent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_InheritedObjectAceTypePresent_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060032EA RID: 13034 RVA: 0x0011E130 File Offset: 0x0011C330
		// (set) Token: 0x060032EB RID: 13035 RVA: 0x0011E180 File Offset: 0x0011C380
		public unsafe ObjectAceFlags ObjectAceFlags
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_ObjectAceFlags_Public_get_ObjectAceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_set_ObjectAceFlags_Public_set_Void_ObjectAceFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060032EC RID: 13036 RVA: 0x0011E1D4 File Offset: 0x0011C3D4
		// (set) Token: 0x060032ED RID: 13037 RVA: 0x0011E224 File Offset: 0x0011C424
		public unsafe Guid ObjectAceType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_ObjectAceType_Public_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_set_ObjectAceType_Public_set_Void_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x0011E278 File Offset: 0x0011C478
		public unsafe bool ObjectAceTypePresent
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 521060, RefRangeEnd = 521063, XrefRangeStart = 521060, XrefRangeEnd = 521063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_get_ObjectAceTypePresent_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x0011E2C8 File Offset: 0x0011C4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318258, XrefRangeEnd = 1318265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x0011E334 File Offset: 0x0011C534
		[CallerCount(0)]
		public unsafe static AceType ConvertType(AceQualifier qualifier, bool isCallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref qualifier;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCallback;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x0011E39C File Offset: 0x0011C59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318265, XrefRangeEnd = 1318267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteGuid(Guid val, Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_WriteGuid_Private_Void_Guid_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x0011E41C File Offset: 0x0011C61C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318272, RefRangeEnd = 1318274, XrefRangeStart = 1318267, XrefRangeEnd = 1318272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Guid ReadGuid(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectAce.NativeMethodInfoPtr_ReadGuid_Private_Guid_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x0011E498 File Offset: 0x0011C698
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectAce()
		{
			Il2CppClassPointerStore<ObjectAce>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "ObjectAce");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr);
			ObjectAce.NativeFieldInfoPtr_object_ace_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, "object_ace_type");
			ObjectAce.NativeFieldInfoPtr_inherited_object_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, "inherited_object_type");
			ObjectAce.NativeFieldInfoPtr_object_ace_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, "object_ace_flags");
			ObjectAce.NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_ObjectAceFlags_Guid_Guid_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670470);
			ObjectAce.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670471);
			ObjectAce.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670472);
			ObjectAce.NativeMethodInfoPtr_get_InheritedObjectAceType_Public_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670473);
			ObjectAce.NativeMethodInfoPtr_set_InheritedObjectAceType_Public_set_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670474);
			ObjectAce.NativeMethodInfoPtr_get_InheritedObjectAceTypePresent_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670475);
			ObjectAce.NativeMethodInfoPtr_get_ObjectAceFlags_Public_get_ObjectAceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670476);
			ObjectAce.NativeMethodInfoPtr_set_ObjectAceFlags_Public_set_Void_ObjectAceFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670477);
			ObjectAce.NativeMethodInfoPtr_get_ObjectAceType_Public_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670478);
			ObjectAce.NativeMethodInfoPtr_set_ObjectAceType_Public_set_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670479);
			ObjectAce.NativeMethodInfoPtr_get_ObjectAceTypePresent_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670480);
			ObjectAce.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670481);
			ObjectAce.NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670482);
			ObjectAce.NativeMethodInfoPtr_WriteGuid_Private_Void_Guid_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670483);
			ObjectAce.NativeMethodInfoPtr_ReadGuid_Private_Guid_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectAce>.NativeClassPtr, 100670484);
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x00118104 File Offset: 0x00116304
		public ObjectAce(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x0011E630 File Offset: 0x0011C830
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x0011E658 File Offset: 0x0011C858
		public unsafe Guid object_ace_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_object_ace_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_object_ace_type)) = value;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060032F7 RID: 13047 RVA: 0x0011E67C File Offset: 0x0011C87C
		// (set) Token: 0x060032F8 RID: 13048 RVA: 0x0011E6A4 File Offset: 0x0011C8A4
		public unsafe Guid inherited_object_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_inherited_object_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_inherited_object_type)) = value;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060032F9 RID: 13049 RVA: 0x0011E6C8 File Offset: 0x0011C8C8
		// (set) Token: 0x060032FA RID: 13050 RVA: 0x0011E6F0 File Offset: 0x0011C8F0
		public unsafe ObjectAceFlags object_ace_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_object_ace_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectAce.NativeFieldInfoPtr_object_ace_flags)) = value;
			}
		}

		// Token: 0x04002CAB RID: 11435
		private static readonly IntPtr NativeFieldInfoPtr_object_ace_type;

		// Token: 0x04002CAC RID: 11436
		private static readonly IntPtr NativeFieldInfoPtr_inherited_object_type;

		// Token: 0x04002CAD RID: 11437
		private static readonly IntPtr NativeFieldInfoPtr_object_ace_flags;

		// Token: 0x04002CAE RID: 11438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AceFlags_AceQualifier_Int32_SecurityIdentifier_ObjectAceFlags_Guid_Guid_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002CAF RID: 11439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CB0 RID: 11440
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0;

		// Token: 0x04002CB1 RID: 11441
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritedObjectAceType_Public_get_Guid_0;

		// Token: 0x04002CB2 RID: 11442
		private static readonly IntPtr NativeMethodInfoPtr_set_InheritedObjectAceType_Public_set_Void_Guid_0;

		// Token: 0x04002CB3 RID: 11443
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritedObjectAceTypePresent_Private_get_Boolean_0;

		// Token: 0x04002CB4 RID: 11444
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectAceFlags_Public_get_ObjectAceFlags_0;

		// Token: 0x04002CB5 RID: 11445
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectAceFlags_Public_set_Void_ObjectAceFlags_0;

		// Token: 0x04002CB6 RID: 11446
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectAceType_Public_get_Guid_0;

		// Token: 0x04002CB7 RID: 11447
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectAceType_Public_set_Void_Guid_0;

		// Token: 0x04002CB8 RID: 11448
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectAceTypePresent_Private_get_Boolean_0;

		// Token: 0x04002CB9 RID: 11449
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CBA RID: 11450
		private static readonly IntPtr NativeMethodInfoPtr_ConvertType_Private_Static_AceType_AceQualifier_Boolean_0;

		// Token: 0x04002CBB RID: 11451
		private static readonly IntPtr NativeMethodInfoPtr_WriteGuid_Private_Void_Guid_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CBC RID: 11452
		private static readonly IntPtr NativeMethodInfoPtr_ReadGuid_Private_Guid_Il2CppStructArray_1_Byte_Int32_0;
	}
}
