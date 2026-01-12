using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AB RID: 171
	public sealed class ExprMethodInfo : ExprWithType
	{
		// Token: 0x06000848 RID: 2120 RVA: 0x000314B8 File Offset: 0x0002F6B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973431, RefRangeEnd = 973433, XrefRangeStart = 973417, XrefRangeEnd = 973431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMethodInfo(CType type, MethodSymbol method, AggregateType methodType, TypeArray methodParameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMethodInfo.NativeMethodInfoPtr__ctor_Public_Void_CType_MethodSymbol_AggregateType_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00031564 File Offset: 0x0002F764
		public unsafe MethWithInst Method
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMethodInfo.NativeMethodInfoPtr_get_Method_Public_get_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr3) : null;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000315BC File Offset: 0x0002F7BC
		public unsafe MethodInfo MethodInfo
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 973481, RefRangeEnd = 973485, XrefRangeStart = 973433, XrefRangeEnd = 973481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMethodInfo.NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00031614 File Offset: 0x0002F814
		public unsafe ConstructorInfo ConstructorInfo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 973504, RefRangeEnd = 973505, XrefRangeStart = 973485, XrefRangeEnd = 973504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMethodInfo.NativeMethodInfoPtr_get_ConstructorInfo_Public_get_ConstructorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x0003166C File Offset: 0x0002F86C
		public unsafe override Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973505, XrefRangeEnd = 973506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMethodInfo.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x000316C4 File Offset: 0x0002F8C4
		// Note: this type is marked as 'beforefieldinit'.
		static ExprMethodInfo()
		{
			Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprMethodInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr);
			ExprMethodInfo.NativeFieldInfoPtr_field_Private_MethWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, "<Method>k__BackingField");
			ExprMethodInfo.NativeMethodInfoPtr__ctor_Public_Void_CType_MethodSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, 100664417);
			ExprMethodInfo.NativeMethodInfoPtr_get_Method_Public_get_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, 100664418);
			ExprMethodInfo.NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, 100664419);
			ExprMethodInfo.NativeMethodInfoPtr_get_ConstructorInfo_Public_get_ConstructorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, 100664420);
			ExprMethodInfo.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMethodInfo>.NativeClassPtr, 100664421);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprMethodInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0003176C File Offset: 0x0002F96C
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x000317A0 File Offset: 0x0002F9A0
		public unsafe MethWithInst field_Private_MethWithInst_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMethodInfo.NativeFieldInfoPtr_field_Private_MethWithInst_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMethodInfo.NativeFieldInfoPtr_field_Private_MethWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethWithInst_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_MethodSymbol_AggregateType_TypeArray_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_get_Method_Public_get_MethWithInst_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_get_MethodInfo_Public_get_MethodInfo_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstructorInfo_Public_get_ConstructorInfo_0;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0;
	}
}
