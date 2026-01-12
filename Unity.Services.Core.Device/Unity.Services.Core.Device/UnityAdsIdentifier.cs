using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Device
{
	// Token: 0x02000004 RID: 4
	public class UnityAdsIdentifier : Object
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000024E8 File Offset: 0x000006E8
		public unsafe virtual string UserId
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAdsIdentifier.NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAdsIdentifier.NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002544 File Offset: 0x00000744
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityAdsIdentifier()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityAdsIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002590 File Offset: 0x00000790
		// Note: this type is marked as 'beforefieldinit'.
		static UnityAdsIdentifier()
		{
			Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Device.dll", "Unity.Services.Core.Device", "UnityAdsIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr);
			UnityAdsIdentifier.NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr, 100663304);
			UnityAdsIdentifier.NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr, 100663305);
			UnityAdsIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityAdsIdentifier>.NativeClassPtr, 100663306);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002274 File Offset: 0x00000474
		public UnityAdsIdentifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_UserId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_set_UserId_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
