using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C2 RID: 194
	public static class PredefinedTypes : Object
	{
		// Token: 0x060009C5 RID: 2501 RVA: 0x0003A54C File Offset: 0x0003874C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974591, XrefRangeEnd = 974607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol DelayLoadPredefSym(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypes.NativeMethodInfoPtr_DelayLoadPredefSym_Private_Static_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0003A5A8 File Offset: 0x000387A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974607, RefRangeEnd = 974608, XrefRangeStart = 974607, XrefRangeEnd = 974607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol InitializePredefinedType(AggregateSymbol sym, PredefinedType pt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypes.NativeMethodInfoPtr_InitializePredefinedType_Internal_Static_AggregateSymbol_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0003A61C File Offset: 0x0003881C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 974632, RefRangeEnd = 974637, XrefRangeStart = 974608, XrefRangeEnd = 974632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol GetPredefinedAggregate(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypes.NativeMethodInfoPtr_GetPredefinedAggregate_Public_Static_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0003A678 File Offset: 0x00038878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974637, XrefRangeEnd = 974656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNiceName(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypes.NativeMethodInfoPtr_GetNiceName_Private_Static_String_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0003A6C8 File Offset: 0x000388C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974678, RefRangeEnd = 974679, XrefRangeStart = 974656, XrefRangeEnd = 974678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNiceName(AggregateSymbol type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PredefinedTypes.NativeMethodInfoPtr_GetNiceName_Public_Static_String_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0003A71C File Offset: 0x0003891C
		// Note: this type is marked as 'beforefieldinit'.
		static PredefinedTypes()
		{
			Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PredefinedTypes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr);
			PredefinedTypes.NativeFieldInfoPtr_s_predefSymbols = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, "s_predefSymbols");
			PredefinedTypes.NativeMethodInfoPtr_DelayLoadPredefSym_Private_Static_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, 100664667);
			PredefinedTypes.NativeMethodInfoPtr_InitializePredefinedType_Internal_Static_AggregateSymbol_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, 100664668);
			PredefinedTypes.NativeMethodInfoPtr_GetPredefinedAggregate_Public_Static_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, 100664669);
			PredefinedTypes.NativeMethodInfoPtr_GetNiceName_Private_Static_String_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, 100664670);
			PredefinedTypes.NativeMethodInfoPtr_GetNiceName_Public_Static_String_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PredefinedTypes>.NativeClassPtr, 100664671);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000020F4 File Offset: 0x000002F4
		public PredefinedTypes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0003A7C4 File Offset: 0x000389C4
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0003A7EF File Offset: 0x000389EF
		public unsafe static Il2CppReferenceArray<AggregateSymbol> s_predefSymbols
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PredefinedTypes.NativeFieldInfoPtr_s_predefSymbols, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AggregateSymbol>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PredefinedTypes.NativeFieldInfoPtr_s_predefSymbols, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A32 RID: 2610
		private static readonly IntPtr NativeFieldInfoPtr_s_predefSymbols;

		// Token: 0x04000A33 RID: 2611
		private static readonly IntPtr NativeMethodInfoPtr_DelayLoadPredefSym_Private_Static_AggregateSymbol_PredefinedType_0;

		// Token: 0x04000A34 RID: 2612
		private static readonly IntPtr NativeMethodInfoPtr_InitializePredefinedType_Internal_Static_AggregateSymbol_AggregateSymbol_PredefinedType_0;

		// Token: 0x04000A35 RID: 2613
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefinedAggregate_Public_Static_AggregateSymbol_PredefinedType_0;

		// Token: 0x04000A36 RID: 2614
		private static readonly IntPtr NativeMethodInfoPtr_GetNiceName_Private_Static_String_PredefinedType_0;

		// Token: 0x04000A37 RID: 2615
		private static readonly IntPtr NativeMethodInfoPtr_GetNiceName_Public_Static_String_AggregateSymbol_0;
	}
}
