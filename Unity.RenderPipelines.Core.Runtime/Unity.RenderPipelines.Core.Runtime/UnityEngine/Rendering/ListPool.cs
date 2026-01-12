using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000B7 RID: 183
	public static class ListPool<T> : Object
	{
		// Token: 0x060008BD RID: 2237 RVA: 0x00029C9C File Offset: 0x00027E9C
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840246, XrefRangeEnd = 840293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00029CE4 File Offset: 0x00027EE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840300, RefRangeEnd = 840303, XrefRangeStart = 840300, XrefRangeEnd = 840303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPool<List<T>>.PooledObject Get(out List<T> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_List_1_T_byref_List_1_T_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new List(intPtr4));
				return new ObjectPool<List<T>>.PooledObject(intPtr2);
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00029D50 File Offset: 0x00027F50
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 840341, RefRangeEnd = 840384, XrefRangeStart = 840341, XrefRangeEnd = 840384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(List<T> toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toRelease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00029D9C File Offset: 0x00027F9C
		// Note: this type is marked as 'beforefieldinit'.
		static ListPool()
		{
			Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ListPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr);
			ListPool<T>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr, "s_Pool");
			ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr, 100664147);
			ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_List_1_T_byref_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr, 100664148);
			ListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr, 100664149);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ListPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00029E58 File Offset: 0x00028058
		// (set) Token: 0x060008C3 RID: 2243 RVA: 0x00029E83 File Offset: 0x00028083
		public unsafe static ObjectPool<List<T>> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListPool<T>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<List<T>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListPool<T>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_List_1_T_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_PooledObject_List_1_T_byref_List_1_T_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0;

		// Token: 0x020000B8 RID: 184
		[ObfuscatedName("UnityEngine.Rendering.ListPool`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TUnique : Object
		{
			// Token: 0x060008C4 RID: 2244 RVA: 0x00029E98 File Offset: 0x00028098
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008C5 RID: 2245 RVA: 0x00029EE4 File Offset: 0x000280E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__4_0(List<T> l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_List_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x00029F40 File Offset: 0x00028140
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TUnique()
			{
				Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ListPool<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr);
				ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, "<>9");
				ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664152);
				ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664153);
			}

			// Token: 0x060008C7 RID: 2247 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealed1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00029FE4 File Offset: 0x000281E4
			// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0002A00F File Offset: 0x0002820F
			public unsafe static ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000662 RID: 1634
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000663 RID: 1635
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000664 RID: 1636
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_List_1_T_0;
		}
	}
}
