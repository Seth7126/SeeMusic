using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.Settings
{
	// Token: 0x02000054 RID: 84
	public class SettingsManager : Attribute
	{
		// Token: 0x06000366 RID: 870 RVA: 0x0000FE68 File Offset: 0x0000E068
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SettingsManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingsManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingsManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000FEB3 File Offset: 0x0000E0B3
		// Note: this type is marked as 'beforefieldinit'.
		static SettingsManager()
		{
			Il2CppClassPointerStore<SettingsManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Settings", "SettingsManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingsManager>.NativeClassPtr);
			SettingsManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingsManager>.NativeClassPtr, 100663622);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		public SettingsManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
