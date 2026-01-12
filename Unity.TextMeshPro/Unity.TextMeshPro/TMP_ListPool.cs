using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x0200006A RID: 106
	public static class TMP_ListPool<T> : Object
	{
		// Token: 0x060008AB RID: 2219 RVA: 0x0002948C File Offset: 0x0002768C
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840246, XrefRangeEnd = 840293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x000294D4 File Offset: 0x000276D4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 913370, RefRangeEnd = 913377, XrefRangeStart = 913340, XrefRangeEnd = 913370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(List<T> toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toRelease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00029520 File Offset: 0x00027720
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_ListPool()
		{
			Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_ListPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr);
			TMP_ListPool<T>.NativeFieldInfoPtr_s_ListPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr, "s_ListPool");
			TMP_ListPool<T>.NativeMethodInfoPtr_Get_Public_Static_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr, 100664198);
			TMP_ListPool<T>.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr, 100664199);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_ListPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x000295C8 File Offset: 0x000277C8
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x000295F3 File Offset: 0x000277F3
		public unsafe static TMP_ObjectPool<List<T>> s_ListPool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_ListPool<T>.NativeFieldInfoPtr_s_ListPool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_ObjectPool<List<T>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ListPool<T>.NativeFieldInfoPtr_s_ListPool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeFieldInfoPtr_s_ListPool;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_List_1_T_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_List_1_T_0;

		// Token: 0x0200006B RID: 107
		[ObfuscatedName("TMPro.TMP_ListPool`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TUnique : Object
		{
			// Token: 0x060008B1 RID: 2225 RVA: 0x00029608 File Offset: 0x00027808
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B2 RID: 2226 RVA: 0x00029654 File Offset: 0x00027854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913326, XrefRangeEnd = 913340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__3_0(List<T> l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(l);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__3_0_Internal_Void_List_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008B3 RID: 2227 RVA: 0x000296B0 File Offset: 0x000278B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TUnique()
			{
				Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_ListPool<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr);
				TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, "<>9");
				TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664202);
				TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeMethodInfoPtr___cctor_b__3_0_Internal_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>.NativeClassPtr, 100664203);
			}

			// Token: 0x060008B4 RID: 2228 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealed1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002F7 RID: 759
			// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00029754 File Offset: 0x00027954
			// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0002977F File Offset: 0x0002797F
			public unsafe static TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_ListPool<T>.ObjectCompilerGeneratedNPrivateSealed1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400069B RID: 1691
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400069C RID: 1692
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400069D RID: 1693
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__3_0_Internal_Void_List_1_T_0;
		}
	}
}
