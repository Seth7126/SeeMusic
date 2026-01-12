using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Buffers
{
	// Token: 0x0200074E RID: 1870
	public sealed class TlsOverPerCoreLockedStacksArrayPool<T> : ArrayPool<T>
	{
		// Token: 0x06005BAC RID: 23468 RVA: 0x001F3ACC File Offset: 0x001F1CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365841, XrefRangeEnd = 1365853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsOverPerCoreLockedStacksArrayPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BAD RID: 23469 RVA: 0x001F3B18 File Offset: 0x001F1D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365853, XrefRangeEnd = 1365856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks CreatePerCoreLockedStacks(int bucketIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bucketIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_CreatePerCoreLockedStacks_Private_PerCoreLockedStacks_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>(intPtr3) : null;
			}
		}

		// Token: 0x1700174C RID: 5964
		// (get) Token: 0x06005BAE RID: 23470 RVA: 0x001F3B80 File Offset: 0x001F1D80
		public unsafe int Id
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_get_Id_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BAF RID: 23471 RVA: 0x001F3BD0 File Offset: 0x001F1DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365856, XrefRangeEnd = 1365871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppArrayBase<T> Rent(int minimumLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minimumLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Rent_Public_Virtual_Il2CppArrayBase_1_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06005BB0 RID: 23472 RVA: 0x001F3C30 File Offset: 0x001F1E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365871, XrefRangeEnd = 1365886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Return(Il2CppArrayBase<T> array, bool clearArray = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Return_Public_Virtual_Void_Il2CppArrayBase_1_T_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BB1 RID: 23473 RVA: 0x001F3C9C File Offset: 0x001F1E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365886, XrefRangeEnd = 1365937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Trim()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Trim_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BB2 RID: 23474 RVA: 0x001F3CEC File Offset: 0x001F1EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365937, XrefRangeEnd = 1365950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Gen2GcCallbackFunc(Object target)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Gen2GcCallbackFunc_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BB3 RID: 23475 RVA: 0x001F3D44 File Offset: 0x001F1F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365950, XrefRangeEnd = 1365954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TlsOverPerCoreLockedStacksArrayPool<T>.MemoryPressure GetMemoryPressure()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_GetMemoryPressure_Private_Static_MemoryPressure_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BB4 RID: 23476 RVA: 0x001F3D88 File Offset: 0x001F1F88
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTrimBuffers()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_GetTrimBuffers_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BB5 RID: 23477 RVA: 0x001F3DCC File Offset: 0x001F1FCC
		// Note: this type is marked as 'beforefieldinit'.
		static TlsOverPerCoreLockedStacksArrayPool()
		{
			Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "TlsOverPerCoreLockedStacksArrayPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__bucketArraySizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "_bucketArraySizes");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__buckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "_buckets");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_t_tlsBuckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "t_tlsBuckets");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__callbackCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "_callbackCreated");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_trimBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "s_trimBuffers");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_allTlsBuckets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "s_allTlsBuckets");
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675603);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_CreatePerCoreLockedStacks_Private_PerCoreLockedStacks_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675604);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_get_Id_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675605);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Rent_Public_Virtual_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675606);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Return_Public_Virtual_Void_Il2CppArrayBase_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675607);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Trim_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675608);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_Gen2GcCallbackFunc_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675609);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_GetMemoryPressure_Private_Static_MemoryPressure_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675610);
			TlsOverPerCoreLockedStacksArrayPool<T>.NativeMethodInfoPtr_GetTrimBuffers_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, 100675611);
		}

		// Token: 0x06005BB6 RID: 23478 RVA: 0x001F3F63 File Offset: 0x001F2163
		public TlsOverPerCoreLockedStacksArrayPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06005BB7 RID: 23479 RVA: 0x001F3F6C File Offset: 0x001F216C
		// (set) Token: 0x06005BB8 RID: 23480 RVA: 0x001F3FA0 File Offset: 0x001F21A0
		public unsafe Il2CppStructArray<int> _bucketArraySizes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__bucketArraySizes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__bucketArraySizes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x06005BB9 RID: 23481 RVA: 0x001F3FC8 File Offset: 0x001F21C8
		// (set) Token: 0x06005BBA RID: 23482 RVA: 0x001F3FFC File Offset: 0x001F21FC
		public unsafe Il2CppReferenceArray<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks> _buckets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__buckets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__buckets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001748 RID: 5960
		// (get) Token: 0x06005BBB RID: 23483 RVA: 0x001F4024 File Offset: 0x001F2224
		// (set) Token: 0x06005BBC RID: 23484 RVA: 0x001F4044 File Offset: 0x001F2244
		public unsafe static Il2CppReferenceArray<Il2CppArrayBase<T>> t_tlsBuckets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_t_tlsBuckets, (void*)(&intPtr));
				return Il2CppReferenceArray<Il2CppArrayBase<T>>.WrapNativeGenericArrayPointer(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_t_tlsBuckets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001749 RID: 5961
		// (get) Token: 0x06005BBD RID: 23485 RVA: 0x001F405C File Offset: 0x001F225C
		// (set) Token: 0x06005BBE RID: 23486 RVA: 0x001F4084 File Offset: 0x001F2284
		public unsafe int _callbackCreated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__callbackCreated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr__callbackCreated)) = value;
			}
		}

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x06005BBF RID: 23487 RVA: 0x001F40A8 File Offset: 0x001F22A8
		// (set) Token: 0x06005BC0 RID: 23488 RVA: 0x001F40C6 File Offset: 0x001F22C6
		public unsafe static bool s_trimBuffers
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_trimBuffers, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_trimBuffers, (void*)(&value));
			}
		}

		// Token: 0x1700174B RID: 5963
		// (get) Token: 0x06005BC1 RID: 23489 RVA: 0x001F40D8 File Offset: 0x001F22D8
		// (set) Token: 0x06005BC2 RID: 23490 RVA: 0x001F4103 File Offset: 0x001F2303
		public unsafe static ConditionalWeakTable<Il2CppReferenceArray<Il2CppArrayBase<T>>, Object> s_allTlsBuckets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_allTlsBuckets, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConditionalWeakTable<Il2CppReferenceArray<Il2CppArrayBase<T>>, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TlsOverPerCoreLockedStacksArrayPool<T>.NativeFieldInfoPtr_s_allTlsBuckets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004C9F RID: 19615
		private static readonly IntPtr NativeFieldInfoPtr__bucketArraySizes;

		// Token: 0x04004CA0 RID: 19616
		private static readonly IntPtr NativeFieldInfoPtr__buckets;

		// Token: 0x04004CA1 RID: 19617
		private static readonly IntPtr NativeFieldInfoPtr_t_tlsBuckets;

		// Token: 0x04004CA2 RID: 19618
		private static readonly IntPtr NativeFieldInfoPtr__callbackCreated;

		// Token: 0x04004CA3 RID: 19619
		private static readonly IntPtr NativeFieldInfoPtr_s_trimBuffers;

		// Token: 0x04004CA4 RID: 19620
		private static readonly IntPtr NativeFieldInfoPtr_s_allTlsBuckets;

		// Token: 0x04004CA5 RID: 19621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004CA6 RID: 19622
		private static readonly IntPtr NativeMethodInfoPtr_CreatePerCoreLockedStacks_Private_PerCoreLockedStacks_T_Int32_0;

		// Token: 0x04004CA7 RID: 19623
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Private_get_Int32_0;

		// Token: 0x04004CA8 RID: 19624
		private static readonly IntPtr NativeMethodInfoPtr_Rent_Public_Virtual_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04004CA9 RID: 19625
		private static readonly IntPtr NativeMethodInfoPtr_Return_Public_Virtual_Void_Il2CppArrayBase_1_T_Boolean_0;

		// Token: 0x04004CAA RID: 19626
		private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_Boolean_0;

		// Token: 0x04004CAB RID: 19627
		private static readonly IntPtr NativeMethodInfoPtr_Gen2GcCallbackFunc_Private_Static_Boolean_Object_0;

		// Token: 0x04004CAC RID: 19628
		private static readonly IntPtr NativeMethodInfoPtr_GetMemoryPressure_Private_Static_MemoryPressure_T_0;

		// Token: 0x04004CAD RID: 19629
		private static readonly IntPtr NativeMethodInfoPtr_GetTrimBuffers_Private_Static_Boolean_0;

		// Token: 0x0200074F RID: 1871
		public enum MemoryPressure
		{
			// Token: 0x04004CAF RID: 19631
			Low,
			// Token: 0x04004CB0 RID: 19632
			Medium,
			// Token: 0x04004CB1 RID: 19633
			High
		}

		// Token: 0x02000750 RID: 1872
		public sealed class PerCoreLockedStacks : Object
		{
			// Token: 0x06005BC3 RID: 23491 RVA: 0x001F4118 File Offset: 0x001F2318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365730, XrefRangeEnd = 1365802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PerCoreLockedStacks()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005BC4 RID: 23492 RVA: 0x001F4164 File Offset: 0x001F2364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365802, XrefRangeEnd = 1365807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void TryPush(Il2CppArrayBase<T> array)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_TryPush_Public_Void_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005BC5 RID: 23493 RVA: 0x001F41C0 File Offset: 0x001F23C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365807, XrefRangeEnd = 1365812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppArrayBase<T> TryPop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}

			// Token: 0x06005BC6 RID: 23494 RVA: 0x001F420C File Offset: 0x001F240C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365812, XrefRangeEnd = 1365813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Trim(uint tickCount, int id, TlsOverPerCoreLockedStacksArrayPool<T>.MemoryPressure pressure, Il2CppStructArray<int> bucketSizes)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref tickCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pressure;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bucketSizes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_Trim_Public_Boolean_UInt32_Int32_MemoryPressure_T_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005BC7 RID: 23495 RVA: 0x001F42AC File Offset: 0x001F24AC
			// Note: this type is marked as 'beforefieldinit'.
			static PerCoreLockedStacks()
			{
				Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "PerCoreLockedStacks"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr);
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeFieldInfoPtr__perCoreStacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr, "_perCoreStacks");
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr, 100675613);
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_TryPush_Public_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr, 100675614);
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr, 100675615);
				TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeMethodInfoPtr_Trim_Public_Boolean_UInt32_Int32_MemoryPressure_T_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks>.NativeClassPtr, 100675616);
			}

			// Token: 0x06005BC8 RID: 23496 RVA: 0x0000215C File Offset: 0x0000035C
			public PerCoreLockedStacks(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700174D RID: 5965
			// (get) Token: 0x06005BC9 RID: 23497 RVA: 0x001F4378 File Offset: 0x001F2578
			// (set) Token: 0x06005BCA RID: 23498 RVA: 0x001F43AC File Offset: 0x001F25AC
			public unsafe Il2CppReferenceArray<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack> _perCoreStacks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeFieldInfoPtr__perCoreStacks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.PerCoreLockedStacks.NativeFieldInfoPtr__perCoreStacks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04004CB2 RID: 19634
			private static readonly IntPtr NativeFieldInfoPtr__perCoreStacks;

			// Token: 0x04004CB3 RID: 19635
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04004CB4 RID: 19636
			private static readonly IntPtr NativeMethodInfoPtr_TryPush_Public_Void_Il2CppArrayBase_1_T_0;

			// Token: 0x04004CB5 RID: 19637
			private static readonly IntPtr NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0;

			// Token: 0x04004CB6 RID: 19638
			private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_Boolean_UInt32_Int32_MemoryPressure_T_Il2CppStructArray_1_Int32_0;
		}

		// Token: 0x02000751 RID: 1873
		public sealed class LockedStack : Object
		{
			// Token: 0x06005BCB RID: 23499 RVA: 0x001F43D4 File Offset: 0x001F25D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365813, XrefRangeEnd = 1365821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool TryPush(Il2CppArrayBase<T> array)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_TryPush_Public_Boolean_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06005BCC RID: 23500 RVA: 0x001F443C File Offset: 0x001F263C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365821, XrefRangeEnd = 1365824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Il2CppArrayBase<T> TryPop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}

			// Token: 0x06005BCD RID: 23501 RVA: 0x001F4488 File Offset: 0x001F2688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365824, XrefRangeEnd = 1365837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Trim(uint tickCount, int id, TlsOverPerCoreLockedStacksArrayPool<T>.MemoryPressure pressure, int bucketSize)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref tickCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pressure;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bucketSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_Trim_Public_Void_UInt32_Int32_MemoryPressure_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005BCE RID: 23502 RVA: 0x001F4518 File Offset: 0x001F2718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365837, XrefRangeEnd = 1365841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LockedStack()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005BCF RID: 23503 RVA: 0x001F4564 File Offset: 0x001F2764
			// Note: this type is marked as 'beforefieldinit'.
			static LockedStack()
			{
				Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>>.NativeClassPtr, "LockedStack"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr);
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__arrays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, "_arrays");
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, "_count");
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__firstStackItemMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, "_firstStackItemMS");
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_TryPush_Public_Boolean_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, 100675617);
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, 100675618);
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr_Trim_Public_Void_UInt32_Int32_MemoryPressure_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, 100675619);
				TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack>.NativeClassPtr, 100675620);
			}

			// Token: 0x06005BD0 RID: 23504 RVA: 0x0000215C File Offset: 0x0000035C
			public LockedStack(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700174E RID: 5966
			// (get) Token: 0x06005BD1 RID: 23505 RVA: 0x001F4658 File Offset: 0x001F2858
			// (set) Token: 0x06005BD2 RID: 23506 RVA: 0x001F4681 File Offset: 0x001F2881
			public unsafe Il2CppReferenceArray<Il2CppArrayBase<T>> _arrays
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__arrays);
					return Il2CppReferenceArray<Il2CppArrayBase<T>>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__arrays), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700174F RID: 5967
			// (get) Token: 0x06005BD3 RID: 23507 RVA: 0x001F46A8 File Offset: 0x001F28A8
			// (set) Token: 0x06005BD4 RID: 23508 RVA: 0x001F46D0 File Offset: 0x001F28D0
			public unsafe int _count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__count)) = value;
				}
			}

			// Token: 0x17001750 RID: 5968
			// (get) Token: 0x06005BD5 RID: 23509 RVA: 0x001F46F4 File Offset: 0x001F28F4
			// (set) Token: 0x06005BD6 RID: 23510 RVA: 0x001F471C File Offset: 0x001F291C
			public unsafe uint _firstStackItemMS
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__firstStackItemMS);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TlsOverPerCoreLockedStacksArrayPool<T>.LockedStack.NativeFieldInfoPtr__firstStackItemMS)) = value;
				}
			}

			// Token: 0x04004CB7 RID: 19639
			private static readonly IntPtr NativeFieldInfoPtr__arrays;

			// Token: 0x04004CB8 RID: 19640
			private static readonly IntPtr NativeFieldInfoPtr__count;

			// Token: 0x04004CB9 RID: 19641
			private static readonly IntPtr NativeFieldInfoPtr__firstStackItemMS;

			// Token: 0x04004CBA RID: 19642
			private static readonly IntPtr NativeMethodInfoPtr_TryPush_Public_Boolean_Il2CppArrayBase_1_T_0;

			// Token: 0x04004CBB RID: 19643
			private static readonly IntPtr NativeMethodInfoPtr_TryPop_Public_Il2CppArrayBase_1_T_0;

			// Token: 0x04004CBC RID: 19644
			private static readonly IntPtr NativeMethodInfoPtr_Trim_Public_Void_UInt32_Int32_MemoryPressure_T_Int32_0;

			// Token: 0x04004CBD RID: 19645
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
