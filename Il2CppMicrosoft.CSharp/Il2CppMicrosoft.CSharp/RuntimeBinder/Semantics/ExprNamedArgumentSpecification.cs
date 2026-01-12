using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AC RID: 172
	public sealed class ExprNamedArgumentSpecification : Expr
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x000317C8 File Offset: 0x0002F9C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973511, RefRangeEnd = 973512, XrefRangeStart = 973506, XrefRangeEnd = 973511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprNamedArgumentSpecification(Name name, Expr value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprNamedArgumentSpecification.NativeMethodInfoPtr__ctor_Public_Void_Name_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00031844 File Offset: 0x0002FA44
		public unsafe Name Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprNamedArgumentSpecification.NativeMethodInfoPtr_get_Name_Public_get_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0003189C File Offset: 0x0002FA9C
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x000318F4 File Offset: 0x0002FAF4
		public unsafe Expr Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprNamedArgumentSpecification.NativeMethodInfoPtr_get_Value_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprNamedArgumentSpecification.NativeMethodInfoPtr_set_Value_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00031950 File Offset: 0x0002FB50
		// Note: this type is marked as 'beforefieldinit'.
		static ExprNamedArgumentSpecification()
		{
			Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprNamedArgumentSpecification");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr);
			ExprNamedArgumentSpecification.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, "_value");
			ExprNamedArgumentSpecification.NativeFieldInfoPtr_field_Private_Name_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, "<Name>k__BackingField");
			ExprNamedArgumentSpecification.NativeMethodInfoPtr__ctor_Public_Void_Name_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, 100664422);
			ExprNamedArgumentSpecification.NativeMethodInfoPtr_get_Name_Public_get_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, 100664423);
			ExprNamedArgumentSpecification.NativeMethodInfoPtr_get_Value_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, 100664424);
			ExprNamedArgumentSpecification.NativeMethodInfoPtr_set_Value_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprNamedArgumentSpecification>.NativeClassPtr, 100664425);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprNamedArgumentSpecification(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x000319F8 File Offset: 0x0002FBF8
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00031A2C File Offset: 0x0002FC2C
		public unsafe Expr _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprNamedArgumentSpecification.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprNamedArgumentSpecification.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00031A54 File Offset: 0x0002FC54
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00031A88 File Offset: 0x0002FC88
		public unsafe Name field_Private_Name_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprNamedArgumentSpecification.NativeFieldInfoPtr_field_Private_Name_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprNamedArgumentSpecification.NativeFieldInfoPtr_field_Private_Name_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Name_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Name_Expr_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_Name_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Expr_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_Expr_0;
	}
}
