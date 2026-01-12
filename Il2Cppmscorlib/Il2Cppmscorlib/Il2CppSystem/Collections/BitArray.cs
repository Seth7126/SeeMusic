using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections
{
	// Token: 0x020006DF RID: 1759
	[Serializable]
	public sealed class BitArray : Object
	{
		// Token: 0x0600557C RID: 21884 RVA: 0x001CD2CC File Offset: 0x001CB4CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1357365, RefRangeEnd = 1357368, XrefRangeStart = 1357358, XrefRangeEnd = 1357365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitArray(int length)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x001CD32C File Offset: 0x001CB52C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1357375, RefRangeEnd = 1357376, XrefRangeStart = 1357368, XrefRangeEnd = 1357375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitArray(int length, bool defaultValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600557E RID: 21886 RVA: 0x001CD39C File Offset: 0x001CB59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357376, XrefRangeEnd = 1357383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BitArray(BitArray bits)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bits);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr__ctor_Public_Void_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001599 RID: 5529
		public unsafe bool this[int index]
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1357384, RefRangeEnd = 1357393, XrefRangeStart = 1357383, XrefRangeEnd = 1357384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1357393, RefRangeEnd = 1357398, XrefRangeStart = 1357393, XrefRangeEnd = 1357393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005581 RID: 21889 RVA: 0x001CD4CC File Offset: 0x001CB6CC
		[CallerCount(76)]
		[CachedScanResults(RefRangeStart = 1357398, RefRangeEnd = 1357474, XrefRangeStart = 1357398, XrefRangeEnd = 1357398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Get(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Get_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005582 RID: 21890 RVA: 0x001CD530 File Offset: 0x001CB730
		[CallerCount(61)]
		[CachedScanResults(RefRangeStart = 1357474, RefRangeEnd = 1357535, XrefRangeStart = 1357474, XrefRangeEnd = 1357474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(int index, bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005583 RID: 21891 RVA: 0x001CD598 File Offset: 0x001CB798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1357535, RefRangeEnd = 1357536, XrefRangeStart = 1357535, XrefRangeEnd = 1357535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAll(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_SetAll_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06005584 RID: 21892 RVA: 0x001CD5EC File Offset: 0x001CB7EC
		// (set) Token: 0x06005585 RID: 21893 RVA: 0x001CD63C File Offset: 0x001CB83C
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1357542, RefRangeEnd = 1357543, XrefRangeStart = 1357536, XrefRangeEnd = 1357542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005586 RID: 21894 RVA: 0x001CD690 File Offset: 0x001CB890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357543, XrefRangeEnd = 1357556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Array array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06005587 RID: 21895 RVA: 0x001CD6FC File Offset: 0x001CB8FC
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06005588 RID: 21896 RVA: 0x001CD74C File Offset: 0x001CB94C
		public unsafe Object SyncRoot
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357556, XrefRangeEnd = 1357561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06005589 RID: 21897 RVA: 0x001CD7A4 File Offset: 0x001CB9A4
		public unsafe bool IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600558A RID: 21898 RVA: 0x001CD7F4 File Offset: 0x001CB9F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357561, XrefRangeEnd = 1357571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600558B RID: 21899 RVA: 0x001CD84C File Offset: 0x001CBA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357571, XrefRangeEnd = 1357576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600558C RID: 21900 RVA: 0x001CD8A4 File Offset: 0x001CBAA4
		[CallerCount(0)]
		public unsafe static int GetArrayLength(int n, int div)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref div;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.NativeMethodInfoPtr_GetArrayLength_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600558D RID: 21901 RVA: 0x001CD90C File Offset: 0x001CBB0C
		// Note: this type is marked as 'beforefieldinit'.
		static BitArray()
		{
			Il2CppClassPointerStore<BitArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections", "BitArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitArray>.NativeClassPtr);
			BitArray.NativeFieldInfoPtr_m_array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "m_array");
			BitArray.NativeFieldInfoPtr_m_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "m_length");
			BitArray.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "_version");
			BitArray.NativeFieldInfoPtr__syncRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "_syncRoot");
			BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674680);
			BitArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674681);
			BitArray.NativeMethodInfoPtr__ctor_Public_Void_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674682);
			BitArray.NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674683);
			BitArray.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674684);
			BitArray.NativeMethodInfoPtr_Get_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674685);
			BitArray.NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674686);
			BitArray.NativeMethodInfoPtr_SetAll_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674687);
			BitArray.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674688);
			BitArray.NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674689);
			BitArray.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674690);
			BitArray.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674691);
			BitArray.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674692);
			BitArray.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674693);
			BitArray.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674694);
			BitArray.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674695);
			BitArray.NativeMethodInfoPtr_GetArrayLength_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray>.NativeClassPtr, 100674696);
		}

		// Token: 0x0600558E RID: 21902 RVA: 0x0000215C File Offset: 0x0000035C
		public BitArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x0600558F RID: 21903 RVA: 0x001CDAE0 File Offset: 0x001CBCE0
		// (set) Token: 0x06005590 RID: 21904 RVA: 0x001CDB14 File Offset: 0x001CBD14
		public unsafe Il2CppStructArray<int> m_array
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_array);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_array), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06005591 RID: 21905 RVA: 0x001CDB3C File Offset: 0x001CBD3C
		// (set) Token: 0x06005592 RID: 21906 RVA: 0x001CDB64 File Offset: 0x001CBD64
		public unsafe int m_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr_m_length)) = value;
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06005593 RID: 21907 RVA: 0x001CDB88 File Offset: 0x001CBD88
		// (set) Token: 0x06005594 RID: 21908 RVA: 0x001CDBB0 File Offset: 0x001CBDB0
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06005595 RID: 21909 RVA: 0x001CDBD4 File Offset: 0x001CBDD4
		// (set) Token: 0x06005596 RID: 21910 RVA: 0x001CDC08 File Offset: 0x001CBE08
		public unsafe Object _syncRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr__syncRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.NativeFieldInfoPtr__syncRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004821 RID: 18465
		private static readonly IntPtr NativeFieldInfoPtr_m_array;

		// Token: 0x04004822 RID: 18466
		private static readonly IntPtr NativeFieldInfoPtr_m_length;

		// Token: 0x04004823 RID: 18467
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x04004824 RID: 18468
		private static readonly IntPtr NativeFieldInfoPtr__syncRoot;

		// Token: 0x04004825 RID: 18469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04004826 RID: 18470
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

		// Token: 0x04004827 RID: 18471
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BitArray_0;

		// Token: 0x04004828 RID: 18472
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0;

		// Token: 0x04004829 RID: 18473
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0;

		// Token: 0x0400482A RID: 18474
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Boolean_Int32_0;

		// Token: 0x0400482B RID: 18475
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_Int32_Boolean_0;

		// Token: 0x0400482C RID: 18476
		private static readonly IntPtr NativeMethodInfoPtr_SetAll_Public_Void_Boolean_0;

		// Token: 0x0400482D RID: 18477
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x0400482E RID: 18478
		private static readonly IntPtr NativeMethodInfoPtr_set_Length_Public_set_Void_Int32_0;

		// Token: 0x0400482F RID: 18479
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x04004830 RID: 18480
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04004831 RID: 18481
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x04004832 RID: 18482
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04004833 RID: 18483
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04004834 RID: 18484
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04004835 RID: 18485
		private static readonly IntPtr NativeMethodInfoPtr_GetArrayLength_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x020006E0 RID: 1760
		[Serializable]
		public class BitArrayEnumeratorSimple : Object
		{
			// Token: 0x06005597 RID: 21911 RVA: 0x001CDC30 File Offset: 0x001CBE30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357345, XrefRangeEnd = 1357347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BitArrayEnumeratorSimple(BitArray bitarray)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitarray);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr__ctor_Internal_Void_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005598 RID: 21912 RVA: 0x001CDC94 File Offset: 0x001CBE94
			[CallerCount(107)]
			[CachedScanResults(RefRangeStart = 276925, RefRangeEnd = 277032, XrefRangeStart = 276925, XrefRangeEnd = 277032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Object Clone()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x06005599 RID: 21913 RVA: 0x001CDCEC File Offset: 0x001CBEEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357347, XrefRangeEnd = 1357352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170015A2 RID: 5538
			// (get) Token: 0x0600559A RID: 21914 RVA: 0x001CDD48 File Offset: 0x001CBF48
			public unsafe virtual Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1357352, XrefRangeEnd = 1357358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600559B RID: 21915 RVA: 0x001CDDAC File Offset: 0x001CBFAC
			[CallerCount(0)]
			public unsafe virtual void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600559C RID: 21916 RVA: 0x001CDDF0 File Offset: 0x001CBFF0
			// Note: this type is marked as 'beforefieldinit'.
			static BitArrayEnumeratorSimple()
			{
				Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BitArray>.NativeClassPtr, "BitArrayEnumeratorSimple");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr);
				BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_bitarray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, "bitarray");
				BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, "index");
				BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, "version");
				BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_currentElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, "currentElement");
				BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr__ctor_Internal_Void_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, 100674697);
				BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, 100674698);
				BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, 100674699);
				BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, 100674700);
				BitArray.BitArrayEnumeratorSimple.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitArray.BitArrayEnumeratorSimple>.NativeClassPtr, 100674701);
			}

			// Token: 0x0600559D RID: 21917 RVA: 0x0000215C File Offset: 0x0000035C
			public BitArrayEnumeratorSimple(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700159E RID: 5534
			// (get) Token: 0x0600559E RID: 21918 RVA: 0x001CDED0 File Offset: 0x001CC0D0
			// (set) Token: 0x0600559F RID: 21919 RVA: 0x001CDF04 File Offset: 0x001CC104
			public unsafe BitArray bitarray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_bitarray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_bitarray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700159F RID: 5535
			// (get) Token: 0x060055A0 RID: 21920 RVA: 0x001CDF2C File Offset: 0x001CC12C
			// (set) Token: 0x060055A1 RID: 21921 RVA: 0x001CDF54 File Offset: 0x001CC154
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x170015A0 RID: 5536
			// (get) Token: 0x060055A2 RID: 21922 RVA: 0x001CDF78 File Offset: 0x001CC178
			// (set) Token: 0x060055A3 RID: 21923 RVA: 0x001CDFA0 File Offset: 0x001CC1A0
			public unsafe int version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_version)) = value;
				}
			}

			// Token: 0x170015A1 RID: 5537
			// (get) Token: 0x060055A4 RID: 21924 RVA: 0x001CDFC4 File Offset: 0x001CC1C4
			// (set) Token: 0x060055A5 RID: 21925 RVA: 0x001CDFEC File Offset: 0x001CC1EC
			public unsafe bool currentElement
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_currentElement);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitArray.BitArrayEnumeratorSimple.NativeFieldInfoPtr_currentElement)) = value;
				}
			}

			// Token: 0x04004836 RID: 18486
			private static readonly IntPtr NativeFieldInfoPtr_bitarray;

			// Token: 0x04004837 RID: 18487
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04004838 RID: 18488
			private static readonly IntPtr NativeFieldInfoPtr_version;

			// Token: 0x04004839 RID: 18489
			private static readonly IntPtr NativeFieldInfoPtr_currentElement;

			// Token: 0x0400483A RID: 18490
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BitArray_0;

			// Token: 0x0400483B RID: 18491
			private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

			// Token: 0x0400483C RID: 18492
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_New_Boolean_0;

			// Token: 0x0400483D RID: 18493
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_New_get_Object_0;

			// Token: 0x0400483E RID: 18494
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
		}
	}
}
