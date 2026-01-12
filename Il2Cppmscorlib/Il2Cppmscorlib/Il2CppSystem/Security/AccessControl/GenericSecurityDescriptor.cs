using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200040C RID: 1036
	public class GenericSecurityDescriptor : Object
	{
		// Token: 0x0600329E RID: 12958 RVA: 0x0011C42C File Offset: 0x0011A62C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericSecurityDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x0600329F RID: 12959 RVA: 0x0011C478 File Offset: 0x0011A678
		public unsafe int BinaryLength
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1318061, RefRangeEnd = 1318063, XrefRangeStart = 1318056, XrefRangeEnd = 1318061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x0011C4C8 File Offset: 0x0011A6C8
		public unsafe virtual ControlFlags ControlFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Abstract_Virtual_New_get_ControlFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060032A1 RID: 12961 RVA: 0x0011C524 File Offset: 0x0011A724
		// (set) Token: 0x060032A2 RID: 12962 RVA: 0x0011C588 File Offset: 0x0011A788
		public unsafe virtual SecurityIdentifier Group
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Abstract_Virtual_New_get_SecurityIdentifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x0011C5EC File Offset: 0x0011A7EC
		// (set) Token: 0x060032A4 RID: 12964 RVA: 0x0011C650 File Offset: 0x0011A850
		public unsafe virtual SecurityIdentifier Owner
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Abstract_Virtual_New_get_SecurityIdentifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x0011C6B4 File Offset: 0x0011A8B4
		public unsafe static byte Revision
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_get_Revision_Public_Static_get_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060032A6 RID: 12966 RVA: 0x0011C6F8 File Offset: 0x0011A8F8
		public unsafe virtual GenericAcl InternalDacl
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_New_get_GenericAcl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060032A7 RID: 12967 RVA: 0x0011C75C File Offset: 0x0011A95C
		public unsafe virtual GenericAcl InternalSacl
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_New_get_GenericAcl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x0011C7C0 File Offset: 0x0011A9C0
		public unsafe virtual byte InternalReservedField
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_New_get_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x0011C81C File Offset: 0x0011AA1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318074, RefRangeEnd = 1318075, XrefRangeStart = 1318063, XrefRangeEnd = 1318074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x0011C888 File Offset: 0x0011AA88
		public unsafe virtual bool DaclIsUnmodifiedAefa
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericSecurityDescriptor.NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x0011C8E4 File Offset: 0x0011AAE4
		public unsafe bool DaclPresent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_get_DaclPresent_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060032AC RID: 12972 RVA: 0x0011C934 File Offset: 0x0011AB34
		public unsafe bool SaclPresent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_get_SaclPresent_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x0011C984 File Offset: 0x0011AB84
		[CallerCount(0)]
		public unsafe void WriteUShort(ushort val, Il2CppStructArray<byte> buffer, int offset)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x0011CA04 File Offset: 0x0011AC04
		[CallerCount(0)]
		public unsafe void WriteInt(int val, Il2CppStructArray<byte> buffer, int offset)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericSecurityDescriptor.NativeMethodInfoPtr_WriteInt_Private_Void_Int32_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x0011CA84 File Offset: 0x0011AC84
		// Note: this type is marked as 'beforefieldinit'.
		static GenericSecurityDescriptor()
		{
			Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "GenericSecurityDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr);
			GenericSecurityDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670427);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670428);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Abstract_Virtual_New_get_ControlFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670429);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Abstract_Virtual_New_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670430);
			GenericSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670431);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Abstract_Virtual_New_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670432);
			GenericSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670433);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_Revision_Public_Static_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670434);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_New_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670435);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_New_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670436);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_New_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670437);
			GenericSecurityDescriptor.NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670438);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670439);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_DaclPresent_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670440);
			GenericSecurityDescriptor.NativeMethodInfoPtr_get_SaclPresent_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670441);
			GenericSecurityDescriptor.NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670442);
			GenericSecurityDescriptor.NativeMethodInfoPtr_WriteInt_Private_Void_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericSecurityDescriptor>.NativeClassPtr, 100670443);
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x0000215C File Offset: 0x0000035C
		public GenericSecurityDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002C76 RID: 11382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002C77 RID: 11383
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_get_Int32_0;

		// Token: 0x04002C78 RID: 11384
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlFlags_Public_Abstract_Virtual_New_get_ControlFlags_0;

		// Token: 0x04002C79 RID: 11385
		private static readonly IntPtr NativeMethodInfoPtr_get_Group_Public_Abstract_Virtual_New_get_SecurityIdentifier_0;

		// Token: 0x04002C7A RID: 11386
		private static readonly IntPtr NativeMethodInfoPtr_set_Group_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0;

		// Token: 0x04002C7B RID: 11387
		private static readonly IntPtr NativeMethodInfoPtr_get_Owner_Public_Abstract_Virtual_New_get_SecurityIdentifier_0;

		// Token: 0x04002C7C RID: 11388
		private static readonly IntPtr NativeMethodInfoPtr_set_Owner_Public_Abstract_Virtual_New_set_Void_SecurityIdentifier_0;

		// Token: 0x04002C7D RID: 11389
		private static readonly IntPtr NativeMethodInfoPtr_get_Revision_Public_Static_get_Byte_0;

		// Token: 0x04002C7E RID: 11390
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_New_get_GenericAcl_0;

		// Token: 0x04002C7F RID: 11391
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_New_get_GenericAcl_0;

		// Token: 0x04002C80 RID: 11392
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_New_get_Byte_0;

		// Token: 0x04002C81 RID: 11393
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C82 RID: 11394
		private static readonly IntPtr NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x04002C83 RID: 11395
		private static readonly IntPtr NativeMethodInfoPtr_get_DaclPresent_Private_get_Boolean_0;

		// Token: 0x04002C84 RID: 11396
		private static readonly IntPtr NativeMethodInfoPtr_get_SaclPresent_Private_get_Boolean_0;

		// Token: 0x04002C85 RID: 11397
		private static readonly IntPtr NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C86 RID: 11398
		private static readonly IntPtr NativeMethodInfoPtr_WriteInt_Private_Void_Int32_Il2CppStructArray_1_Byte_Int32_0;
	}
}
