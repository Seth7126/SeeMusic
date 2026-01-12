using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200005F RID: 95
	[StructLayout(2)]
	public struct TextureFrame
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		// Note: this type is marked as 'beforefieldinit'.
		static TextureFrame()
		{
			Il2CppClassPointerStore<TextureFrame>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "TextureFrame");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr);
			TextureFrame.NativeFieldInfoPtr_texturePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "texturePointer");
			TextureFrame.NativeFieldInfoPtr_auxTexturePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "auxTexturePointer");
			TextureFrame.NativeFieldInfoPtr_timeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "timeStamp");
			TextureFrame.NativeFieldInfoPtr_frameCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "frameCounter");
			TextureFrame.NativeFieldInfoPtr_writtenFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "writtenFrameCount");
			TextureFrame.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "flags");
			TextureFrame.NativeFieldInfoPtr_internalNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, "internalNativePointer");
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x000200AC File Offset: 0x0001E2AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextureFrame>.NativeClassPtr, ref this));
		}

		// Token: 0x040005BF RID: 1471
		private static readonly IntPtr NativeFieldInfoPtr_texturePointer;

		// Token: 0x040005C0 RID: 1472
		private static readonly IntPtr NativeFieldInfoPtr_auxTexturePointer;

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeFieldInfoPtr_timeStamp;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeFieldInfoPtr_frameCounter;

		// Token: 0x040005C3 RID: 1475
		private static readonly IntPtr NativeFieldInfoPtr_writtenFrameCount;

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeFieldInfoPtr_internalNativePointer;

		// Token: 0x040005C6 RID: 1478
		[FieldOffset(0)]
		public IntPtr texturePointer;

		// Token: 0x040005C7 RID: 1479
		[FieldOffset(8)]
		public IntPtr auxTexturePointer;

		// Token: 0x040005C8 RID: 1480
		[FieldOffset(16)]
		public long timeStamp;

		// Token: 0x040005C9 RID: 1481
		[FieldOffset(24)]
		public uint frameCounter;

		// Token: 0x040005CA RID: 1482
		[FieldOffset(28)]
		public uint writtenFrameCount;

		// Token: 0x040005CB RID: 1483
		[FieldOffset(32)]
		public TextureFlags flags;

		// Token: 0x040005CC RID: 1484
		[FieldOffset(36)]
		public IntPtr internalNativePointer;
	}
}
