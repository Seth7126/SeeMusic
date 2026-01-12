using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200009C RID: 156
	public sealed class ExprClass : ExprWithType
	{
		// Token: 0x06000791 RID: 1937 RVA: 0x0002DCE0 File Offset: 0x0002BEE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973158, RefRangeEnd = 973159, XrefRangeStart = 973156, XrefRangeEnd = 973158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprClass(CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprClass>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprClass.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0002DD42 File Offset: 0x0002BF42
		// Note: this type is marked as 'beforefieldinit'.
		static ExprClass()
		{
			Il2CppClassPointerStore<ExprClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprClass>.NativeClassPtr);
			ExprClass.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprClass>.NativeClassPtr, 100664334);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;
	}
}
