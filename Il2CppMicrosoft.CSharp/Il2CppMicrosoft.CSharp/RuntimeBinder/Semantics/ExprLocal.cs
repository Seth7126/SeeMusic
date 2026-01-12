using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A9 RID: 169
	public sealed class ExprLocal : Expr
	{
		// Token: 0x06000828 RID: 2088 RVA: 0x00030B44 File Offset: 0x0002ED44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973399, RefRangeEnd = 973400, XrefRangeStart = 973395, XrefRangeEnd = 973399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprLocal(LocalVariableSymbol local)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprLocal>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(local);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprLocal.NativeMethodInfoPtr__ctor_Public_Void_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00030BA8 File Offset: 0x0002EDA8
		public unsafe LocalVariableSymbol Local
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprLocal.NativeMethodInfoPtr_get_Local_Public_get_LocalVariableSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalVariableSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00030C00 File Offset: 0x0002EE00
		// Note: this type is marked as 'beforefieldinit'.
		static ExprLocal()
		{
			Il2CppClassPointerStore<ExprLocal>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprLocal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprLocal>.NativeClassPtr);
			ExprLocal.NativeFieldInfoPtr_field_Private_LocalVariableSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprLocal>.NativeClassPtr, "<Local>k__BackingField");
			ExprLocal.NativeMethodInfoPtr__ctor_Public_Void_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprLocal>.NativeClassPtr, 100664405);
			ExprLocal.NativeMethodInfoPtr_get_Local_Public_get_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprLocal>.NativeClassPtr, 100664406);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprLocal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x00030C6C File Offset: 0x0002EE6C
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x00030CA0 File Offset: 0x0002EEA0
		public unsafe LocalVariableSymbol field_Private_LocalVariableSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprLocal.NativeFieldInfoPtr_field_Private_LocalVariableSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalVariableSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprLocal.NativeFieldInfoPtr_field_Private_LocalVariableSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LocalVariableSymbol_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LocalVariableSymbol_0;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_get_Local_Public_get_LocalVariableSymbol_0;
	}
}
