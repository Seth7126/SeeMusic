using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000041 RID: 65
	public static class AotHelper : Object
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x00015394 File Offset: 0x00013594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 881878, RefRangeEnd = 881879, XrefRangeStart = 881871, XrefRangeEnd = 881878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Ensure(Action action)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AotHelper.NativeMethodInfoPtr_Ensure_Public_Static_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000153E0 File Offset: 0x000135E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 881897, RefRangeEnd = 881899, XrefRangeStart = 881879, XrefRangeEnd = 881897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureType<T>() where T : new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AotHelper.MethodInfoStoreGeneric_EnsureType_Public_Static_Void_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00015414 File Offset: 0x00013614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 881899, XrefRangeEnd = 881903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFalse()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AotHelper.NativeMethodInfoPtr_IsFalse_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00015458 File Offset: 0x00013658
		// Note: this type is marked as 'beforefieldinit'.
		static AotHelper()
		{
			Il2CppClassPointerStore<AotHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "AotHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AotHelper>.NativeClassPtr);
			AotHelper.NativeFieldInfoPtr_s_alwaysFalse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AotHelper>.NativeClassPtr, "s_alwaysFalse");
			AotHelper.NativeMethodInfoPtr_Ensure_Public_Static_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AotHelper>.NativeClassPtr, 100663796);
			AotHelper.NativeMethodInfoPtr_EnsureType_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AotHelper>.NativeClassPtr, 100663797);
			AotHelper.NativeMethodInfoPtr_IsFalse_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AotHelper>.NativeClassPtr, 100663798);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00002B3B File Offset: 0x00000D3B
		public AotHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x000154D8 File Offset: 0x000136D8
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x000154F6 File Offset: 0x000136F6
		public unsafe static bool s_alwaysFalse
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(AotHelper.NativeFieldInfoPtr_s_alwaysFalse, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AotHelper.NativeFieldInfoPtr_s_alwaysFalse, (void*)(&value));
			}
		}

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_s_alwaysFalse;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_Ensure_Public_Static_Void_Action_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_EnsureType_Public_Static_Void_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_IsFalse_Public_Static_Boolean_0;

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("Newtonsoft.Json.Utilities.AotHelper/<>c__1`1")]
		[Serializable]
		public sealed class __c__1<T> : Object where T : new()
		{
			// Token: 0x060003A7 RID: 935 RVA: 0x00015508 File Offset: 0x00013708
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AotHelper.__c__1<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003A8 RID: 936 RVA: 0x00015554 File Offset: 0x00013754
			[CallerCount(0)]
			public unsafe void _EnsureType_b__1_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AotHelper.__c__1<T>.NativeMethodInfoPtr__EnsureType_b__1_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003A9 RID: 937 RVA: 0x00015598 File Offset: 0x00013798
			// Note: this type is marked as 'beforefieldinit'.
			static __c__1()
			{
				Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AotHelper>.NativeClassPtr, "<>c__1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr);
				AotHelper.__c__1<T>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr, "<>9");
				AotHelper.__c__1<T>.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr, "<>9__1_0");
				AotHelper.__c__1<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr, 100663801);
				AotHelper.__c__1<T>.NativeMethodInfoPtr__EnsureType_b__1_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AotHelper.__c__1<T>>.NativeClassPtr, 100663802);
			}

			// Token: 0x060003AA RID: 938 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060003AB RID: 939 RVA: 0x00015650 File Offset: 0x00013850
			// (set) Token: 0x060003AC RID: 940 RVA: 0x0001567B File Offset: 0x0001387B
			public unsafe static AotHelper.__c__1<T> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AotHelper.__c__1<T>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AotHelper.__c__1<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AotHelper.__c__1<T>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060003AD RID: 941 RVA: 0x00015690 File Offset: 0x00013890
			// (set) Token: 0x060003AE RID: 942 RVA: 0x000156BB File Offset: 0x000138BB
			public unsafe static Action __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AotHelper.__c__1<T>.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AotHelper.__c__1<T>.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000338 RID: 824
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000339 RID: 825
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x0400033A RID: 826
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400033B RID: 827
			private static readonly IntPtr NativeMethodInfoPtr__EnsureType_b__1_0_Internal_Void_0;
		}

		// Token: 0x02000043 RID: 67
		private sealed class MethodInfoStoreGeneric_EnsureType_Public_Static_Void_0<T>
		{
			// Token: 0x0400033C RID: 828
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AotHelper.NativeMethodInfoPtr_EnsureType_Public_Static_Void_0, Il2CppClassPointerStore<AotHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
