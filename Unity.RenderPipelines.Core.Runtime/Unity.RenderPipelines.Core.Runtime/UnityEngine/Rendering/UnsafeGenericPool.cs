using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000B6 RID: 182
	public static class UnsafeGenericPool<T> : Object where T : new()
	{
		// Token: 0x060008B6 RID: 2230 RVA: 0x00029A38 File Offset: 0x00027C38
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840246, XrefRangeEnd = 840293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeGenericPool<T>.NativeMethodInfoPtr_Get_Public_Static_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00029A78 File Offset: 0x00027C78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840300, RefRangeEnd = 840303, XrefRangeStart = 840300, XrefRangeEnd = 840303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPool<T>.PooledObject Get(out T value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(T).IsValueType)
				{
					intPtr = 0;
					intPtr2 = &intPtr;
				}
				else
				{
					intPtr2 = ref value;
				}
				ptr2 = intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(UnsafeGenericPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_T_byref_T_0, 0, (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(T).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
				}
				return new ObjectPool<T>.PooledObject(intPtr3);
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00029B18 File Offset: 0x00027D18
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 840341, RefRangeEnd = 840384, XrefRangeStart = 840341, XrefRangeEnd = 840384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(T toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = toRelease;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref toRelease;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UnsafeGenericPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_T_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00029BA0 File Offset: 0x00027DA0
		// Note: this type is marked as 'beforefieldinit'.
		static UnsafeGenericPool()
		{
			Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "UnsafeGenericPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr);
			UnsafeGenericPool<T>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr, "s_Pool");
			UnsafeGenericPool<T>.NativeMethodInfoPtr_Get_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr, 100664143);
			UnsafeGenericPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr, 100664144);
			UnsafeGenericPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeGenericPool<T>>.NativeClassPtr, 100664145);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public UnsafeGenericPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00029C5C File Offset: 0x00027E5C
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00029C87 File Offset: 0x00027E87
		public unsafe static ObjectPool<T> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnsafeGenericPool<T>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnsafeGenericPool<T>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_T_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_PooledObject_T_byref_T_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_T_0;
	}
}
