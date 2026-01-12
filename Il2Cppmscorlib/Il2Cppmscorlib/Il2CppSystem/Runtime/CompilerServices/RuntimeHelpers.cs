using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005B0 RID: 1456
	public static class RuntimeHelpers : Object
	{
		// Token: 0x060044C6 RID: 17606 RVA: 0x001724BC File Offset: 0x001706BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338508, XrefRangeEnd = 1338509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeArray(Array array, IntPtr fldHandle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fldHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_InitializeArray_Private_Static_Void_Array_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044C7 RID: 17607 RVA: 0x0017251C File Offset: 0x0017071C
		[CallerCount(263)]
		[CachedScanResults(RefRangeStart = 1338519, RefRangeEnd = 1338782, XrefRangeStart = 1338509, XrefRangeEnd = 1338519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeArray(Array array, RuntimeFieldHandle fldHandle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fldHandle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_InitializeArray_Public_Static_Void_Array_RuntimeFieldHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x060044C8 RID: 17608 RVA: 0x0017257C File Offset: 0x0017077C
		public unsafe static int OffsetToStringData
		{
			[CallerCount(240)]
			[CachedScanResults(RefRangeStart = 1338783, RefRangeEnd = 1339023, XrefRangeStart = 1338782, XrefRangeEnd = 1338783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_get_OffsetToStringData_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x001725C0 File Offset: 0x001707C0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetHashCode(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x00172618 File Offset: 0x00170818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339024, RefRangeEnd = 1339025, XrefRangeStart = 1339023, XrefRangeEnd = 1339024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetObjectValue(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_GetObjectValue_Public_Static_Object_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x00172678 File Offset: 0x00170878
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604808, XrefRangeEnd = 604815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SufficientExecutionStack()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_SufficientExecutionStack_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x001726BC File Offset: 0x001708BC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 604808, RefRangeEnd = 604815, XrefRangeStart = 604808, XrefRangeEnd = 604815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryEnsureSufficientExecutionStack()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_TryEnsureSufficientExecutionStack_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x00172700 File Offset: 0x00170900
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareConstrainedRegions()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.NativeMethodInfoPtr_PrepareConstrainedRegions_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x00172734 File Offset: 0x00170934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339025, XrefRangeEnd = 1339031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsReferenceOrContainsReferences<T>()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.MethodInfoStoreGeneric_IsReferenceOrContainsReferences_Public_Static_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x00172778 File Offset: 0x00170978
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeHelpers()
		{
			Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "RuntimeHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr);
			RuntimeHelpers.NativeMethodInfoPtr_InitializeArray_Private_Static_Void_Array_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672382);
			RuntimeHelpers.NativeMethodInfoPtr_InitializeArray_Public_Static_Void_Array_RuntimeFieldHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672383);
			RuntimeHelpers.NativeMethodInfoPtr_get_OffsetToStringData_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672384);
			RuntimeHelpers.NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672385);
			RuntimeHelpers.NativeMethodInfoPtr_GetObjectValue_Public_Static_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672386);
			RuntimeHelpers.NativeMethodInfoPtr_SufficientExecutionStack_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672387);
			RuntimeHelpers.NativeMethodInfoPtr_TryEnsureSufficientExecutionStack_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672388);
			RuntimeHelpers.NativeMethodInfoPtr_PrepareConstrainedRegions_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672389);
			RuntimeHelpers.NativeMethodInfoPtr_IsReferenceOrContainsReferences_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, 100672390);
		}

		// Token: 0x060044D0 RID: 17616 RVA: 0x0000215C File Offset: 0x0000035C
		public RuntimeHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003929 RID: 14633
		private static readonly IntPtr NativeMethodInfoPtr_InitializeArray_Private_Static_Void_Array_IntPtr_0;

		// Token: 0x0400392A RID: 14634
		private static readonly IntPtr NativeMethodInfoPtr_InitializeArray_Public_Static_Void_Array_RuntimeFieldHandle_0;

		// Token: 0x0400392B RID: 14635
		private static readonly IntPtr NativeMethodInfoPtr_get_OffsetToStringData_Public_Static_get_Int32_0;

		// Token: 0x0400392C RID: 14636
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Static_Int32_Object_0;

		// Token: 0x0400392D RID: 14637
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectValue_Public_Static_Object_Object_0;

		// Token: 0x0400392E RID: 14638
		private static readonly IntPtr NativeMethodInfoPtr_SufficientExecutionStack_Private_Static_Boolean_0;

		// Token: 0x0400392F RID: 14639
		private static readonly IntPtr NativeMethodInfoPtr_TryEnsureSufficientExecutionStack_Public_Static_Boolean_0;

		// Token: 0x04003930 RID: 14640
		private static readonly IntPtr NativeMethodInfoPtr_PrepareConstrainedRegions_Public_Static_Void_0;

		// Token: 0x04003931 RID: 14641
		private static readonly IntPtr NativeMethodInfoPtr_IsReferenceOrContainsReferences_Public_Static_Boolean_0;

		// Token: 0x020005B1 RID: 1457
		public sealed class TryCode : MulticastDelegate
		{
			// Token: 0x060044D1 RID: 17617 RVA: 0x0017285C File Offset: 0x00170A5C
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TryCode(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeHelpers.TryCode>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.TryCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044D2 RID: 17618 RVA: 0x001728D4 File Offset: 0x00170AD4
			[CallerCount(0)]
			public unsafe void Invoke(Object userData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.TryCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060044D3 RID: 17619 RVA: 0x0017292D File Offset: 0x00170B2D
			// Note: this type is marked as 'beforefieldinit'.
			static TryCode()
			{
				Il2CppClassPointerStore<RuntimeHelpers.TryCode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, "TryCode");
				RuntimeHelpers.TryCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers.TryCode>.NativeClassPtr, 100672391);
				RuntimeHelpers.TryCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers.TryCode>.NativeClassPtr, 100672392);
			}

			// Token: 0x060044D4 RID: 17620 RVA: 0x00005EF1 File Offset: 0x000040F1
			public TryCode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060044D5 RID: 17621 RVA: 0x0017296B File Offset: 0x00170B6B
			public static implicit operator RuntimeHelpers.TryCode(Action<Object> A_0)
			{
				return DelegateSupport.ConvertDelegate<RuntimeHelpers.TryCode>(A_0);
			}

			// Token: 0x060044D6 RID: 17622 RVA: 0x00172973 File Offset: 0x00170B73
			public static RuntimeHelpers.TryCode operator +(RuntimeHelpers.TryCode A_0, RuntimeHelpers.TryCode A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<RuntimeHelpers.TryCode>();
			}

			// Token: 0x060044D7 RID: 17623 RVA: 0x00172981 File Offset: 0x00170B81
			public static RuntimeHelpers.TryCode operator -(RuntimeHelpers.TryCode A_0, RuntimeHelpers.TryCode A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<RuntimeHelpers.TryCode>();
				}
				return delegate2;
			}

			// Token: 0x04003932 RID: 14642
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04003933 RID: 14643
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
		}

		// Token: 0x020005B2 RID: 1458
		public sealed class CleanupCode : MulticastDelegate
		{
			// Token: 0x060044D8 RID: 17624 RVA: 0x00172994 File Offset: 0x00170B94
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 159272, RefRangeEnd = 159278, XrefRangeStart = 159272, XrefRangeEnd = 159278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CleanupCode(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeHelpers.CleanupCode>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.CleanupCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044D9 RID: 17625 RVA: 0x00172A0C File Offset: 0x00170C0C
			[CallerCount(0)]
			public unsafe void Invoke(Object userData, bool exceptionThrown)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionThrown;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeHelpers.CleanupCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060044DA RID: 17626 RVA: 0x00172A78 File Offset: 0x00170C78
			// Note: this type is marked as 'beforefieldinit'.
			static CleanupCode()
			{
				Il2CppClassPointerStore<RuntimeHelpers.CleanupCode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr, "CleanupCode");
				RuntimeHelpers.CleanupCode.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers.CleanupCode>.NativeClassPtr, 100672393);
				RuntimeHelpers.CleanupCode.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeHelpers.CleanupCode>.NativeClassPtr, 100672394);
			}

			// Token: 0x060044DB RID: 17627 RVA: 0x00005EF1 File Offset: 0x000040F1
			public CleanupCode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060044DC RID: 17628 RVA: 0x00172AB6 File Offset: 0x00170CB6
			public static implicit operator RuntimeHelpers.CleanupCode(Action<Object, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<RuntimeHelpers.CleanupCode>(A_0);
			}

			// Token: 0x060044DD RID: 17629 RVA: 0x00172ABE File Offset: 0x00170CBE
			public static RuntimeHelpers.CleanupCode operator +(RuntimeHelpers.CleanupCode A_0, RuntimeHelpers.CleanupCode A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<RuntimeHelpers.CleanupCode>();
			}

			// Token: 0x060044DE RID: 17630 RVA: 0x00172ACC File Offset: 0x00170CCC
			public static RuntimeHelpers.CleanupCode operator -(RuntimeHelpers.CleanupCode A_0, RuntimeHelpers.CleanupCode A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<RuntimeHelpers.CleanupCode>();
				}
				return delegate2;
			}

			// Token: 0x04003934 RID: 14644
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04003935 RID: 14645
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_Boolean_0;
		}

		// Token: 0x020005B3 RID: 1459
		private sealed class MethodInfoStoreGeneric_IsReferenceOrContainsReferences_Public_Static_Boolean_0<T>
		{
			// Token: 0x04003936 RID: 14646
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RuntimeHelpers.NativeMethodInfoPtr_IsReferenceOrContainsReferences_Public_Static_Boolean_0, Il2CppClassPointerStore<RuntimeHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
