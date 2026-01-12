using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000031 RID: 49
	[StructLayout(2)]
	public struct WordInfo
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x00015118 File Offset: 0x00013318
		// Note: this type is marked as 'beforefieldinit'.
		static WordInfo()
		{
			Il2CppClassPointerStore<WordInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "WordInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WordInfo>.NativeClassPtr);
			WordInfo.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordInfo>.NativeClassPtr, "firstCharacterIndex");
			WordInfo.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordInfo>.NativeClassPtr, "lastCharacterIndex");
			WordInfo.NativeFieldInfoPtr_characterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordInfo>.NativeClassPtr, "characterCount");
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00015184 File Offset: 0x00013384
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_characterCount;

		// Token: 0x0400034F RID: 847
		[FieldOffset(0)]
		public int firstCharacterIndex;

		// Token: 0x04000350 RID: 848
		[FieldOffset(4)]
		public int lastCharacterIndex;

		// Token: 0x04000351 RID: 849
		[FieldOffset(8)]
		public int characterCount;
	}
}
