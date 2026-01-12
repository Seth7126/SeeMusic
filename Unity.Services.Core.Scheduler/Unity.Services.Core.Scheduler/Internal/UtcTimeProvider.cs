using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000009 RID: 9
	public class UtcTimeProvider : Object
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003784 File Offset: 0x00001984
		public unsafe virtual DateTime Now
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184705, XrefRangeEnd = 1184709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UtcTimeProvider.NativeMethodInfoPtr_get_Now_Public_Virtual_Final_New_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000037D4 File Offset: 0x000019D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UtcTimeProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UtcTimeProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UtcTimeProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003820 File Offset: 0x00001A20
		// Note: this type is marked as 'beforefieldinit'.
		static UtcTimeProvider()
		{
			Il2CppClassPointerStore<UtcTimeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "UtcTimeProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UtcTimeProvider>.NativeClassPtr);
			UtcTimeProvider.NativeMethodInfoPtr_get_Now_Public_Virtual_Final_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UtcTimeProvider>.NativeClassPtr, 100663327);
			UtcTimeProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UtcTimeProvider>.NativeClassPtr, 100663328);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002408 File Offset: 0x00000608
		public UtcTimeProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_get_Now_Public_Virtual_Final_New_get_DateTime_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
