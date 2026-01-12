using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B6 RID: 182
	public sealed class ExprZeroInit : ExprWithType
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x000371C4 File Offset: 0x000353C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974278, RefRangeEnd = 974279, XrefRangeStart = 974276, XrefRangeEnd = 974278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprZeroInit(CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprZeroInit>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprZeroInit.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x00037228 File Offset: 0x00035428
		public unsafe override Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974279, XrefRangeEnd = 974281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprZeroInit.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00037280 File Offset: 0x00035480
		// Note: this type is marked as 'beforefieldinit'.
		static ExprZeroInit()
		{
			Il2CppClassPointerStore<ExprZeroInit>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprZeroInit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprZeroInit>.NativeClassPtr);
			ExprZeroInit.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprZeroInit>.NativeClassPtr, 100664576);
			ExprZeroInit.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprZeroInit>.NativeClassPtr, 100664577);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprZeroInit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0;
	}
}
