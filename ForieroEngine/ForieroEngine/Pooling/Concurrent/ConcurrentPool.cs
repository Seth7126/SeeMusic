using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;

namespace ForieroEngine.Pooling.Concurrent
{
	// Token: 0x020000A3 RID: 163
	public class ConcurrentPool<T> : Object where T : class
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x00016094 File Offset: 0x00014294
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1116503, RefRangeEnd = 1116504, XrefRangeStart = 1116503, XrefRangeEnd = 1116503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentPool(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000160F8 File Offset: 0x000142F8
		[CallerCount(0)]
		public unsafe ConcurrentPool(string name, ConcurrentPool<T>.CreateInstanceDelegate constructor)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016174 File Offset: 0x00014374
		[CallerCount(0)]
		public unsafe ConcurrentPool(string name, int initialCapacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000161EC File Offset: 0x000143EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116504, XrefRangeEnd = 1116521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConcurrentPool(string name, ConcurrentPool<T>.CreateInstanceDelegate constructor, int initialCapacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(constructor);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001627C File Offset: 0x0001447C
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x000162CC File Offset: 0x000144CC
		public unsafe virtual int AvailableCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116521, XrefRangeEnd = 1116522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_get_AvailableCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001631C File Offset: 0x0001451C
		public unsafe virtual int InUseCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_get_InUseCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001636C File Offset: 0x0001456C
		public unsafe bool IsEmpty
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116522, XrefRangeEnd = 1116536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000163BC File Offset: 0x000145BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116536, XrefRangeEnd = 1116551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T CreateInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00016414 File Offset: 0x00014614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116551, XrefRangeEnd = 1116556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_Acquire_Public_Virtual_New_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001646C File Offset: 0x0001466C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116556, XrefRangeEnd = 1116561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Release(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_Release_Public_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00016510 File Offset: 0x00014710
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 856441, RefRangeEnd = 856468, XrefRangeStart = 856441, XrefRangeEnd = 856468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IRecyclable ForieroEngine_Pooling_Concurrent_IRecycler_Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Acquire_Private_Virtual_Final_New_IRecyclable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRecyclable>(intPtr3) : null;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00016568 File Offset: 0x00014768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116561, XrefRangeEnd = 1116567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ForieroEngine_Pooling_Concurrent_IRecycler_Release(IRecyclable instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Release_Private_Virtual_Final_New_Void_IRecyclable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000165C4 File Offset: 0x000147C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116567, XrefRangeEnd = 1116571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00016608 File Offset: 0x00014808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116571, XrefRangeEnd = 1116575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00016668 File Offset: 0x00014868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116575, XrefRangeEnd = 1116578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000166B8 File Offset: 0x000148B8
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPool<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00016710 File Offset: 0x00014910
		// Note: this type is marked as 'beforefieldinit'.
		static ConcurrentPool()
		{
			Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Pooling.Concurrent", "ConcurrentPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr);
			ConcurrentPool<T>.NativeFieldInfoPtr_InstancesInUseCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "InstancesInUseCount");
			ConcurrentPool<T>.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "Name");
			ConcurrentPool<T>.NativeFieldInfoPtr_Instances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "Instances");
			ConcurrentPool<T>.NativeFieldInfoPtr_Constructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "Constructor");
			ConcurrentPool<T>.NativeFieldInfoPtr_Releaser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "Releaser");
			ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663727);
			ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663728);
			ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663729);
			ConcurrentPool<T>.NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663730);
			ConcurrentPool<T>.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663731);
			ConcurrentPool<T>.NativeMethodInfoPtr_get_AvailableCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663732);
			ConcurrentPool<T>.NativeMethodInfoPtr_get_InUseCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663733);
			ConcurrentPool<T>.NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663734);
			ConcurrentPool<T>.NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663735);
			ConcurrentPool<T>.NativeMethodInfoPtr_Acquire_Public_Virtual_New_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663736);
			ConcurrentPool<T>.NativeMethodInfoPtr_Release_Public_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663737);
			ConcurrentPool<T>.NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Acquire_Private_Virtual_Final_New_IRecyclable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663738);
			ConcurrentPool<T>.NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Release_Private_Virtual_Final_New_Void_IRecyclable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663739);
			ConcurrentPool<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663740);
			ConcurrentPool<T>.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663741);
			ConcurrentPool<T>.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663742);
			ConcurrentPool<T>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, 100663743);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00004557 File Offset: 0x00002757
		public ConcurrentPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00016934 File Offset: 0x00014B34
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0001695C File Offset: 0x00014B5C
		public unsafe int InstancesInUseCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_InstancesInUseCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_InstancesInUseCount)) = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00016980 File Offset: 0x00014B80
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x000169A9 File Offset: 0x00014BA9
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x000169D0 File Offset: 0x00014BD0
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00016A04 File Offset: 0x00014C04
		public unsafe ConcurrentQueue<T> Instances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Instances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Instances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00016A2C File Offset: 0x00014C2C
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00016A60 File Offset: 0x00014C60
		public unsafe ConcurrentPool<T>.CreateInstanceDelegate Constructor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Constructor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentPool<T>.CreateInstanceDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Constructor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00016A88 File Offset: 0x00014C88
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00016ABC File Offset: 0x00014CBC
		public unsafe ReleaseInstanceDelegate Releaser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Releaser);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReleaseInstanceDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPool<T>.NativeFieldInfoPtr_Releaser), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_InstancesInUseCount;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_Instances;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_Constructor;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr_Releaser;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_CreateInstanceDelegate_T_Int32_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_get_AvailableCount_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_get_InUseCount_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_get_Boolean_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Protected_Virtual_New_T_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Virtual_New_T_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Virtual_New_Void_T_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Acquire_Private_Virtual_Final_New_IRecyclable_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_ForieroEngine_Pooling_Concurrent_IRecycler_Release_Private_Virtual_Final_New_Void_IRecyclable_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x020000A4 RID: 164
		public sealed class CreateInstanceDelegate : MulticastDelegate
		{
			// Token: 0x060004AA RID: 1194 RVA: 0x00016AE4 File Offset: 0x00014CE4
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 20700, RefRangeEnd = 20732, XrefRangeStart = 20700, XrefRangeEnd = 20732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateInstanceDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004AB RID: 1195 RVA: 0x00016B5C File Offset: 0x00014D5C
			[CallerCount(0)]
			public unsafe T Invoke(IRecycler recycler)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(recycler);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_T_IRecycler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060004AC RID: 1196 RVA: 0x00016BC0 File Offset: 0x00014DC0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IRecycler recycler, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(recycler);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecycler_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060004AD RID: 1197 RVA: 0x00016C60 File Offset: 0x00014E60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_T_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060004AE RID: 1198 RVA: 0x00016CC4 File Offset: 0x00014EC4
			// Note: this type is marked as 'beforefieldinit'.
			static CreateInstanceDelegate()
			{
				Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "CreateInstanceDelegate"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr, 100663744);
				ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_T_IRecycler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr, 100663745);
				ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecycler_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr, 100663746);
				ConcurrentPool<T>.CreateInstanceDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_T_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.CreateInstanceDelegate>.NativeClassPtr, 100663747);
			}

			// Token: 0x060004AF RID: 1199 RVA: 0x0000A399 File Offset: 0x00008599
			public CreateInstanceDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060004B0 RID: 1200 RVA: 0x00016D70 File Offset: 0x00014F70
			public static implicit operator ConcurrentPool<T>.CreateInstanceDelegate(Func<IRecycler, T> A_0)
			{
				return DelegateSupport.ConvertDelegate<ConcurrentPool<T>.CreateInstanceDelegate>(A_0);
			}

			// Token: 0x060004B1 RID: 1201 RVA: 0x00016D78 File Offset: 0x00014F78
			public static ConcurrentPool<T>.CreateInstanceDelegate operator +(ConcurrentPool<T>.CreateInstanceDelegate A_0, ConcurrentPool<T>.CreateInstanceDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ConcurrentPool<T>.CreateInstanceDelegate>();
			}

			// Token: 0x060004B2 RID: 1202 RVA: 0x00016D86 File Offset: 0x00014F86
			public static ConcurrentPool<T>.CreateInstanceDelegate operator -(ConcurrentPool<T>.CreateInstanceDelegate A_0, ConcurrentPool<T>.CreateInstanceDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<ConcurrentPool<T>.CreateInstanceDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400032C RID: 812
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400032D RID: 813
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_T_IRecycler_0;

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IRecycler_AsyncCallback_Object_0;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_T_IAsyncResult_0;
		}

		// Token: 0x020000A5 RID: 165
		[ObfuscatedName("ForieroEngine.Pooling.Concurrent.ConcurrentPool`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique : Object
		{
			// Token: 0x060004B3 RID: 1203 RVA: 0x00016D98 File Offset: 0x00014F98
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004B4 RID: 1204 RVA: 0x00016DE4 File Offset: 0x00014FE4
			[CallerCount(0)]
			public unsafe T _CreateInstance_b__18_0(IRecycler _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeMethodInfoPtr__CreateInstance_b__18_0_Internal_T_IRecycler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x060004B5 RID: 1205 RVA: 0x00016E48 File Offset: 0x00015048
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique()
			{
				Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentPool<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr);
				ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr, "<>9");
				ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr, "<>9__18_0");
				ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr, 100663749);
				ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeMethodInfoPtr__CreateInstance_b__18_0_Internal_T_IRecycler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>.NativeClassPtr, 100663750);
			}

			// Token: 0x060004B6 RID: 1206 RVA: 0x00004557 File Offset: 0x00002757
			public ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00016F00 File Offset: 0x00015100
			// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00016F2B File Offset: 0x0001512B
			public unsafe static ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00016F40 File Offset: 0x00015140
			// (set) Token: 0x060004BA RID: 1210 RVA: 0x00016F6B File Offset: 0x0001516B
			public unsafe static ConcurrentPool<T>.CreateInstanceDelegate __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentPool<T>.CreateInstanceDelegate>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ConcurrentPool<T>.ObjectCompilerGeneratedNPrivateSealed1TCr1TUnique.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000331 RID: 817
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x04000332 RID: 818
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeMethodInfoPtr__CreateInstance_b__18_0_Internal_T_IRecycler_0;
		}
	}
}
