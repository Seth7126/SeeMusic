using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000033 RID: 51
	public class PackageInitializationInfo : Object
	{
		// Token: 0x060000FD RID: 253 RVA: 0x00006624 File Offset: 0x00004824
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PackageInitializationInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PackageInitializationInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006670 File Offset: 0x00004870
		// Note: this type is marked as 'beforefieldinit'.
		static PackageInitializationInfo()
		{
			Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "PackageInitializationInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr);
			PackageInitializationInfo.NativeFieldInfoPtr_PackageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr, "PackageType");
			PackageInitializationInfo.NativeFieldInfoPtr_InitializationTimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr, "InitializationTimeInSeconds");
			PackageInitializationInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PackageInitializationInfo>.NativeClassPtr, 100663389);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002E68 File Offset: 0x00001068
		public PackageInitializationInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000066DC File Offset: 0x000048DC
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00006710 File Offset: 0x00004910
		public unsafe Type PackageType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageInitializationInfo.NativeFieldInfoPtr_PackageType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageInitializationInfo.NativeFieldInfoPtr_PackageType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00006738 File Offset: 0x00004938
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00006760 File Offset: 0x00004960
		public unsafe double InitializationTimeInSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageInitializationInfo.NativeFieldInfoPtr_InitializationTimeInSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PackageInitializationInfo.NativeFieldInfoPtr_InitializationTimeInSeconds)) = value;
			}
		}

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_PackageType;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_InitializationTimeInSeconds;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
