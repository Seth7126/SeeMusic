using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq
{
	// Token: 0x02000081 RID: 129
	public class IdentityFunction<TElement> : Object
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00019C08 File Offset: 0x00017E08
		public unsafe static Func<TElement, TElement> Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 850440, XrefRangeEnd = 850461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityFunction<TElement>.NativeMethodInfoPtr_get_Instance_Public_Static_get_Func_2_TElement_TElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<TElement, TElement>>(intPtr3) : null;
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00019C50 File Offset: 0x00017E50
		// Note: this type is marked as 'beforefieldinit'.
		static IdentityFunction()
		{
			Il2CppClassPointerStore<IdentityFunction<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "IdentityFunction`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentityFunction<TElement>>.NativeClassPtr);
			IdentityFunction<TElement>.NativeMethodInfoPtr_get_Instance_Public_Static_get_Func_2_TElement_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityFunction<TElement>>.NativeClassPtr, 100663659);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002075 File Offset: 0x00000275
		public IdentityFunction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_Func_2_TElement_TElement_0;

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("System.Linq.IdentityFunction`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique : Object
		{
			// Token: 0x0600039B RID: 923 RVA: 0x00019CD0 File Offset: 0x00017ED0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600039C RID: 924 RVA: 0x00019D1C File Offset: 0x00017F1C
			[CallerCount(0)]
			public unsafe TElement _get_Instance_b__1_0(TElement x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(TElement).IsValueType)
					{
						TElement telement = x;
						intPtr = ((telement is string) ? IL2CPP.ManagedStringToIl2Cpp(telement as string) : IL2CPP.Il2CppObjectBaseToPtr(telement as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref x;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeMethodInfoPtr__get_Instance_b__1_0_Internal_TElement_TElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					return IL2CPP.PointerToValueGeneric<TElement>(intPtr2, false, true);
				}
			}

			// Token: 0x0600039D RID: 925 RVA: 0x00019DC0 File Offset: 0x00017FC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique()
			{
				Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IdentityFunction<TElement>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr);
				IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr, "<>9");
				IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr, "<>9__1_0");
				IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr, 100663661);
				IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeMethodInfoPtr__get_Instance_b__1_0_Internal_TElement_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>.NativeClassPtr, 100663662);
			}

			// Token: 0x0600039E RID: 926 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x0600039F RID: 927 RVA: 0x00019E78 File Offset: 0x00018078
			// (set) Token: 0x060003A0 RID: 928 RVA: 0x00019EA3 File Offset: 0x000180A3
			public unsafe static IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060003A1 RID: 929 RVA: 0x00019EB8 File Offset: 0x000180B8
			// (set) Token: 0x060003A2 RID: 930 RVA: 0x00019EE3 File Offset: 0x000180E3
			public unsafe static Func<TElement, TElement> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TElement, TElement>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(IdentityFunction<TElement>.ObjectCompilerGeneratedNPrivateSealed1TEFu2TETEUnique.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeMethodInfoPtr__get_Instance_b__1_0_Internal_TElement_TElement_0;
		}
	}
}
