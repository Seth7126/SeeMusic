using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x020007A6 RID: 1958
	[StructLayout(2)]
	public struct MonoIOStat
	{
		// Token: 0x0600622D RID: 25133 RVA: 0x00216F4C File Offset: 0x0021514C
		// Note: this type is marked as 'beforefieldinit'.
		static MonoIOStat()
		{
			Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "MonoIOStat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr);
			MonoIOStat.NativeFieldInfoPtr_fileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, "fileAttributes");
			MonoIOStat.NativeFieldInfoPtr_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, "Length");
			MonoIOStat.NativeFieldInfoPtr_CreationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, "CreationTime");
			MonoIOStat.NativeFieldInfoPtr_LastAccessTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, "LastAccessTime");
			MonoIOStat.NativeFieldInfoPtr_LastWriteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, "LastWriteTime");
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x00216FE0 File Offset: 0x002151E0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MonoIOStat>.NativeClassPtr, ref this));
		}

		// Token: 0x0400519D RID: 20893
		private static readonly IntPtr NativeFieldInfoPtr_fileAttributes;

		// Token: 0x0400519E RID: 20894
		private static readonly IntPtr NativeFieldInfoPtr_Length;

		// Token: 0x0400519F RID: 20895
		private static readonly IntPtr NativeFieldInfoPtr_CreationTime;

		// Token: 0x040051A0 RID: 20896
		private static readonly IntPtr NativeFieldInfoPtr_LastAccessTime;

		// Token: 0x040051A1 RID: 20897
		private static readonly IntPtr NativeFieldInfoPtr_LastWriteTime;

		// Token: 0x040051A2 RID: 20898
		[FieldOffset(0)]
		public FileAttributes fileAttributes;

		// Token: 0x040051A3 RID: 20899
		[FieldOffset(8)]
		public long Length;

		// Token: 0x040051A4 RID: 20900
		[FieldOffset(16)]
		public long CreationTime;

		// Token: 0x040051A5 RID: 20901
		[FieldOffset(24)]
		public long LastAccessTime;

		// Token: 0x040051A6 RID: 20902
		[FieldOffset(32)]
		public long LastWriteTime;
	}
}
