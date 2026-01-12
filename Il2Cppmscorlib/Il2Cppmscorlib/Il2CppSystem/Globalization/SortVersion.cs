using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000671 RID: 1649
	[Serializable]
	public sealed class SortVersion : Object
	{
		// Token: 0x06004DF0 RID: 19952 RVA: 0x001A7198 File Offset: 0x001A5398
		// Note: this type is marked as 'beforefieldinit'.
		static SortVersion()
		{
			Il2CppClassPointerStore<SortVersion>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "SortVersion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortVersion>.NativeClassPtr);
			SortVersion.NativeFieldInfoPtr_m_NlsVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortVersion>.NativeClassPtr, "m_NlsVersion");
			SortVersion.NativeFieldInfoPtr_m_SortId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortVersion>.NativeClassPtr, "m_SortId");
		}

		// Token: 0x06004DF1 RID: 19953 RVA: 0x0000215C File Offset: 0x0000035C
		public SortVersion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06004DF2 RID: 19954 RVA: 0x001A71F0 File Offset: 0x001A53F0
		// (set) Token: 0x06004DF3 RID: 19955 RVA: 0x001A7218 File Offset: 0x001A5418
		public unsafe int m_NlsVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortVersion.NativeFieldInfoPtr_m_NlsVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortVersion.NativeFieldInfoPtr_m_NlsVersion)) = value;
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06004DF4 RID: 19956 RVA: 0x001A723C File Offset: 0x001A543C
		// (set) Token: 0x06004DF5 RID: 19957 RVA: 0x001A7264 File Offset: 0x001A5464
		public unsafe Guid m_SortId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortVersion.NativeFieldInfoPtr_m_SortId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortVersion.NativeFieldInfoPtr_m_SortId)) = value;
			}
		}

		// Token: 0x04004244 RID: 16964
		private static readonly IntPtr NativeFieldInfoPtr_m_NlsVersion;

		// Token: 0x04004245 RID: 16965
		private static readonly IntPtr NativeFieldInfoPtr_m_SortId;
	}
}
