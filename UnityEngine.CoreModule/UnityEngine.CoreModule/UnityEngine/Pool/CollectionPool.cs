using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Pool
{
	// Token: 0x020007EC RID: 2028
	public class CollectionPool<TCollection, TItem> : Object where TCollection : class, new()
	{
		// Token: 0x06002942 RID: 10562 RVA: 0x00082488 File Offset: 0x00080688
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 840246, RefRangeEnd = 840293, XrefRangeStart = 840238, XrefRangeEnd = 840246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TCollection Get()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Get_Public_Static_TCollection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TCollection>(intPtr, false, true);
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000824C8 File Offset: 0x000806C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 840300, RefRangeEnd = 840303, XrefRangeStart = 840293, XrefRangeEnd = 840300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PooledObject<TCollection> Get(out TCollection value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				IntPtr intPtr2;
				if (!typeof(TCollection).IsValueType)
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
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_1_TCollection_byref_TCollection_0, 0, (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(TCollection).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					value = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TCollection>(intPtr5, false, false));
				}
				return new PooledObject<TCollection>(intPtr3);
			}
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x00082568 File Offset: 0x00080768
		[CallerCount(43)]
		[CachedScanResults(RefRangeStart = 840341, RefRangeEnd = 840384, XrefRangeStart = 840303, XrefRangeEnd = 840341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(TCollection toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TCollection).IsValueType)
				{
					TCollection tcollection = toRelease;
					intPtr = ((tcollection is string) ? IL2CPP.ManagedStringToIl2Cpp(tcollection as string) : IL2CPP.Il2CppObjectBaseToPtr(tcollection as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref toRelease;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Release_Public_Static_Void_TCollection_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000825F0 File Offset: 0x000807F0
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionPool()
		{
			Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Pool", "CollectionPool`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCollection>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TItem>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr);
			CollectionPool<TCollection, TItem>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr, "s_Pool");
			CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Get_Public_Static_TCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr, 100666272);
			CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Get_Public_Static_PooledObject_1_TCollection_byref_TCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr, 100666273);
			CollectionPool<TCollection, TItem>.NativeMethodInfoPtr_Release_Public_Static_Void_TCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr, 100666274);
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000039F2 File Offset: 0x00001BF2
		public CollectionPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x000826C0 File Offset: 0x000808C0
		// (set) Token: 0x06002948 RID: 10568 RVA: 0x000826EB File Offset: 0x000808EB
		public unsafe static ObjectPool<TCollection> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CollectionPool<TCollection, TItem>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<TCollection>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CollectionPool<TCollection, TItem>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400182E RID: 6190
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x0400182F RID: 6191
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_TCollection_0;

		// Token: 0x04001830 RID: 6192
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_PooledObject_1_TCollection_byref_TCollection_0;

		// Token: 0x04001831 RID: 6193
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_TCollection_0;

		// Token: 0x020007ED RID: 2029
		[ObfuscatedName("UnityEngine.Pool.CollectionPool`2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed2TCTIUnique : Object
		{
			// Token: 0x06002949 RID: 10569 RVA: 0x00082700 File Offset: 0x00080900
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed2TCTIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600294A RID: 10570 RVA: 0x0008274C File Offset: 0x0008094C
			[CallerCount(0)]
			public unsafe TCollection __cctor_b__5_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr___cctor_b__5_0_Internal_TCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TCollection>(intPtr, false, true);
			}

			// Token: 0x0600294B RID: 10571 RVA: 0x0008279C File Offset: 0x0008099C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840217, XrefRangeEnd = 840238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__5_1(TCollection l)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TCollection).IsValueType)
					{
						TCollection tcollection = l;
						intPtr = ((tcollection is string) ? IL2CPP.ManagedStringToIl2Cpp(tcollection as string) : IL2CPP.Il2CppObjectBaseToPtr(tcollection as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref l;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_TCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x0600294C RID: 10572 RVA: 0x00082834 File Offset: 0x00080A34
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed2TCTIUnique()
			{
				Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TCollection>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TItem>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr);
				CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr, "<>9");
				CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr, 100666277);
				CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr___cctor_b__5_0_Internal_TCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr, 100666278);
				CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_TCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>.NativeClassPtr, 100666279);
			}

			// Token: 0x0600294D RID: 10573 RVA: 0x000039F2 File Offset: 0x00001BF2
			public ObjectCompilerGeneratedNPrivateSealed2TCTIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700060B RID: 1547
			// (get) Token: 0x0600294E RID: 10574 RVA: 0x000828FC File Offset: 0x00080AFC
			// (set) Token: 0x0600294F RID: 10575 RVA: 0x00082927 File Offset: 0x00080B27
			public unsafe static CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CollectionPool<TCollection, TItem>.ObjectCompilerGeneratedNPrivateSealed2TCTIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001832 RID: 6194
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001833 RID: 6195
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001834 RID: 6196
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__5_0_Internal_TCollection_0;

			// Token: 0x04001835 RID: 6197
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_TCollection_0;
		}
	}
}
