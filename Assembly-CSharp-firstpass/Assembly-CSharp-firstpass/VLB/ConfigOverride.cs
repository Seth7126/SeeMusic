using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace VLB
{
	// Token: 0x0200000B RID: 11
	public class ConfigOverride : Config
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00005B40 File Offset: 0x00003D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfigOverride()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfigOverride>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfigOverride.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005B8C File Offset: 0x00003D8C
		// Note: this type is marked as 'beforefieldinit'.
		static ConfigOverride()
		{
			Il2CppClassPointerStore<ConfigOverride>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "ConfigOverride");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfigOverride>.NativeClassPtr);
			ConfigOverride.NativeFieldInfoPtr_kAssetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfigOverride>.NativeClassPtr, "kAssetName");
			ConfigOverride.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfigOverride>.NativeClassPtr, 100663395);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005BE4 File Offset: 0x00003DE4
		public ConfigOverride(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005BF0 File Offset: 0x00003DF0
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00005C10 File Offset: 0x00003E10
		public new unsafe static string kAssetName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConfigOverride.NativeFieldInfoPtr_kAssetName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConfigOverride.NativeFieldInfoPtr_kAssetName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_kAssetName;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
