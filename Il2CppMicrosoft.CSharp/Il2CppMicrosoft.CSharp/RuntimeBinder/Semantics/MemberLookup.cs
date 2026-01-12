using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200006B RID: 107
	public sealed class MemberLookup : Object
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x0001F6C4 File Offset: 0x0001D8C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970749, RefRangeEnd = 970750, XrefRangeStart = 970738, XrefRangeEnd = 970749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordType(AggregateType type, Symbol sym)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sym);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_RecordType_Private_Void_AggregateType_Symbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001F738 File Offset: 0x0001D938
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970835, RefRangeEnd = 970839, XrefRangeStart = 970750, XrefRangeEnd = 970835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SearchSingleType(AggregateType typeCur, out bool pfHideByName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeCur);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pfHideByName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_SearchSingleType_Private_Boolean_AggregateType_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001F7B4 File Offset: 0x0001D9B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970862, RefRangeEnd = 970864, XrefRangeStart = 970839, XrefRangeEnd = 970862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDynamicMember(Symbol sym)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_IsDynamicMember_Private_Static_Boolean_Symbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0001F80C File Offset: 0x0001DA0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970864, XrefRangeEnd = 970870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LookupInClass(AggregateType typeStart, ref AggregateType ptypeEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeStart);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(ptypeEnd);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_LookupInClass_Private_Boolean_AggregateType_byref_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ptypeEnd = ((intPtr4 == 0) ? null : new AggregateType(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001F8AC File Offset: 0x0001DAAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970887, RefRangeEnd = 970888, XrefRangeStart = 970870, XrefRangeEnd = 970887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LookupInInterfaces(AggregateType typeStart, TypeArray types)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeStart);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_LookupInInterfaces_Private_Boolean_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001F92C File Offset: 0x0001DB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970888, XrefRangeEnd = 970951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException ReportBogus(SymWithType swt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_ReportBogus_Private_Static_RuntimeBinderException_SymWithType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001F98C File Offset: 0x0001DB8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970956, RefRangeEnd = 970958, XrefRangeStart = 970951, XrefRangeEnd = 970956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDelegateType(CType pSrcType, AggregateType pAggType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSrcType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pAggType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_IsDelegateType_Private_Static_Boolean_CType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001F9FC File Offset: 0x0001DBFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970999, RefRangeEnd = 971003, XrefRangeStart = 970958, XrefRangeEnd = 970999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberLookup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001FA48 File Offset: 0x0001DC48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 971038, RefRangeEnd = 971039, XrefRangeStart = 971003, XrefRangeEnd = 971038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Lookup(CType typeSrc, Expr obj, ParentSymbol symWhere, Name name, int arity, MemLookFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arity;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_Lookup_Public_Boolean_CType_Expr_ParentSymbol_Name_Int32_MemLookFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001FB20 File Offset: 0x0001DD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971039, XrefRangeEnd = 971040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_FError_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001FB70 File Offset: 0x0001DD70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymWithType SwtFirst()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_SwtFirst_Public_SymWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 971040, XrefRangeEnd = 971073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception ReportErrors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemberLookup.NativeMethodInfoPtr_ReportErrors_Public_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001FC20 File Offset: 0x0001DE20
		// Note: this type is marked as 'beforefieldinit'.
		static MemberLookup()
		{
			Il2CppClassPointerStore<MemberLookup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MemberLookup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr);
			MemberLookup.NativeFieldInfoPtr__typeSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_typeSrc");
			MemberLookup.NativeFieldInfoPtr__typeQual = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_typeQual");
			MemberLookup.NativeFieldInfoPtr__symWhere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_symWhere");
			MemberLookup.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_name");
			MemberLookup.NativeFieldInfoPtr__arity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_arity");
			MemberLookup.NativeFieldInfoPtr__flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_flags");
			MemberLookup.NativeFieldInfoPtr__rgtypeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_rgtypeStart");
			MemberLookup.NativeFieldInfoPtr__prgtype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_prgtype");
			MemberLookup.NativeFieldInfoPtr__csym = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_csym");
			MemberLookup.NativeFieldInfoPtr__swtFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtFirst");
			MemberLookup.NativeFieldInfoPtr__methPropWithTypeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_methPropWithTypeList");
			MemberLookup.NativeFieldInfoPtr__swtAmbig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtAmbig");
			MemberLookup.NativeFieldInfoPtr__swtInaccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtInaccess");
			MemberLookup.NativeFieldInfoPtr__swtBad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtBad");
			MemberLookup.NativeFieldInfoPtr__swtBogus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtBogus");
			MemberLookup.NativeFieldInfoPtr__swtBadArity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_swtBadArity");
			MemberLookup.NativeFieldInfoPtr__fMulti = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, "_fMulti");
			MemberLookup.NativeMethodInfoPtr_RecordType_Private_Void_AggregateType_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663994);
			MemberLookup.NativeMethodInfoPtr_SearchSingleType_Private_Boolean_AggregateType_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663995);
			MemberLookup.NativeMethodInfoPtr_IsDynamicMember_Private_Static_Boolean_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663996);
			MemberLookup.NativeMethodInfoPtr_LookupInClass_Private_Boolean_AggregateType_byref_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663997);
			MemberLookup.NativeMethodInfoPtr_LookupInInterfaces_Private_Boolean_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663998);
			MemberLookup.NativeMethodInfoPtr_ReportBogus_Private_Static_RuntimeBinderException_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100663999);
			MemberLookup.NativeMethodInfoPtr_IsDelegateType_Private_Static_Boolean_CType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664000);
			MemberLookup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664001);
			MemberLookup.NativeMethodInfoPtr_Lookup_Public_Boolean_CType_Expr_ParentSymbol_Name_Int32_MemLookFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664002);
			MemberLookup.NativeMethodInfoPtr_FError_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664003);
			MemberLookup.NativeMethodInfoPtr_SwtFirst_Public_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664004);
			MemberLookup.NativeMethodInfoPtr_ReportErrors_Public_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemberLookup>.NativeClassPtr, 100664005);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000020F4 File Offset: 0x000002F4
		public MemberLookup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001FE94 File Offset: 0x0001E094
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0001FEC8 File Offset: 0x0001E0C8
		public unsafe CType _typeSrc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__typeSrc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__typeSrc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001FEF0 File Offset: 0x0001E0F0
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0001FF24 File Offset: 0x0001E124
		public unsafe CType _typeQual
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__typeQual);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__typeQual), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0001FF4C File Offset: 0x0001E14C
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0001FF80 File Offset: 0x0001E180
		public unsafe ParentSymbol _symWhere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__symWhere);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParentSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__symWhere), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0001FFA8 File Offset: 0x0001E1A8
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		public unsafe Name _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00020004 File Offset: 0x0001E204
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0002002C File Offset: 0x0001E22C
		public unsafe int _arity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__arity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__arity)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00020050 File Offset: 0x0001E250
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00020078 File Offset: 0x0001E278
		public unsafe MemLookFlags _flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__flags)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0002009C File Offset: 0x0001E29C
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x000200D0 File Offset: 0x0001E2D0
		public unsafe List<AggregateType> _rgtypeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__rgtypeStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AggregateType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__rgtypeStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x000200F8 File Offset: 0x0001E2F8
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0002012C File Offset: 0x0001E32C
		public unsafe List<AggregateType> _prgtype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__prgtype);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AggregateType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__prgtype), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00020154 File Offset: 0x0001E354
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0002017C File Offset: 0x0001E37C
		public unsafe int _csym
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__csym);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__csym)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x000201A0 File Offset: 0x0001E3A0
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000201D4 File Offset: 0x0001E3D4
		public unsafe SymWithType _swtFirst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtFirst);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtFirst), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000201FC File Offset: 0x0001E3FC
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00020230 File Offset: 0x0001E430
		public unsafe List<MethPropWithType> _methPropWithTypeList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__methPropWithTypeList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MethPropWithType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__methPropWithTypeList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00020258 File Offset: 0x0001E458
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0002028C File Offset: 0x0001E48C
		public unsafe SymWithType _swtAmbig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtAmbig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtAmbig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000202B4 File Offset: 0x0001E4B4
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x000202E8 File Offset: 0x0001E4E8
		public unsafe SymWithType _swtInaccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtInaccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtInaccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00020310 File Offset: 0x0001E510
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00020344 File Offset: 0x0001E544
		public unsafe SymWithType _swtBad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0002036C File Offset: 0x0001E56C
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x000203A0 File Offset: 0x0001E5A0
		public unsafe SymWithType _swtBogus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBogus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBogus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x000203C8 File Offset: 0x0001E5C8
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x000203FC File Offset: 0x0001E5FC
		public unsafe SymWithType _swtBadArity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBadArity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__swtBadArity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00020424 File Offset: 0x0001E624
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0002044C File Offset: 0x0001E64C
		public unsafe bool _fMulti
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__fMulti);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemberLookup.NativeFieldInfoPtr__fMulti)) = value;
			}
		}

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeFieldInfoPtr__typeSrc;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeFieldInfoPtr__typeQual;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeFieldInfoPtr__symWhere;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeFieldInfoPtr__arity;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeFieldInfoPtr__flags;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeFieldInfoPtr__rgtypeStart;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeFieldInfoPtr__prgtype;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeFieldInfoPtr__csym;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeFieldInfoPtr__swtFirst;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr__methPropWithTypeList;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeFieldInfoPtr__swtAmbig;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeFieldInfoPtr__swtInaccess;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeFieldInfoPtr__swtBad;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeFieldInfoPtr__swtBogus;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeFieldInfoPtr__swtBadArity;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeFieldInfoPtr__fMulti;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_RecordType_Private_Void_AggregateType_Symbol_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_SearchSingleType_Private_Boolean_AggregateType_byref_Boolean_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_IsDynamicMember_Private_Static_Boolean_Symbol_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_LookupInClass_Private_Boolean_AggregateType_byref_AggregateType_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_LookupInInterfaces_Private_Boolean_AggregateType_TypeArray_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_ReportBogus_Private_Static_RuntimeBinderException_SymWithType_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_IsDelegateType_Private_Static_Boolean_CType_AggregateType_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_Lookup_Public_Boolean_CType_Expr_ParentSymbol_Name_Int32_MemLookFlags_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_FError_Private_Boolean_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_SwtFirst_Public_SymWithType_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_ReportErrors_Public_Exception_0;
	}
}
