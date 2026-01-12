using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B8 RID: 184
	public static class TypeBind : Object
	{
		// Token: 0x06000921 RID: 2337 RVA: 0x000372D8 File Offset: 0x000354D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 974290, RefRangeEnd = 974293, XrefRangeStart = 974281, XrefRangeEnd = 974290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckConstraints(CType type, CheckConstraintsFlags flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBind.NativeMethodInfoPtr_CheckConstraints_Public_Static_Boolean_CType_CheckConstraintsFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00037344 File Offset: 0x00035544
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974298, RefRangeEnd = 974299, XrefRangeStart = 974293, XrefRangeEnd = 974298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckMethConstraints(MethWithInst mwi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mwi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBind.NativeMethodInfoPtr_CheckMethConstraints_Public_Static_Void_MethWithInst_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00037390 File Offset: 0x00035590
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974303, RefRangeEnd = 974304, XrefRangeStart = 974299, XrefRangeEnd = 974303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckConstraintsCore(Symbol symErr, TypeArray typeVars, TypeArray typeArgs, TypeArray typeArgsCls, TypeArray typeArgsMeth, CheckConstraintsFlags flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symErr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeVars);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBind.NativeMethodInfoPtr_CheckConstraintsCore_Private_Static_Boolean_Symbol_TypeArray_TypeArray_TypeArray_TypeArray_CheckConstraintsFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003745C File Offset: 0x0003565C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974307, RefRangeEnd = 974308, XrefRangeStart = 974304, XrefRangeEnd = 974307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckSingleConstraint(Symbol symErr, TypeParameterType var, CType arg, TypeArray typeArgsCls, TypeArray typeArgsMeth, CheckConstraintsFlags flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symErr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(var);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBind.NativeMethodInfoPtr_CheckSingleConstraint_Private_Static_Boolean_Symbol_TypeParameterType_CType_TypeArray_TypeArray_CheckConstraintsFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00037528 File Offset: 0x00035728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974308, XrefRangeEnd = 974310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SatisfiesBound(CType arg, CType typeBnd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeBnd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeBind.NativeMethodInfoPtr_SatisfiesBound_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00037598 File Offset: 0x00035798
		// Note: this type is marked as 'beforefieldinit'.
		static TypeBind()
		{
			Il2CppClassPointerStore<TypeBind>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeBind");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeBind>.NativeClassPtr);
			TypeBind.NativeMethodInfoPtr_CheckConstraints_Public_Static_Boolean_CType_CheckConstraintsFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBind>.NativeClassPtr, 100664578);
			TypeBind.NativeMethodInfoPtr_CheckMethConstraints_Public_Static_Void_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBind>.NativeClassPtr, 100664579);
			TypeBind.NativeMethodInfoPtr_CheckConstraintsCore_Private_Static_Boolean_Symbol_TypeArray_TypeArray_TypeArray_TypeArray_CheckConstraintsFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBind>.NativeClassPtr, 100664580);
			TypeBind.NativeMethodInfoPtr_CheckSingleConstraint_Private_Static_Boolean_Symbol_TypeParameterType_CType_TypeArray_TypeArray_CheckConstraintsFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBind>.NativeClassPtr, 100664581);
			TypeBind.NativeMethodInfoPtr_SatisfiesBound_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeBind>.NativeClassPtr, 100664582);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000020F4 File Offset: 0x000002F4
		public TypeBind(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr_CheckConstraints_Public_Static_Boolean_CType_CheckConstraintsFlags_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr_CheckMethConstraints_Public_Static_Void_MethWithInst_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr_CheckConstraintsCore_Private_Static_Boolean_Symbol_TypeArray_TypeArray_TypeArray_TypeArray_CheckConstraintsFlags_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_CheckSingleConstraint_Private_Static_Boolean_Symbol_TypeParameterType_CType_TypeArray_TypeArray_CheckConstraintsFlags_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_SatisfiesBound_Private_Static_Boolean_CType_CType_0;
	}
}
