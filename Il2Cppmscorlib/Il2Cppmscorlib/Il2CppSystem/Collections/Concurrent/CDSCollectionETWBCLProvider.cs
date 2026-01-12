using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Diagnostics.Tracing;

namespace Il2CppSystem.Collections.Concurrent
{
	// Token: 0x020006F3 RID: 1779
	public sealed class CDSCollectionETWBCLProvider : EventSource
	{
		// Token: 0x06005728 RID: 22312 RVA: 0x001D68EC File Offset: 0x001D4AEC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1356170, RefRangeEnd = 1356174, XrefRangeStart = 1356170, XrefRangeEnd = 1356174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CDSCollectionETWBCLProvider()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CDSCollectionETWBCLProvider.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005729 RID: 22313 RVA: 0x001D6938 File Offset: 0x001D4B38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numOfBuckets;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CDSCollectionETWBCLProvider.NativeMethodInfoPtr_ConcurrentDictionary_AcquiringAllLocks_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600572A RID: 22314 RVA: 0x001D698C File Offset: 0x001D4B8C
		// Note: this type is marked as 'beforefieldinit'.
		static CDSCollectionETWBCLProvider()
		{
			Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Concurrent", "CDSCollectionETWBCLProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr);
			CDSCollectionETWBCLProvider.NativeFieldInfoPtr_Log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr, "Log");
			CDSCollectionETWBCLProvider.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr, 100674913);
			CDSCollectionETWBCLProvider.NativeMethodInfoPtr_ConcurrentDictionary_AcquiringAllLocks_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CDSCollectionETWBCLProvider>.NativeClassPtr, 100674914);
		}

		// Token: 0x0600572B RID: 22315 RVA: 0x000CAE78 File Offset: 0x000C9078
		public CDSCollectionETWBCLProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x0600572C RID: 22316 RVA: 0x001D69F8 File Offset: 0x001D4BF8
		// (set) Token: 0x0600572D RID: 22317 RVA: 0x001D6A23 File Offset: 0x001D4C23
		public unsafe static CDSCollectionETWBCLProvider Log
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CDSCollectionETWBCLProvider.NativeFieldInfoPtr_Log, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CDSCollectionETWBCLProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CDSCollectionETWBCLProvider.NativeFieldInfoPtr_Log, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400495A RID: 18778
		private static readonly IntPtr NativeFieldInfoPtr_Log;

		// Token: 0x0400495B RID: 18779
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400495C RID: 18780
		private static readonly IntPtr NativeMethodInfoPtr_ConcurrentDictionary_AcquiringAllLocks_Public_Void_Int32_0;
	}
}
