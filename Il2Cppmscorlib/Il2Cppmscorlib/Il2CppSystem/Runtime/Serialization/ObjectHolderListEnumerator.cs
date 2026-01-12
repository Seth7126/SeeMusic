using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004CB RID: 1227
	public class ObjectHolderListEnumerator : Object
	{
		// Token: 0x06003B9F RID: 15263 RVA: 0x00148CA4 File Offset: 0x00146EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328267, XrefRangeEnd = 1328269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolderListEnumerator(ObjectHolderList list, bool isFixupEnumerator)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFixupEnumerator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderListEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_ObjectHolderList_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x00148D1C File Offset: 0x00146F1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328269, RefRangeEnd = 1328270, XrefRangeStart = 1328269, XrefRangeEnd = 1328269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderListEnumerator.NativeMethodInfoPtr_MoveNext_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x00148D6C File Offset: 0x00146F6C
		public unsafe ObjectHolder Current
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderListEnumerator.NativeMethodInfoPtr_get_Current_Internal_get_ObjectHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectHolder>(intPtr3) : null;
			}
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x00148DC4 File Offset: 0x00146FC4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectHolderListEnumerator()
		{
			Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ObjectHolderListEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr);
			ObjectHolderListEnumerator.NativeFieldInfoPtr_m_isFixupEnumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, "m_isFixupEnumerator");
			ObjectHolderListEnumerator.NativeFieldInfoPtr_m_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, "m_list");
			ObjectHolderListEnumerator.NativeFieldInfoPtr_m_startingVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, "m_startingVersion");
			ObjectHolderListEnumerator.NativeFieldInfoPtr_m_currPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, "m_currPos");
			ObjectHolderListEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_ObjectHolderList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, 100671530);
			ObjectHolderListEnumerator.NativeMethodInfoPtr_MoveNext_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, 100671531);
			ObjectHolderListEnumerator.NativeMethodInfoPtr_get_Current_Internal_get_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderListEnumerator>.NativeClassPtr, 100671532);
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectHolderListEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06003BA4 RID: 15268 RVA: 0x00148E80 File Offset: 0x00147080
		// (set) Token: 0x06003BA5 RID: 15269 RVA: 0x00148EA8 File Offset: 0x001470A8
		public unsafe bool m_isFixupEnumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_isFixupEnumerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_isFixupEnumerator)) = value;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003BA6 RID: 15270 RVA: 0x00148ECC File Offset: 0x001470CC
		// (set) Token: 0x06003BA7 RID: 15271 RVA: 0x00148F00 File Offset: 0x00147100
		public unsafe ObjectHolderList m_list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectHolderList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x00148F28 File Offset: 0x00147128
		// (set) Token: 0x06003BA9 RID: 15273 RVA: 0x00148F50 File Offset: 0x00147150
		public unsafe int m_startingVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_startingVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_startingVersion)) = value;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x00148F74 File Offset: 0x00147174
		// (set) Token: 0x06003BAB RID: 15275 RVA: 0x00148F9C File Offset: 0x0014719C
		public unsafe int m_currPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_currPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderListEnumerator.NativeFieldInfoPtr_m_currPos)) = value;
			}
		}

		// Token: 0x04003286 RID: 12934
		private static readonly IntPtr NativeFieldInfoPtr_m_isFixupEnumerator;

		// Token: 0x04003287 RID: 12935
		private static readonly IntPtr NativeFieldInfoPtr_m_list;

		// Token: 0x04003288 RID: 12936
		private static readonly IntPtr NativeFieldInfoPtr_m_startingVersion;

		// Token: 0x04003289 RID: 12937
		private static readonly IntPtr NativeFieldInfoPtr_m_currPos;

		// Token: 0x0400328A RID: 12938
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ObjectHolderList_Boolean_0;

		// Token: 0x0400328B RID: 12939
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Internal_Boolean_0;

		// Token: 0x0400328C RID: 12940
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Internal_get_ObjectHolder_0;
	}
}
