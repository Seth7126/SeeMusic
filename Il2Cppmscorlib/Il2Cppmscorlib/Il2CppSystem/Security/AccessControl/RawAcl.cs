using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000418 RID: 1048
	public sealed class RawAcl : GenericAcl
	{
		// Token: 0x06003325 RID: 13093 RVA: 0x0011F648 File Offset: 0x0011D848
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1318516, RefRangeEnd = 1318520, XrefRangeStart = 1318504, XrefRangeEnd = 1318516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RawAcl(byte revision, int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RawAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref revision;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr__ctor_Public_Void_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x0011F6B8 File Offset: 0x0011D8B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318540, RefRangeEnd = 1318543, XrefRangeStart = 1318520, XrefRangeEnd = 1318540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RawAcl(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RawAcl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06003327 RID: 13095 RVA: 0x0011F730 File Offset: 0x0011D930
		public unsafe override int BinaryLength
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318543, XrefRangeEnd = 1318557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06003328 RID: 13096 RVA: 0x0011F780 File Offset: 0x0011D980
		public unsafe override int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318557, XrefRangeEnd = 1318558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B20 RID: 2848
		public unsafe override GenericAce this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318558, XrefRangeEnd = 1318562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_get_Item_Public_Virtual_get_GenericAce_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318562, XrefRangeEnd = 1318566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Int32_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x0011F8A4 File Offset: 0x0011DAA4
		public unsafe override byte Revision
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_get_Revision_Public_Virtual_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x0011F8F4 File Offset: 0x0011DAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318566, XrefRangeEnd = 1318581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x0011F960 File Offset: 0x0011DB60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318581, XrefRangeEnd = 1318593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsertAce(int index, GenericAce ace)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ace);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_InsertAce_Public_Void_Int32_GenericAce_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x0011F9CC File Offset: 0x0011DBCC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318597, RefRangeEnd = 1318600, XrefRangeStart = 1318593, XrefRangeEnd = 1318597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAce(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_RemoveAce_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x0011FA20 File Offset: 0x0011DC20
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x0011FAA0 File Offset: 0x0011DCA0
		[CallerCount(0)]
		public unsafe ushort ReadUShort(Il2CppStructArray<byte> buffer, int offset)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawAcl.NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x0011FB1C File Offset: 0x0011DD1C
		// Note: this type is marked as 'beforefieldinit'.
		static RawAcl()
		{
			Il2CppClassPointerStore<RawAcl>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "RawAcl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RawAcl>.NativeClassPtr);
			RawAcl.NativeFieldInfoPtr_revision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, "revision");
			RawAcl.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, "list");
			RawAcl.NativeMethodInfoPtr__ctor_Public_Void_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670515);
			RawAcl.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670516);
			RawAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670517);
			RawAcl.NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670518);
			RawAcl.NativeMethodInfoPtr_get_Item_Public_Virtual_get_GenericAce_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670519);
			RawAcl.NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Int32_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670520);
			RawAcl.NativeMethodInfoPtr_get_Revision_Public_Virtual_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670521);
			RawAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670522);
			RawAcl.NativeMethodInfoPtr_InsertAce_Public_Void_Int32_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670523);
			RawAcl.NativeMethodInfoPtr_RemoveAce_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670524);
			RawAcl.NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670525);
			RawAcl.NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawAcl>.NativeClassPtr, 100670526);
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00119410 File Offset: 0x00117610
		public RawAcl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06003333 RID: 13107 RVA: 0x0011FC64 File Offset: 0x0011DE64
		// (set) Token: 0x06003334 RID: 13108 RVA: 0x0011FC8C File Offset: 0x0011DE8C
		public unsafe byte revision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawAcl.NativeFieldInfoPtr_revision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawAcl.NativeFieldInfoPtr_revision)) = value;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x0011FCB0 File Offset: 0x0011DEB0
		// (set) Token: 0x06003336 RID: 13110 RVA: 0x0011FCE4 File Offset: 0x0011DEE4
		public unsafe List<GenericAce> list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawAcl.NativeFieldInfoPtr_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GenericAce>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawAcl.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002CE7 RID: 11495
		private static readonly IntPtr NativeFieldInfoPtr_revision;

		// Token: 0x04002CE8 RID: 11496
		private static readonly IntPtr NativeFieldInfoPtr_list;

		// Token: 0x04002CE9 RID: 11497
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Byte_Int32_0;

		// Token: 0x04002CEA RID: 11498
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CEB RID: 11499
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Virtual_get_Int32_0;

		// Token: 0x04002CEC RID: 11500
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_get_Int32_0;

		// Token: 0x04002CED RID: 11501
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_GenericAce_Int32_0;

		// Token: 0x04002CEE RID: 11502
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Virtual_set_Void_Int32_GenericAce_0;

		// Token: 0x04002CEF RID: 11503
		private static readonly IntPtr NativeMethodInfoPtr_get_Revision_Public_Virtual_get_Byte_0;

		// Token: 0x04002CF0 RID: 11504
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Virtual_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CF1 RID: 11505
		private static readonly IntPtr NativeMethodInfoPtr_InsertAce_Public_Void_Int32_GenericAce_0;

		// Token: 0x04002CF2 RID: 11506
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAce_Public_Void_Int32_0;

		// Token: 0x04002CF3 RID: 11507
		private static readonly IntPtr NativeMethodInfoPtr_WriteUShort_Private_Void_UInt16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CF4 RID: 11508
		private static readonly IntPtr NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0;
	}
}
