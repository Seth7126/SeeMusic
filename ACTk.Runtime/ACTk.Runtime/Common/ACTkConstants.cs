using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Common
{
	// Token: 0x0200004F RID: 79
	public static class ACTkConstants : Object
	{
		// Token: 0x060006B3 RID: 1715 RVA: 0x000255C8 File Offset: 0x000237C8
		// Note: this type is marked as 'beforefieldinit'.
		static ACTkConstants()
		{
			Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Common", "ACTkConstants");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr);
			ACTkConstants.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr, "Version");
			ACTkConstants.NativeFieldInfoPtr_LogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr, "LogPrefix");
			ACTkConstants.NativeFieldInfoPtr_DocsRootUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr, "DocsRootUrl");
			ACTkConstants.NativeFieldInfoPtr_StringKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ACTkConstants>.NativeClassPtr, "StringKey");
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0000222C File Offset: 0x0000042C
		public ACTkConstants(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00025648 File Offset: 0x00023848
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00025668 File Offset: 0x00023868
		public unsafe static string Version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ACTkConstants.NativeFieldInfoPtr_Version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ACTkConstants.NativeFieldInfoPtr_Version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00025680 File Offset: 0x00023880
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x000256A0 File Offset: 0x000238A0
		public unsafe static string LogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ACTkConstants.NativeFieldInfoPtr_LogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ACTkConstants.NativeFieldInfoPtr_LogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000256B8 File Offset: 0x000238B8
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x000256D8 File Offset: 0x000238D8
		public unsafe static string DocsRootUrl
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ACTkConstants.NativeFieldInfoPtr_DocsRootUrl, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ACTkConstants.NativeFieldInfoPtr_DocsRootUrl, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x000256F0 File Offset: 0x000238F0
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0002571B File Offset: 0x0002391B
		public unsafe static Il2CppStructArray<char> StringKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ACTkConstants.NativeFieldInfoPtr_StringKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ACTkConstants.NativeFieldInfoPtr_StringKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeFieldInfoPtr_LogPrefix;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeFieldInfoPtr_DocsRootUrl;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeFieldInfoPtr_StringKey;
	}
}
