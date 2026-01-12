using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AD RID: 173
	public sealed class ExprProperty : ExprWithArgs
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00031AB0 File Offset: 0x0002FCB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973519, RefRangeEnd = 973520, XrefRangeStart = 973512, XrefRangeEnd = 973519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprProperty(CType type, Expr pOptionalObjectThrough, Expr pOptionalArguments, ExprMemberGroup pMemberGroup, PropWithType pwtSlot, MethWithType mwtSet)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOptionalObjectThrough);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pOptionalArguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pMemberGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pwtSlot);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mwtSet);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprProperty.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00031B8C File Offset: 0x0002FD8C
		public unsafe Expr OptionalObjectThrough
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprProperty.NativeMethodInfoPtr_get_OptionalObjectThrough_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00031BE4 File Offset: 0x0002FDE4
		public unsafe PropWithType PropWithTypeSlot
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprProperty.NativeMethodInfoPtr_get_PropWithTypeSlot_Public_get_PropWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropWithType>(intPtr3) : null;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00031C3C File Offset: 0x0002FE3C
		public unsafe MethWithType MethWithTypeSet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprProperty.NativeMethodInfoPtr_get_MethWithTypeSet_Public_get_MethWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethWithType>(intPtr3) : null;
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00031C94 File Offset: 0x0002FE94
		[CallerCount(0)]
		public unsafe override SymWithType GetSymWithType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprProperty.NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00031CEC File Offset: 0x0002FEEC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprProperty()
		{
			Il2CppClassPointerStore<ExprProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr);
			ExprProperty.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, "<OptionalObjectThrough>k__BackingField");
			ExprProperty.NativeFieldInfoPtr_field_Private_PropWithType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, "<PropWithTypeSlot>k__BackingField");
			ExprProperty.NativeFieldInfoPtr_field_Private_MethWithType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, "<MethWithTypeSet>k__BackingField");
			ExprProperty.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, 100664426);
			ExprProperty.NativeMethodInfoPtr_get_OptionalObjectThrough_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, 100664427);
			ExprProperty.NativeMethodInfoPtr_get_PropWithTypeSlot_Public_get_PropWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, 100664428);
			ExprProperty.NativeMethodInfoPtr_get_MethWithTypeSet_Public_get_MethWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, 100664429);
			ExprProperty.NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprProperty>.NativeClassPtr, 100664430);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0002D838 File Offset: 0x0002BA38
		public ExprProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00031DBC File Offset: 0x0002FFBC
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x00031DF0 File Offset: 0x0002FFF0
		public new unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00031E18 File Offset: 0x00030018
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00031E4C File Offset: 0x0003004C
		public unsafe PropWithType field_Private_PropWithType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_PropWithType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_PropWithType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00031E74 File Offset: 0x00030074
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00031EA8 File Offset: 0x000300A8
		public unsafe MethWithType field_Private_MethWithType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_MethWithType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprProperty.NativeFieldInfoPtr_field_Private_MethWithType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropWithType_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethWithType_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalObjectThrough_Public_get_Expr_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_get_PropWithTypeSlot_Public_get_PropWithType_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_get_MethWithTypeSet_Public_get_MethWithType_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0;
	}
}
