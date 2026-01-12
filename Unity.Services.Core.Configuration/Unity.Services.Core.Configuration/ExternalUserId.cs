using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x02000006 RID: 6
	public class ExternalUserId : Object
	{
		// Token: 0x0600001C RID: 28 RVA: 0x000027DC File Offset: 0x000009DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExternalUserId()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExternalUserId>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExternalUserId.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002827 File Offset: 0x00000A27
		// Note: this type is marked as 'beforefieldinit'.
		static ExternalUserId()
		{
			Il2CppClassPointerStore<ExternalUserId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "ExternalUserId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExternalUserId>.NativeClassPtr);
			ExternalUserId.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExternalUserId>.NativeClassPtr, 100663311);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002140 File Offset: 0x00000340
		public ExternalUserId(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
