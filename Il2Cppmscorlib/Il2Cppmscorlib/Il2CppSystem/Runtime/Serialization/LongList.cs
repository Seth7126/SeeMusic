using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C9 RID: 1225
	[Serializable]
	public class LongList : Object
	{
		// Token: 0x06003B7F RID: 15231 RVA: 0x0014837C File Offset: 0x0014657C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328213, XrefRangeEnd = 1328218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LongList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LongList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B80 RID: 15232 RVA: 0x001483C8 File Offset: 0x001465C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328218, XrefRangeEnd = 1328223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LongList(int startingSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LongList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startingSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B81 RID: 15233 RVA: 0x00148428 File Offset: 0x00146628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328223, XrefRangeEnd = 1328228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_Add_Internal_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06003B82 RID: 15234 RVA: 0x0014847C File Offset: 0x0014667C
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x001484CC File Offset: 0x001466CC
		[CallerCount(0)]
		public unsafe void StartEnumeration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_StartEnumeration_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x00148510 File Offset: 0x00146710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328228, XrefRangeEnd = 1328229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_MoveNext_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06003B85 RID: 15237 RVA: 0x00148560 File Offset: 0x00146760
		public unsafe long Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_get_Current_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x001485B0 File Offset: 0x001467B0
		[CallerCount(0)]
		public unsafe bool RemoveElement(long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_RemoveElement_Internal_Boolean_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x00148614 File Offset: 0x00146814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328229, XrefRangeEnd = 1328235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnlargeArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LongList.NativeMethodInfoPtr_EnlargeArray_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x00148658 File Offset: 0x00146858
		// Note: this type is marked as 'beforefieldinit'.
		static LongList()
		{
			Il2CppClassPointerStore<LongList>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "LongList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LongList>.NativeClassPtr);
			LongList.NativeFieldInfoPtr_m_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LongList>.NativeClassPtr, "m_values");
			LongList.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LongList>.NativeClassPtr, "m_count");
			LongList.NativeFieldInfoPtr_m_totalItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LongList>.NativeClassPtr, "m_totalItems");
			LongList.NativeFieldInfoPtr_m_currentItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LongList>.NativeClassPtr, "m_currentItem");
			LongList.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671514);
			LongList.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671515);
			LongList.NativeMethodInfoPtr_Add_Internal_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671516);
			LongList.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671517);
			LongList.NativeMethodInfoPtr_StartEnumeration_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671518);
			LongList.NativeMethodInfoPtr_MoveNext_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671519);
			LongList.NativeMethodInfoPtr_get_Current_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671520);
			LongList.NativeMethodInfoPtr_RemoveElement_Internal_Boolean_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671521);
			LongList.NativeMethodInfoPtr_EnlargeArray_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LongList>.NativeClassPtr, 100671522);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x0000215C File Offset: 0x0000035C
		public LongList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x0014878C File Offset: 0x0014698C
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x001487C0 File Offset: 0x001469C0
		public unsafe Il2CppStructArray<long> m_values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x001487E8 File Offset: 0x001469E8
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x00148810 File Offset: 0x00146A10
		public unsafe int m_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_count)) = value;
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x00148834 File Offset: 0x00146A34
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x0014885C File Offset: 0x00146A5C
		public unsafe int m_totalItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_totalItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_totalItems)) = value;
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x00148880 File Offset: 0x00146A80
		// (set) Token: 0x06003B91 RID: 15249 RVA: 0x001488A8 File Offset: 0x00146AA8
		public unsafe int m_currentItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_currentItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LongList.NativeFieldInfoPtr_m_currentItem)) = value;
			}
		}

		// Token: 0x04003270 RID: 12912
		private static readonly IntPtr NativeFieldInfoPtr_m_values;

		// Token: 0x04003271 RID: 12913
		private static readonly IntPtr NativeFieldInfoPtr_m_count;

		// Token: 0x04003272 RID: 12914
		private static readonly IntPtr NativeFieldInfoPtr_m_totalItems;

		// Token: 0x04003273 RID: 12915
		private static readonly IntPtr NativeFieldInfoPtr_m_currentItem;

		// Token: 0x04003274 RID: 12916
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003275 RID: 12917
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04003276 RID: 12918
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_Int64_0;

		// Token: 0x04003277 RID: 12919
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Internal_get_Int32_0;

		// Token: 0x04003278 RID: 12920
		private static readonly IntPtr NativeMethodInfoPtr_StartEnumeration_Internal_Void_0;

		// Token: 0x04003279 RID: 12921
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Internal_Boolean_0;

		// Token: 0x0400327A RID: 12922
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_get_Int64_0;

		// Token: 0x0400327B RID: 12923
		private static readonly IntPtr NativeMethodInfoPtr_RemoveElement_Internal_Boolean_Int64_0;

		// Token: 0x0400327C RID: 12924
		private static readonly IntPtr NativeMethodInfoPtr_EnlargeArray_Private_Void_0;
	}
}
