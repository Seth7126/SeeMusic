using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000BB RID: 187
	public static class DictionaryPool<TKey, TValue> : Object
	{
		// Token: 0x060008D7 RID: 2263 RVA: 0x0002A3AC File Offset: 0x000285AC
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840246, XrefRangeEnd = 840293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<TKey, TValue> Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Get_Public_Static_Dictionary_2_TKey_TValue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, TValue>>(intPtr3) : null;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0002A3F4 File Offset: 0x000285F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840300, RefRangeEnd = 840303, XrefRangeStart = 840300, XrefRangeEnd = 840303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPool<Dictionary<TKey, TValue>>.PooledObject Get(out Dictionary<TKey, TValue> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_Dictionary_2_TKey_TValue_byref_Dictionary_2_TKey_TValue_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new Dictionary(intPtr4));
				return new ObjectPool<Dictionary<TKey, TValue>>.PooledObject(intPtr2);
			}
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0002A460 File Offset: 0x00028660
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 840341, RefRangeEnd = 840384, XrefRangeStart = 840341, XrefRangeEnd = 840384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(Dictionary<TKey, TValue> toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toRelease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Release_Public_Static_Void_Dictionary_2_TKey_TValue_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0002A4AC File Offset: 0x000286AC
		// Note: this type is marked as 'beforefieldinit'.
		static DictionaryPool()
		{
			Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DictionaryPool`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr);
			DictionaryPool<TKey, TValue>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr, "s_Pool");
			DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Get_Public_Static_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr, 100664161);
			DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_Dictionary_2_TKey_TValue_byref_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr, 100664162);
			DictionaryPool<TKey, TValue>.NativeMethodInfoPtr_Release_Public_Static_Void_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr, 100664163);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DictionaryPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0002A57C File Offset: 0x0002877C
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x0002A5A7 File Offset: 0x000287A7
		public unsafe static ObjectPool<Dictionary<TKey, TValue>> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DictionaryPool<TKey, TValue>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<Dictionary<TKey, TValue>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DictionaryPool<TKey, TValue>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_Dictionary_2_TKey_TValue_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_PooledObject_Dictionary_2_TKey_TValue_byref_Dictionary_2_TKey_TValue_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_Dictionary_2_TKey_TValue_0;

		// Token: 0x020000BC RID: 188
		[ObfuscatedName("UnityEngine.Rendering.DictionaryPool`2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed2TKTVUnique : Object
		{
			// Token: 0x060008DE RID: 2270 RVA: 0x0002A5BC File Offset: 0x000287BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed2TKTVUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DF RID: 2271 RVA: 0x0002A608 File Offset: 0x00028808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__4_0(Dictionary<TKey, TValue> l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Dictionary_2_TKey_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008E0 RID: 2272 RVA: 0x0002A664 File Offset: 0x00028864
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed2TKTVUnique()
			{
				Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr);
				DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr, "<>9");
				DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr, 100664166);
				DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Dictionary_2_TKey_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>.NativeClassPtr, 100664167);
			}

			// Token: 0x060008E1 RID: 2273 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealed2TKTVUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000270 RID: 624
			// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0002A718 File Offset: 0x00028918
			// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0002A743 File Offset: 0x00028943
			public unsafe static DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DictionaryPool<TKey, TValue>.ObjectCompilerGeneratedNPrivateSealed2TKTVUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000670 RID: 1648
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000671 RID: 1649
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000672 RID: 1650
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Dictionary_2_TKey_TValue_0;
		}
	}
}
