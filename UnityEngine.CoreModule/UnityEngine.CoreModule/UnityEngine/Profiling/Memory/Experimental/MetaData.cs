using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Profiling.Memory.Experimental
{
	// Token: 0x020006B9 RID: 1721
	public class MetaData : Object
	{
		// Token: 0x060023E7 RID: 9191 RVA: 0x000726A0 File Offset: 0x000708A0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000726EC File Offset: 0x000708EC
		// Note: this type is marked as 'beforefieldinit'.
		static MetaData()
		{
			Il2CppClassPointerStore<MetaData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling.Memory.Experimental", "MetaData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaData>.NativeClassPtr);
			MetaData.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaData>.NativeClassPtr, "content");
			MetaData.NativeFieldInfoPtr_platform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaData>.NativeClassPtr, "platform");
			MetaData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaData>.NativeClassPtr, 100665983);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000039F2 File Offset: 0x00001BF2
		public MetaData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x00072758 File Offset: 0x00070958
		// (set) Token: 0x060023EB RID: 9195 RVA: 0x00072781 File Offset: 0x00070981
		public unsafe string content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaData.NativeFieldInfoPtr_content);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaData.NativeFieldInfoPtr_content), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x000727A8 File Offset: 0x000709A8
		// (set) Token: 0x060023ED RID: 9197 RVA: 0x000727D1 File Offset: 0x000709D1
		public unsafe string platform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaData.NativeFieldInfoPtr_platform);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaData.NativeFieldInfoPtr_platform), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400160C RID: 5644
		private static readonly IntPtr NativeFieldInfoPtr_content;

		// Token: 0x0400160D RID: 5645
		private static readonly IntPtr NativeFieldInfoPtr_platform;

		// Token: 0x0400160E RID: 5646
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
