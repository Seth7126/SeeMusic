using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000B9 RID: 185
	public static class HashSetPool<T> : Object
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x0002A024 File Offset: 0x00028224
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840246, XrefRangeEnd = 840293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HashSet<T> Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashSetPool<T>.NativeMethodInfoPtr_Get_Public_Static_HashSet_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<T>>(intPtr3) : null;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002A06C File Offset: 0x0002826C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840300, RefRangeEnd = 840303, XrefRangeStart = 840300, XrefRangeEnd = 840303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjectPool<HashSet<T>>.PooledObject Get(out HashSet<T> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(HashSetPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_HashSet_1_T_byref_HashSet_1_T_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : new HashSet(intPtr4));
				return new ObjectPool<HashSet<T>>.PooledObject(intPtr2);
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002A0D8 File Offset: 0x000282D8
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 840341, RefRangeEnd = 840384, XrefRangeStart = 840341, XrefRangeEnd = 840384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(HashSet<T> toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toRelease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashSetPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_HashSet_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002A124 File Offset: 0x00028324
		// Note: this type is marked as 'beforefieldinit'.
		static HashSetPool()
		{
			Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "HashSetPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr);
			HashSetPool<T>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr, "s_Pool");
			HashSetPool<T>.NativeMethodInfoPtr_Get_Public_Static_HashSet_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr, 100664154);
			HashSetPool<T>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_HashSet_1_T_byref_HashSet_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr, 100664155);
			HashSetPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_HashSet_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr, 100664156);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public HashSetPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002A1E0 File Offset: 0x000283E0
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0002A20B File Offset: 0x0002840B
		public unsafe static ObjectPool<HashSet<T>> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HashSetPool<T>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<HashSet<T>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HashSetPool<T>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_HashSet_1_T_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_PooledObject_HashSet_1_T_byref_HashSet_1_T_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_HashSet_1_T_0;

		// Token: 0x020000BA RID: 186
		[ObfuscatedName("UnityEngine.Rendering.HashSetPool`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TUnique : Object
		{
			// Token: 0x060008D1 RID: 2257 RVA: 0x0002A220 File Offset: 0x00028420
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D2 RID: 2258 RVA: 0x0002A26C File Offset: 0x0002846C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__4_0(HashSet<T> l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_HashSet_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008D3 RID: 2259 RVA: 0x0002A2C8 File Offset: 0x000284C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TUnique()
			{
				Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HashSetPool<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr);
				HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, "<>9");
				HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664159);
				HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_HashSet_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664160);
			}

			// Token: 0x060008D4 RID: 2260 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealed1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0002A36C File Offset: 0x0002856C
			// (set) Token: 0x060008D6 RID: 2262 RVA: 0x0002A397 File Offset: 0x00028597
			public unsafe static HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(HashSetPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000669 RID: 1641
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400066A RID: 1642
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400066B RID: 1643
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_HashSet_1_T_0;
		}
	}
}
