using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002F7 RID: 759
	public static class DelegateHelpers : Object
	{
		// Token: 0x060018D7 RID: 6359 RVA: 0x0008AFF0 File Offset: 0x000891F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871162, RefRangeEnd = 871163, XrefRangeStart = 871062, XrefRangeEnd = 871162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type MakeDelegate(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_MakeDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x0008B04E File Offset: 0x0008924E
		// Note: this type is marked as 'beforefieldinit'.
		static DelegateHelpers()
		{
			Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "DelegateHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr);
			DelegateHelpers.NativeMethodInfoPtr_MakeDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666336);
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x00002075 File Offset: 0x00000275
		public DelegateHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010BF RID: 4287
		private static readonly IntPtr NativeMethodInfoPtr_MakeDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x020002F8 RID: 760
		[ObfuscatedName("System.Linq.Expressions.Interpreter.DelegateHelpers/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique : Object
		{
			// Token: 0x060018DA RID: 6362 RVA: 0x0008B088 File Offset: 0x00089288
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060018DB RID: 6363 RVA: 0x0008B0D4 File Offset: 0x000892D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871060, XrefRangeEnd = 871062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MakeDelegate_b__1_0(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__MakeDelegate_b__1_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060018DC RID: 6364 RVA: 0x0008B13C File Offset: 0x0008933C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique()
			{
				Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr);
				DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, "<>9");
				DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, "<>9__1_0");
				DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, 100666338);
				DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__MakeDelegate_b__1_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, 100666339);
			}

			// Token: 0x060018DD RID: 6365 RVA: 0x00002075 File Offset: 0x00000275
			public ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700064C RID: 1612
			// (get) Token: 0x060018DE RID: 6366 RVA: 0x0008B1B8 File Offset: 0x000893B8
			// (set) Token: 0x060018DF RID: 6367 RVA: 0x0008B1E3 File Offset: 0x000893E3
			public unsafe static DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700064D RID: 1613
			// (get) Token: 0x060018E0 RID: 6368 RVA: 0x0008B1F8 File Offset: 0x000893F8
			// (set) Token: 0x060018E1 RID: 6369 RVA: 0x0008B223 File Offset: 0x00089423
			public unsafe static Func<Type, bool> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DelegateHelpers.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040010C0 RID: 4288
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040010C1 RID: 4289
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040010C2 RID: 4290
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040010C3 RID: 4291
			private static readonly IntPtr NativeMethodInfoPtr__MakeDelegate_b__1_0_Internal_Boolean_Type_0;
		}
	}
}
