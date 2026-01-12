using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x0200040B RID: 1035
	public class GenericAcl : Object
	{
		// Token: 0x06003289 RID: 12937 RVA: 0x0011BD34 File Offset: 0x00119F34
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenericAcl()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x0011BD80 File Offset: 0x00119F80
		public unsafe virtual int BinaryLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x0011BDDC File Offset: 0x00119FDC
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x0011BE38 File Offset: 0x0011A038
		public unsafe virtual bool IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AF0 RID: 2800
		public unsafe virtual GenericAce this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_GenericAce_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAce>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_set_Item_Public_Abstract_Virtual_New_set_Void_Int32_GenericAce_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x0011BF74 File Offset: 0x0011A174
		public unsafe virtual byte Revision
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_get_Revision_Public_Abstract_Virtual_New_get_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x0011BFD0 File Offset: 0x0011A1D0
		public unsafe virtual Object SyncRoot
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x0011C034 File Offset: 0x0011A234
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318037, RefRangeEnd = 1318038, XrefRangeStart = 1318035, XrefRangeEnd = 1318037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<GenericAce> array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_GenericAce_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x0011C0A0 File Offset: 0x0011A2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318038, XrefRangeEnd = 1318044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Collections_ICollection_CopyTo(Array array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x0011C10C File Offset: 0x0011A30C
		[CallerCount(0)]
		public unsafe virtual void GetBinaryForm(Il2CppStructArray<byte> binaryForm, int offset)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GenericAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x0011C184 File Offset: 0x0011A384
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1318049, RefRangeEnd = 1318051, XrefRangeStart = 1318044, XrefRangeEnd = 1318049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AceEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr_GetEnumerator_Public_AceEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AceEnumerator>(intPtr3) : null;
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x0011C1DC File Offset: 0x0011A3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318051, XrefRangeEnd = 1318056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenericAcl.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x0011C234 File Offset: 0x0011A434
		// Note: this type is marked as 'beforefieldinit'.
		static GenericAcl()
		{
			Il2CppClassPointerStore<GenericAcl>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "GenericAcl");
			GenericAcl.NativeFieldInfoPtr_AclRevision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, "AclRevision");
			GenericAcl.NativeFieldInfoPtr_AclRevisionDS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, "AclRevisionDS");
			GenericAcl.NativeFieldInfoPtr_MaxBinaryLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, "MaxBinaryLength");
			GenericAcl.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670414);
			GenericAcl.NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670415);
			GenericAcl.NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670416);
			GenericAcl.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670417);
			GenericAcl.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_GenericAce_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670418);
			GenericAcl.NativeMethodInfoPtr_set_Item_Public_Abstract_Virtual_New_set_Void_Int32_GenericAce_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670419);
			GenericAcl.NativeMethodInfoPtr_get_Revision_Public_Abstract_Virtual_New_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670420);
			GenericAcl.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670421);
			GenericAcl.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_GenericAce_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670422);
			GenericAcl.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670423);
			GenericAcl.NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670424);
			GenericAcl.NativeMethodInfoPtr_GetEnumerator_Public_AceEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670425);
			GenericAcl.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenericAcl>.NativeClassPtr, 100670426);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x0000215C File Offset: 0x0000035C
		public GenericAcl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x0011C39C File Offset: 0x0011A59C
		// (set) Token: 0x06003299 RID: 12953 RVA: 0x0011C3BA File Offset: 0x0011A5BA
		public unsafe static byte AclRevision
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(GenericAcl.NativeFieldInfoPtr_AclRevision, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericAcl.NativeFieldInfoPtr_AclRevision, (void*)(&value));
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x0011C3CC File Offset: 0x0011A5CC
		// (set) Token: 0x0600329B RID: 12955 RVA: 0x0011C3EA File Offset: 0x0011A5EA
		public unsafe static byte AclRevisionDS
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(GenericAcl.NativeFieldInfoPtr_AclRevisionDS, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericAcl.NativeFieldInfoPtr_AclRevisionDS, (void*)(&value));
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x0011C3FC File Offset: 0x0011A5FC
		// (set) Token: 0x0600329D RID: 12957 RVA: 0x0011C41A File Offset: 0x0011A61A
		public unsafe static int MaxBinaryLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GenericAcl.NativeFieldInfoPtr_MaxBinaryLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenericAcl.NativeFieldInfoPtr_MaxBinaryLength, (void*)(&value));
			}
		}

		// Token: 0x04002C66 RID: 11366
		private static readonly IntPtr NativeFieldInfoPtr_AclRevision;

		// Token: 0x04002C67 RID: 11367
		private static readonly IntPtr NativeFieldInfoPtr_AclRevisionDS;

		// Token: 0x04002C68 RID: 11368
		private static readonly IntPtr NativeFieldInfoPtr_MaxBinaryLength;

		// Token: 0x04002C69 RID: 11369
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002C6A RID: 11370
		private static readonly IntPtr NativeMethodInfoPtr_get_BinaryLength_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002C6B RID: 11371
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04002C6C RID: 11372
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04002C6D RID: 11373
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_GenericAce_Int32_0;

		// Token: 0x04002C6E RID: 11374
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_Abstract_Virtual_New_set_Void_Int32_GenericAce_0;

		// Token: 0x04002C6F RID: 11375
		private static readonly IntPtr NativeMethodInfoPtr_get_Revision_Public_Abstract_Virtual_New_get_Byte_0;

		// Token: 0x04002C70 RID: 11376
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_New_get_Object_0;

		// Token: 0x04002C71 RID: 11377
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_GenericAce_Int32_0;

		// Token: 0x04002C72 RID: 11378
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x04002C73 RID: 11379
		private static readonly IntPtr NativeMethodInfoPtr_GetBinaryForm_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C74 RID: 11380
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_AceEnumerator_0;

		// Token: 0x04002C75 RID: 11381
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
	}
}
