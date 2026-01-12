using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000057 RID: 87
	public static class EXPRExtensions : Object
	{
		// Token: 0x06000455 RID: 1109 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970236, RefRangeEnd = 970237, XrefRangeStart = 970200, XrefRangeEnd = 970236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr Map(this Expr expr, Func<Expr, Expr> f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_Map_Public_Static_Expr_Expr_Func_2_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001CE4C File Offset: 0x0001B04C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970243, RefRangeEnd = 970244, XrefRangeStart = 970237, XrefRangeEnd = 970243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Expr> ToEnumerable(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_ToEnumerable_Public_Static_IEnumerable_1_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Expr>>(intPtr3) : null;
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001CEAC File Offset: 0x0001B0AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970244, RefRangeEnd = 970245, XrefRangeStart = 970244, XrefRangeEnd = 970244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isLvalue(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_isLvalue_Public_Static_Boolean_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001CF04 File Offset: 0x0001B104
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 970245, RefRangeEnd = 970254, XrefRangeStart = 970245, XrefRangeEnd = 970245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isChecked(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_isChecked_Public_Static_Boolean_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001CF5C File Offset: 0x0001B15C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 970262, RefRangeEnd = 970265, XrefRangeStart = 970254, XrefRangeEnd = 970262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isNull(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_isNull_Public_Static_Boolean_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970265, XrefRangeEnd = 970268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsZero(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_IsZero_Public_Static_Boolean_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001D00C File Offset: 0x0001B20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970268, XrefRangeEnd = 970271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GetSeqVal(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_GetSeqVal_Private_Static_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001D06C File Offset: 0x0001B26C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 970279, RefRangeEnd = 970287, XrefRangeStart = 970271, XrefRangeEnd = 970279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GetConst(this Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions.NativeMethodInfoPtr_GetConst_Public_Static_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001D0CC File Offset: 0x0001B2CC
		// Note: this type is marked as 'beforefieldinit'.
		static EXPRExtensions()
		{
			Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "EXPRExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr);
			EXPRExtensions.NativeMethodInfoPtr_Map_Public_Static_Expr_Expr_Func_2_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663931);
			EXPRExtensions.NativeMethodInfoPtr_ToEnumerable_Public_Static_IEnumerable_1_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663932);
			EXPRExtensions.NativeMethodInfoPtr_isLvalue_Public_Static_Boolean_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663933);
			EXPRExtensions.NativeMethodInfoPtr_isChecked_Public_Static_Boolean_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663934);
			EXPRExtensions.NativeMethodInfoPtr_isNull_Public_Static_Boolean_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663935);
			EXPRExtensions.NativeMethodInfoPtr_IsZero_Public_Static_Boolean_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663936);
			EXPRExtensions.NativeMethodInfoPtr_GetSeqVal_Private_Static_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663937);
			EXPRExtensions.NativeMethodInfoPtr_GetConst_Public_Static_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, 100663938);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000020F4 File Offset: 0x000002F4
		public EXPRExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_Map_Public_Static_Expr_Expr_Func_2_Expr_Expr_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_ToEnumerable_Public_Static_IEnumerable_1_Expr_Expr_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_isLvalue_Public_Static_Boolean_Expr_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_isChecked_Public_Static_Boolean_Expr_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_isNull_Public_Static_Boolean_Expr_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_IsZero_Public_Static_Boolean_Expr_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_GetSeqVal_Private_Static_Expr_Expr_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_GetConst_Public_Static_Expr_Expr_0;

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.Semantics.EXPRExtensions/<ToEnumerable>d__1")]
		public sealed class _ToEnumerable_d__1 : Object
		{
			// Token: 0x0600045F RID: 1119 RVA: 0x0001D19C File Offset: 0x0001B39C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ToEnumerable_d__1(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000460 RID: 1120 RVA: 0x0001D1FC File Offset: 0x0001B3FC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x0001D240 File Offset: 0x0001B440
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970185, XrefRangeEnd = 970186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001D290 File Offset: 0x0001B490
			public unsafe Expr System.Collections.Generic.IEnumerator<Microsoft.CSharp.RuntimeBinder.Semantics.Expr>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__get_Current_Private_Virtual_Final_New_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
				}
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970186, XrefRangeEnd = 970192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001D32C File Offset: 0x0001B52C
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000465 RID: 1125 RVA: 0x0001D384 File Offset: 0x0001B584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970192, XrefRangeEnd = 970200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Expr> System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Expr>>(intPtr3) : null;
			}

			// Token: 0x06000466 RID: 1126 RVA: 0x0001D3DC File Offset: 0x0001B5DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000467 RID: 1127 RVA: 0x0001D434 File Offset: 0x0001B634
			// Note: this type is marked as 'beforefieldinit'.
			static _ToEnumerable_d__1()
			{
				Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EXPRExtensions>.NativeClassPtr, "<ToEnumerable>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr);
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "<>1__state");
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "<>2__current");
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "<>l__initialThreadId");
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_expr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "expr");
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr___3__expr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "<>3__expr");
				EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr__list_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, "<list>5__2");
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663939);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663940);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663941);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__get_Current_Private_Virtual_Final_New_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663942);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663943);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663944);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663945);
				EXPRExtensions._ToEnumerable_d__1.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EXPRExtensions._ToEnumerable_d__1>.NativeClassPtr, 100663946);
			}

			// Token: 0x06000468 RID: 1128 RVA: 0x000020F4 File Offset: 0x000002F4
			public _ToEnumerable_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000469 RID: 1129 RVA: 0x0001D578 File Offset: 0x0001B778
			// (set) Token: 0x0600046A RID: 1130 RVA: 0x0001D5A0 File Offset: 0x0001B7A0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x0600046B RID: 1131 RVA: 0x0001D5C4 File Offset: 0x0001B7C4
			// (set) Token: 0x0600046C RID: 1132 RVA: 0x0001D5F8 File Offset: 0x0001B7F8
			public unsafe Expr field_Private_Expr_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Expr_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x0600046D RID: 1133 RVA: 0x0001D620 File Offset: 0x0001B820
			// (set) Token: 0x0600046E RID: 1134 RVA: 0x0001D648 File Offset: 0x0001B848
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001D66C File Offset: 0x0001B86C
			// (set) Token: 0x06000470 RID: 1136 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
			public unsafe Expr expr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_expr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr_expr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x06000471 RID: 1137 RVA: 0x0001D6C8 File Offset: 0x0001B8C8
			// (set) Token: 0x06000472 RID: 1138 RVA: 0x0001D6FC File Offset: 0x0001B8FC
			public unsafe Expr __3__expr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr___3__expr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr___3__expr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000473 RID: 1139 RVA: 0x0001D724 File Offset: 0x0001B924
			// (set) Token: 0x06000474 RID: 1140 RVA: 0x0001D758 File Offset: 0x0001B958
			public unsafe ExprList _list_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr__list_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprList>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EXPRExtensions._ToEnumerable_d__1.NativeFieldInfoPtr__list_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeFieldInfoPtr_expr;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeFieldInfoPtr___3__expr;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeFieldInfoPtr__list_5__2;

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__get_Current_Private_Virtual_Final_New_get_Expr_0;

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Microsoft_CSharp_RuntimeBinder_Semantics_Expr__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Expr_0;

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
