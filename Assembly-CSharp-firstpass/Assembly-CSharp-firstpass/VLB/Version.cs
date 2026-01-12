using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VLB
{
	// Token: 0x02000030 RID: 48
	public static class Version : Object
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0000B05E File Offset: 0x0000925E
		// Note: this type is marked as 'beforefieldinit'.
		static Version()
		{
			Il2CppClassPointerStore<Version>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "Version");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Version>.NativeClassPtr);
			Version.NativeFieldInfoPtr_Current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Version>.NativeClassPtr, "Current");
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000027A0 File Offset: 0x000009A0
		public Version(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000B098 File Offset: 0x00009298
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000B0B6 File Offset: 0x000092B6
		public unsafe static int Current
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Version.NativeFieldInfoPtr_Current, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Version.NativeFieldInfoPtr_Current, (void*)(&value));
			}
		}

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_Current;
	}
}
