using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A4 RID: 164
	public class ExprWithType : Expr
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x0002FD90 File Offset: 0x0002DF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithType(ExpressionKind kind, CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprWithType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithType.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002FE08 File Offset: 0x0002E008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 973324, RefRangeEnd = 973327, XrefRangeStart = 973320, XrefRangeEnd = 973324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TypesAreEqual(Type t1, Type t2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithType.NativeMethodInfoPtr_TypesAreEqual_Protected_Static_Boolean_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0002FE78 File Offset: 0x0002E078
		// Note: this type is marked as 'beforefieldinit'.
		static ExprWithType()
		{
			Il2CppClassPointerStore<ExprWithType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprWithType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprWithType>.NativeClassPtr);
			ExprWithType.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithType>.NativeClassPtr, 100664385);
			ExprWithType.NativeMethodInfoPtr_TypesAreEqual_Protected_Static_Boolean_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithType>.NativeClassPtr, 100664386);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprWithType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_TypesAreEqual_Protected_Static_Boolean_Type_Type_0;
	}
}
