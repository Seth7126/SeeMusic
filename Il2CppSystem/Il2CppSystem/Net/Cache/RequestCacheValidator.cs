using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000243 RID: 579
	public class RequestCacheValidator : Object
	{
		// Token: 0x060022EC RID: 8940 RVA: 0x000AD6E8 File Offset: 0x000AB8E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 602309, RefRangeEnd = 602311, XrefRangeStart = 602294, XrefRangeEnd = 602309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateValidator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheValidator.NativeMethodInfoPtr_CreateValidator_Public_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000AD73E File Offset: 0x000AB93E
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCacheValidator()
		{
			Il2CppClassPointerStore<RequestCacheValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCacheValidator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCacheValidator>.NativeClassPtr);
			RequestCacheValidator.NativeMethodInfoPtr_CreateValidator_Public_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheValidator>.NativeClassPtr, 100667420);
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCacheValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001B30 RID: 6960
		private static readonly IntPtr NativeMethodInfoPtr_CreateValidator_Public_Object_0;
	}
}
