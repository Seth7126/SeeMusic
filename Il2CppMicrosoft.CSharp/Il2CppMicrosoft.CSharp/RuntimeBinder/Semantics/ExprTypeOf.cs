using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B0 RID: 176
	public sealed class ExprTypeOf : ExprWithType
	{
		// Token: 0x06000875 RID: 2165 RVA: 0x00032274 File Offset: 0x00030474
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973555, RefRangeEnd = 973556, XrefRangeStart = 973552, XrefRangeEnd = 973555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprTypeOf(CType type, CType sourceType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprTypeOf.NativeMethodInfoPtr__ctor_Public_Void_CType_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x000322F0 File Offset: 0x000304F0
		public unsafe CType SourceType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprTypeOf.NativeMethodInfoPtr_get_SourceType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00032348 File Offset: 0x00030548
		public unsafe override Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973556, XrefRangeEnd = 973557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprTypeOf.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x000323A0 File Offset: 0x000305A0
		// Note: this type is marked as 'beforefieldinit'.
		static ExprTypeOf()
		{
			Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprTypeOf");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr);
			ExprTypeOf.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr, "<SourceType>k__BackingField");
			ExprTypeOf.NativeMethodInfoPtr__ctor_Public_Void_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr, 100664436);
			ExprTypeOf.NativeMethodInfoPtr_get_SourceType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr, 100664437);
			ExprTypeOf.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprTypeOf>.NativeClassPtr, 100664438);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprTypeOf(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x00032420 File Offset: 0x00030620
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x00032454 File Offset: 0x00030654
		public new unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprTypeOf.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprTypeOf.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_CType_0;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceType_Public_get_CType_0;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0;
	}
}
