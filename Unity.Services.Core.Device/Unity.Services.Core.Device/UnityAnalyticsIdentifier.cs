using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Device
{
	// Token: 0x02000005 RID: 5
	public class UnityAnalyticsIdentifier : Object
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002648 File Offset: 0x00000848
		public unsafe virtual string UserId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186120, XrefRangeEnd = 1186123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAnalyticsIdentifier.NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186123, XrefRangeEnd = 1186128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAnalyticsIdentifier.NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026A4 File Offset: 0x000008A4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityAnalyticsIdentifier()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAnalyticsIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000026F0 File Offset: 0x000008F0
		// Note: this type is marked as 'beforefieldinit'.
		static UnityAnalyticsIdentifier()
		{
			Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Device.dll", "Unity.Services.Core.Device", "UnityAnalyticsIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr);
			UnityAnalyticsIdentifier.NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr, 100663307);
			UnityAnalyticsIdentifier.NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr, 100663308);
			UnityAnalyticsIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAnalyticsIdentifier>.NativeClassPtr, 100663309);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002274 File Offset: 0x00000474
		public UnityAnalyticsIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
