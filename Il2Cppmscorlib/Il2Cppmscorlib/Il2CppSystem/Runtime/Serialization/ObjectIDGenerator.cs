using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004C4 RID: 1220
	[Serializable]
	public class ObjectIDGenerator : Object
	{
		// Token: 0x06003AE5 RID: 15077 RVA: 0x00144E4C File Offset: 0x0014304C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1327537, RefRangeEnd = 1327539, XrefRangeStart = 1327522, XrefRangeEnd = 1327537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectIDGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectIDGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x00144E98 File Offset: 0x00143098
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1327541, RefRangeEnd = 1327544, XrefRangeStart = 1327539, XrefRangeEnd = 1327541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindElement(Object obj, out bool found)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &found;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectIDGenerator.NativeMethodInfoPtr_FindElement_Private_Int32_Object_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003AE7 RID: 15079 RVA: 0x00144F14 File Offset: 0x00143114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327544, XrefRangeEnd = 1327549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long GetId(Object obj, out bool firstTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &firstTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectIDGenerator.NativeMethodInfoPtr_GetId_Public_Virtual_New_Int64_Object_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x00144F9C File Offset: 0x0014319C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1327549, XrefRangeEnd = 1327550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long HasId(Object obj, out bool firstTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &firstTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjectIDGenerator.NativeMethodInfoPtr_HasId_Public_Virtual_New_Int64_Object_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x00145024 File Offset: 0x00143224
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1327573, RefRangeEnd = 1327574, XrefRangeStart = 1327550, XrefRangeEnd = 1327573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rehash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectIDGenerator.NativeMethodInfoPtr_Rehash_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x00145068 File Offset: 0x00143268
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectIDGenerator()
		{
			Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "ObjectIDGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr);
			ObjectIDGenerator.NativeFieldInfoPtr_m_currentCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, "m_currentCount");
			ObjectIDGenerator.NativeFieldInfoPtr_m_currentSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, "m_currentSize");
			ObjectIDGenerator.NativeFieldInfoPtr_m_ids = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, "m_ids");
			ObjectIDGenerator.NativeFieldInfoPtr_m_objs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, "m_objs");
			ObjectIDGenerator.NativeFieldInfoPtr_sizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, "sizes");
			ObjectIDGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, 100671433);
			ObjectIDGenerator.NativeMethodInfoPtr_FindElement_Private_Int32_Object_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, 100671434);
			ObjectIDGenerator.NativeMethodInfoPtr_GetId_Public_Virtual_New_Int64_Object_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, 100671435);
			ObjectIDGenerator.NativeMethodInfoPtr_HasId_Public_Virtual_New_Int64_Object_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, 100671436);
			ObjectIDGenerator.NativeMethodInfoPtr_Rehash_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectIDGenerator>.NativeClassPtr, 100671437);
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectIDGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x00145160 File Offset: 0x00143360
		// (set) Token: 0x06003AED RID: 15085 RVA: 0x00145188 File Offset: 0x00143388
		public unsafe int m_currentCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_currentCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_currentCount)) = value;
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06003AEE RID: 15086 RVA: 0x001451AC File Offset: 0x001433AC
		// (set) Token: 0x06003AEF RID: 15087 RVA: 0x001451D4 File Offset: 0x001433D4
		public unsafe int m_currentSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_currentSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_currentSize)) = value;
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x001451F8 File Offset: 0x001433F8
		// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x0014522C File Offset: 0x0014342C
		public unsafe Il2CppStructArray<long> m_ids
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_ids);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_ids), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x00145254 File Offset: 0x00143454
		// (set) Token: 0x06003AF3 RID: 15091 RVA: 0x00145288 File Offset: 0x00143488
		public unsafe Il2CppReferenceArray<Object> m_objs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_objs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectIDGenerator.NativeFieldInfoPtr_m_objs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x001452B0 File Offset: 0x001434B0
		// (set) Token: 0x06003AF5 RID: 15093 RVA: 0x001452DB File Offset: 0x001434DB
		public unsafe static Il2CppStructArray<int> sizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectIDGenerator.NativeFieldInfoPtr_sizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectIDGenerator.NativeFieldInfoPtr_sizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003200 RID: 12800
		private static readonly IntPtr NativeFieldInfoPtr_m_currentCount;

		// Token: 0x04003201 RID: 12801
		private static readonly IntPtr NativeFieldInfoPtr_m_currentSize;

		// Token: 0x04003202 RID: 12802
		private static readonly IntPtr NativeFieldInfoPtr_m_ids;

		// Token: 0x04003203 RID: 12803
		private static readonly IntPtr NativeFieldInfoPtr_m_objs;

		// Token: 0x04003204 RID: 12804
		private static readonly IntPtr NativeFieldInfoPtr_sizes;

		// Token: 0x04003205 RID: 12805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04003206 RID: 12806
		private static readonly IntPtr NativeMethodInfoPtr_FindElement_Private_Int32_Object_byref_Boolean_0;

		// Token: 0x04003207 RID: 12807
		private static readonly IntPtr NativeMethodInfoPtr_GetId_Public_Virtual_New_Int64_Object_byref_Boolean_0;

		// Token: 0x04003208 RID: 12808
		private static readonly IntPtr NativeMethodInfoPtr_HasId_Public_Virtual_New_Int64_Object_byref_Boolean_0;

		// Token: 0x04003209 RID: 12809
		private static readonly IntPtr NativeMethodInfoPtr_Rehash_Private_Void_0;
	}
}
