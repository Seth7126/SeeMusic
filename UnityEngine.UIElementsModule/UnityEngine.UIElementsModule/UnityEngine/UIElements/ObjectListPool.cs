using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000EB RID: 235
	public class ObjectListPool<T> : Object
	{
		// Token: 0x06000B0D RID: 2829 RVA: 0x000388D8 File Offset: 0x00036AD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 633670, RefRangeEnd = 633673, XrefRangeStart = 633662, XrefRangeEnd = 633670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00038920 File Offset: 0x00036B20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 633694, RefRangeEnd = 633698, XrefRangeStart = 633673, XrefRangeEnd = 633694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(List<T> elements)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0003896C File Offset: 0x00036B6C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectListPool()
		{
			Il2CppClassPointerStore<ObjectListPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ObjectListPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectListPool<T>>.NativeClassPtr);
			ObjectListPool<T>.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectListPool<T>>.NativeClassPtr, "pool");
			ObjectListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectListPool<T>>.NativeClassPtr, 100664676);
			ObjectListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectListPool<T>>.NativeClassPtr, 100664677);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000022B4 File Offset: 0x000004B4
		public ObjectListPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x00038A14 File Offset: 0x00036C14
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x00038A3F File Offset: 0x00036C3F
		public unsafe static ObjectPool<List<T>> pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObjectListPool<T>.NativeFieldInfoPtr_pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<List<T>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectListPool<T>.NativeFieldInfoPtr_pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeFieldInfoPtr_pool;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_List_1_T_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0;
	}
}
