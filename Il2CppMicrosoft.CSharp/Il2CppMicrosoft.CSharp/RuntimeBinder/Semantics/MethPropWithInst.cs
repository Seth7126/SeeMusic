using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000D8 RID: 216
	public class MethPropWithInst : MethPropWithType
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00040368 File Offset: 0x0003E568
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x000403C0 File Offset: 0x0003E5C0
		public unsafe TypeArray TypeArgs
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr_set_TypeArgs_Private_set_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0004041C File Offset: 0x0003E61C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 975808, RefRangeEnd = 975820, XrefRangeStart = 975804, XrefRangeEnd = 975808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithInst()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00040468 File Offset: 0x0003E668
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975824, RefRangeEnd = 975828, XrefRangeStart = 975820, XrefRangeEnd = 975824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithInst(MethodOrPropertySymbol mps, AggregateType ats)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x000404E4 File Offset: 0x0003E6E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975832, RefRangeEnd = 975836, XrefRangeStart = 975828, XrefRangeEnd = 975832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethPropWithInst(MethodOrPropertySymbol mps, AggregateType ats, TypeArray typeArgs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00040578 File Offset: 0x0003E778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975836, XrefRangeEnd = 975839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MethPropWithInst.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000405C8 File Offset: 0x0003E7C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975842, RefRangeEnd = 975845, XrefRangeStart = 975839, XrefRangeEnd = 975842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(MethodOrPropertySymbol mps, AggregateType ats, TypeArray typeArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ats);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethPropWithInst.NativeMethodInfoPtr_Set_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00040654 File Offset: 0x0003E854
		// Note: this type is marked as 'beforefieldinit'.
		static MethPropWithInst()
		{
			Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "MethPropWithInst");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr);
			MethPropWithInst.NativeFieldInfoPtr_field_Private_TypeArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, "<TypeArgs>k__BackingField");
			MethPropWithInst.NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664832);
			MethPropWithInst.NativeMethodInfoPtr_set_TypeArgs_Private_set_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664833);
			MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664834);
			MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664835);
			MethPropWithInst.NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664836);
			MethPropWithInst.NativeMethodInfoPtr_Clear_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664837);
			MethPropWithInst.NativeMethodInfoPtr_Set_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethPropWithInst>.NativeClassPtr, 100664838);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x000400BC File Offset: 0x0003E2BC
		public MethPropWithInst(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00040724 File Offset: 0x0003E924
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x00040758 File Offset: 0x0003E958
		public unsafe TypeArray field_Private_TypeArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInst.NativeFieldInfoPtr_field_Private_TypeArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethPropWithInst.NativeFieldInfoPtr_field_Private_TypeArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeArray_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeArgs_Private_set_Void_TypeArray_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Virtual_Void_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Void_MethodOrPropertySymbol_AggregateType_TypeArray_0;
	}
}
