using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000B6 RID: 182
	public class ThreadSafeStore<TKey, TValue> : Object
	{
		// Token: 0x0600080C RID: 2060 RVA: 0x0002CFAC File Offset: 0x0002B1AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 887504, RefRangeEnd = 887506, XrefRangeStart = 887486, XrefRangeEnd = 887504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadSafeStore(Func<TKey, TValue> creator)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(creator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeStore<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002D010 File Offset: 0x0002B210
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 887506, RefRangeEnd = 887512, XrefRangeStart = 887506, XrefRangeEnd = 887506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue Get(TKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					intPtr = ((tkey is string) ? IL2CPP.ManagedStringToIl2Cpp(tkey as string) : IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadSafeStore<TKey, TValue>.NativeMethodInfoPtr_Get_Public_TValue_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0002D0B4 File Offset: 0x0002B2B4
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadSafeStore()
		{
			Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ThreadSafeStore`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr);
			ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__concurrentStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr, "_concurrentStore");
			ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__creator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr, "_creator");
			ThreadSafeStore<TKey, TValue>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr, 100664315);
			ThreadSafeStore<TKey, TValue>.NativeMethodInfoPtr_Get_Public_TValue_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeStore<TKey, TValue>>.NativeClassPtr, 100664316);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ThreadSafeStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0002D184 File Offset: 0x0002B384
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x0002D1B8 File Offset: 0x0002B3B8
		public unsafe ConcurrentDictionary<TKey, TValue> _concurrentStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__concurrentStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<TKey, TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__concurrentStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0002D1E0 File Offset: 0x0002B3E0
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x0002D214 File Offset: 0x0002B414
		public unsafe Func<TKey, TValue> _creator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__creator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TKey, TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadSafeStore<TKey, TValue>.NativeFieldInfoPtr__creator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeFieldInfoPtr__concurrentStore;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeFieldInfoPtr__creator;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_2_TKey_TValue_0;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_TValue_TKey_0;
	}
}
