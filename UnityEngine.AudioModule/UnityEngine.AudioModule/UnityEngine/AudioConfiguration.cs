using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[StructLayout(2)]
	public struct AudioConfiguration
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		static AudioConfiguration()
		{
			Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr);
			AudioConfiguration.NativeFieldInfoPtr_speakerMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, "speakerMode");
			AudioConfiguration.NativeFieldInfoPtr_dspBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, "dspBufferSize");
			AudioConfiguration.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, "sampleRate");
			AudioConfiguration.NativeFieldInfoPtr_numRealVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, "numRealVoices");
			AudioConfiguration.NativeFieldInfoPtr_numVirtualVoices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, "numVirtualVoices");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E4 File Offset: 0x000002E4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AudioConfiguration>.NativeClassPtr, ref this));
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_speakerMode;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_dspBufferSize;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_numRealVoices;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_numVirtualVoices;

		// Token: 0x04000014 RID: 20
		[FieldOffset(0)]
		public AudioSpeakerMode speakerMode;

		// Token: 0x04000015 RID: 21
		[FieldOffset(4)]
		public int dspBufferSize;

		// Token: 0x04000016 RID: 22
		[FieldOffset(8)]
		public int sampleRate;

		// Token: 0x04000017 RID: 23
		[FieldOffset(12)]
		public int numRealVoices;

		// Token: 0x04000018 RID: 24
		[FieldOffset(16)]
		public int numVirtualVoices;
	}
}
