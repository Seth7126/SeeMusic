using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Unity.Audio
{
	// Token: 0x02000017 RID: 23
	public struct AudioMemoryManager
	{
		// Token: 0x06000032 RID: 50 RVA: 0x0000233C File Offset: 0x0000053C
		public unsafe static void* Internal_AllocateAudioMemory(int size, int alignment)
		{
			IntPtr intPtr = AudioMemoryManager.Internal_AllocateAudioMemoryDelegateField(size, alignment);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002393 File Offset: 0x00000593
		public unsafe static void Internal_FreeAudioMemory(void* memory)
		{
			AudioMemoryManager.Internal_FreeAudioMemoryDelegateField(IL2CPP.Il2CppObjectBaseToPtr(memory));
		}

		// Token: 0x04000010 RID: 16
		private static readonly AudioMemoryManager.Internal_AllocateAudioMemoryDelegate Internal_AllocateAudioMemoryDelegateField = IL2CPP.ResolveICall<AudioMemoryManager.Internal_AllocateAudioMemoryDelegate>("Unity.Audio.AudioMemoryManager::Internal_AllocateAudioMemory");

		// Token: 0x04000011 RID: 17
		private static readonly AudioMemoryManager.Internal_FreeAudioMemoryDelegate Internal_FreeAudioMemoryDelegateField = IL2CPP.ResolveICall<AudioMemoryManager.Internal_FreeAudioMemoryDelegate>("Unity.Audio.AudioMemoryManager::Internal_FreeAudioMemory");

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000036 RID: 54
		private delegate IntPtr Internal_AllocateAudioMemoryDelegate(int size, int alignment);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000038 RID: 56
		private delegate void Internal_FreeAudioMemoryDelegate(IntPtr memory);
	}
}
