using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000089 RID: 137
	public static class SymFactory : Object
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x0002916C File Offset: 0x0002736C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972522, RefRangeEnd = 972524, XrefRangeStart = 972466, XrefRangeEnd = 972522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Symbol NewBasicSymbol(EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique kind, Name name, ParentSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_NewBasicSymbol_Private_Static_Symbol_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_Name_ParentSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000291F8 File Offset: 0x000273F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972527, RefRangeEnd = 972528, XrefRangeStart = 972524, XrefRangeEnd = 972527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamespaceSymbol CreateNamespace(Name name, NamespaceSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateNamespace_Public_Static_NamespaceSymbol_Name_NamespaceSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamespaceSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00029270 File Offset: 0x00027470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972537, RefRangeEnd = 972538, XrefRangeStart = 972528, XrefRangeEnd = 972537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol CreateAggregate(Name name, NamespaceOrAggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateAggregate_Public_Static_AggregateSymbol_Name_NamespaceOrAggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000292E8 File Offset: 0x000274E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972565, RefRangeEnd = 972566, XrefRangeStart = 972538, XrefRangeEnd = 972565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FieldSymbol CreateMemberVar(Name name, AggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateMemberVar_Public_Static_FieldSymbol_Name_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00029360 File Offset: 0x00027560
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972594, RefRangeEnd = 972595, XrefRangeStart = 972566, XrefRangeEnd = 972594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LocalVariableSymbol CreateLocalVar(Name name, Scope parent, CType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateLocalVar_Public_Static_LocalVariableSymbol_Name_Scope_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalVariableSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x000293F0 File Offset: 0x000275F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972595, XrefRangeEnd = 972621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol CreateMethod(Name name, AggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateMethod_Public_Static_MethodSymbol_Name_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00029468 File Offset: 0x00027668
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972648, RefRangeEnd = 972649, XrefRangeStart = 972621, XrefRangeEnd = 972648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertySymbol CreateProperty(Name name, AggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateProperty_Public_Static_PropertySymbol_Name_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertySymbol>(intPtr3) : null;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000294E0 File Offset: 0x000276E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972675, RefRangeEnd = 972676, XrefRangeStart = 972649, XrefRangeEnd = 972675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventSymbol CreateEvent(Name name, AggregateSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateEvent_Public_Static_EventSymbol_Name_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00029558 File Offset: 0x00027758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972702, RefRangeEnd = 972703, XrefRangeStart = 972676, XrefRangeEnd = 972702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterSymbol CreateMethodTypeParameter(Name pName, MethodSymbol pParent, int index, int indexTotal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pParent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexTotal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateMethodTypeParameter_Public_Static_TypeParameterSymbol_Name_MethodSymbol_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000295F4 File Offset: 0x000277F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972729, RefRangeEnd = 972730, XrefRangeStart = 972703, XrefRangeEnd = 972729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterSymbol CreateClassTypeParameter(Name pName, AggregateSymbol pParent, int index, int indexTotal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pParent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexTotal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateClassTypeParameter_Public_Static_TypeParameterSymbol_Name_AggregateSymbol_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterSymbol>(intPtr3) : null;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00029690 File Offset: 0x00027890
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972747, RefRangeEnd = 972748, XrefRangeStart = 972730, XrefRangeEnd = 972747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Scope CreateScope()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateScope_Public_Static_Scope_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Scope>(intPtr3) : null;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000296D8 File Offset: 0x000278D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972774, RefRangeEnd = 972775, XrefRangeStart = 972748, XrefRangeEnd = 972774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexerSymbol CreateIndexer(Name name, ParentSymbol parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymFactory.NativeMethodInfoPtr_CreateIndexer_Public_Static_IndexerSymbol_Name_ParentSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexerSymbol>(intPtr3) : null;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00029750 File Offset: 0x00027950
		// Note: this type is marked as 'beforefieldinit'.
		static SymFactory()
		{
			Il2CppClassPointerStore<SymFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "SymFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymFactory>.NativeClassPtr);
			SymFactory.NativeMethodInfoPtr_NewBasicSymbol_Private_Static_Symbol_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_Name_ParentSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664212);
			SymFactory.NativeMethodInfoPtr_CreateNamespace_Public_Static_NamespaceSymbol_Name_NamespaceSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664213);
			SymFactory.NativeMethodInfoPtr_CreateAggregate_Public_Static_AggregateSymbol_Name_NamespaceOrAggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664214);
			SymFactory.NativeMethodInfoPtr_CreateMemberVar_Public_Static_FieldSymbol_Name_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664215);
			SymFactory.NativeMethodInfoPtr_CreateLocalVar_Public_Static_LocalVariableSymbol_Name_Scope_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664216);
			SymFactory.NativeMethodInfoPtr_CreateMethod_Public_Static_MethodSymbol_Name_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664217);
			SymFactory.NativeMethodInfoPtr_CreateProperty_Public_Static_PropertySymbol_Name_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664218);
			SymFactory.NativeMethodInfoPtr_CreateEvent_Public_Static_EventSymbol_Name_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664219);
			SymFactory.NativeMethodInfoPtr_CreateMethodTypeParameter_Public_Static_TypeParameterSymbol_Name_MethodSymbol_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664220);
			SymFactory.NativeMethodInfoPtr_CreateClassTypeParameter_Public_Static_TypeParameterSymbol_Name_AggregateSymbol_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664221);
			SymFactory.NativeMethodInfoPtr_CreateScope_Public_Static_Scope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664222);
			SymFactory.NativeMethodInfoPtr_CreateIndexer_Public_Static_IndexerSymbol_Name_ParentSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymFactory>.NativeClassPtr, 100664223);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_NewBasicSymbol_Private_Static_Symbol_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_Name_ParentSymbol_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_CreateNamespace_Public_Static_NamespaceSymbol_Name_NamespaceSymbol_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_CreateAggregate_Public_Static_AggregateSymbol_Name_NamespaceOrAggregateSymbol_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeMethodInfoPtr_CreateMemberVar_Public_Static_FieldSymbol_Name_AggregateSymbol_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr_CreateLocalVar_Public_Static_LocalVariableSymbol_Name_Scope_CType_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethod_Public_Static_MethodSymbol_Name_AggregateSymbol_0;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Public_Static_PropertySymbol_Name_AggregateSymbol_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_Public_Static_EventSymbol_Name_AggregateSymbol_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethodTypeParameter_Public_Static_TypeParameterSymbol_Name_MethodSymbol_Int32_Int32_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_CreateClassTypeParameter_Public_Static_TypeParameterSymbol_Name_AggregateSymbol_Int32_Int32_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_CreateScope_Public_Static_Scope_0;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_CreateIndexer_Public_Static_IndexerSymbol_Name_ParentSymbol_0;
	}
}
