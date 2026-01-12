using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004CA RID: 1226
	public class ObjectHolderList : Object
	{
		// Token: 0x06003B92 RID: 15250 RVA: 0x001488CC File Offset: 0x00146ACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328235, XrefRangeEnd = 1328240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolderList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x00148918 File Offset: 0x00146B18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328240, XrefRangeEnd = 1328245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolderList(int startingSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startingSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x00148978 File Offset: 0x00146B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328245, XrefRangeEnd = 1328256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Add(ObjectHolder value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectHolderList.NativeMethodInfoPtr_Add_Internal_Virtual_New_Void_ObjectHolder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x001489DC File Offset: 0x00146BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328256, XrefRangeEnd = 1328261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectHolderListEnumerator GetFixupEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr_GetFixupEnumerator_Internal_ObjectHolderListEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectHolderListEnumerator>(intPtr3) : null;
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x00148A34 File Offset: 0x00146C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328261, XrefRangeEnd = 1328267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnlargeArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr_EnlargeArray_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06003B97 RID: 15255 RVA: 0x00148A78 File Offset: 0x00146C78
		public unsafe int Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr_get_Version_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x00148AC8 File Offset: 0x00146CC8
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectHolderList.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x00148B18 File Offset: 0x00146D18
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectHolderList()
		{
			Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ObjectHolderList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr);
			ObjectHolderList.NativeFieldInfoPtr_m_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, "m_values");
			ObjectHolderList.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, "m_count");
			ObjectHolderList.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671523);
			ObjectHolderList.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671524);
			ObjectHolderList.NativeMethodInfoPtr_Add_Internal_Virtual_New_Void_ObjectHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671525);
			ObjectHolderList.NativeMethodInfoPtr_GetFixupEnumerator_Internal_ObjectHolderListEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671526);
			ObjectHolderList.NativeMethodInfoPtr_EnlargeArray_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671527);
			ObjectHolderList.NativeMethodInfoPtr_get_Version_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671528);
			ObjectHolderList.NativeMethodInfoPtr_get_Count_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectHolderList>.NativeClassPtr, 100671529);
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectHolderList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x00148BFC File Offset: 0x00146DFC
		// (set) Token: 0x06003B9C RID: 15260 RVA: 0x00148C30 File Offset: 0x00146E30
		public unsafe Il2CppReferenceArray<ObjectHolder> m_values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderList.NativeFieldInfoPtr_m_values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ObjectHolder>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderList.NativeFieldInfoPtr_m_values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x00148C58 File Offset: 0x00146E58
		// (set) Token: 0x06003B9E RID: 15262 RVA: 0x00148C80 File Offset: 0x00146E80
		public unsafe int m_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderList.NativeFieldInfoPtr_m_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectHolderList.NativeFieldInfoPtr_m_count)) = value;
			}
		}

		// Token: 0x0400327D RID: 12925
		private static readonly IntPtr NativeFieldInfoPtr_m_values;

		// Token: 0x0400327E RID: 12926
		private static readonly IntPtr NativeFieldInfoPtr_m_count;

		// Token: 0x0400327F RID: 12927
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003280 RID: 12928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04003281 RID: 12929
		private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Virtual_New_Void_ObjectHolder_0;

		// Token: 0x04003282 RID: 12930
		private static readonly IntPtr NativeMethodInfoPtr_GetFixupEnumerator_Internal_ObjectHolderListEnumerator_0;

		// Token: 0x04003283 RID: 12931
		private static readonly IntPtr NativeMethodInfoPtr_EnlargeArray_Private_Void_0;

		// Token: 0x04003284 RID: 12932
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Internal_get_Int32_0;

		// Token: 0x04003285 RID: 12933
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Internal_get_Int32_0;
	}
}
