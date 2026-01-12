using System;
using Il2CppSystem;

namespace UnityEngine.Windows
{
	// Token: 0x02000C35 RID: 3125
	public static class Input
	{
		// Token: 0x06003C3A RID: 15418 RVA: 0x000B4D32 File Offset: 0x000B2F32
		public unsafe static void ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize)
		{
			Input.ForwardRawInput((uint*)(void*)rawInputHeaderIndices, (uint*)(void*)rawInputDataIndices, indicesCount, (byte*)(void*)rawInputData, rawInputDataSize);
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x000B4D52 File Offset: 0x000B2F52
		public unsafe static void ForwardRawInput(uint* rawInputHeaderIndices, uint* rawInputDataIndices, uint indicesCount, byte* rawInputData, uint rawInputDataSize)
		{
			throw new NotSupportedException();
		}
	}
}
