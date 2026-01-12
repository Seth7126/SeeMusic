using System;
using Il2CppInterop.Runtime;

namespace Unity.Audio
{
	// Token: 0x02000003 RID: 3
	public struct DSPSampleProviderInternal
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public unsafe static int Internal_ReadUInt8FromSampleProvider(void* provider, int format, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderDelegateField(IL2CPP.Il2CppObjectBaseToPtr(provider), format, IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000211B File Offset: 0x0000031B
		public unsafe static int Internal_ReadSInt16FromSampleProvider(void* provider, int format, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderDelegateField(IL2CPP.Il2CppObjectBaseToPtr(provider), format, IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002141 File Offset: 0x00000341
		public unsafe static int Internal_ReadFloatFromSampleProvider(void* provider, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderDelegateField(IL2CPP.Il2CppObjectBaseToPtr(provider), IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002163 File Offset: 0x00000363
		public unsafe static ushort Internal_GetChannelCount(void* provider)
		{
			return DSPSampleProviderInternal.Internal_GetChannelCountDelegateField(IL2CPP.Il2CppObjectBaseToPtr(provider));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002178 File Offset: 0x00000378
		public unsafe static uint Internal_GetSampleRate(void* provider)
		{
			return DSPSampleProviderInternal.Internal_GetSampleRateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(provider));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000218D File Offset: 0x0000038D
		public unsafe static int Internal_ReadUInt8FromSampleProviderById(uint providerId, int format, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderByIdDelegateField(providerId, format, IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021AE File Offset: 0x000003AE
		public unsafe static int Internal_ReadSInt16FromSampleProviderById(uint providerId, int format, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderByIdDelegateField(providerId, format, IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021CF File Offset: 0x000003CF
		public unsafe static int Internal_ReadFloatFromSampleProviderById(uint providerId, void* buffer, int length)
		{
			return DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderByIdDelegateField(providerId, IL2CPP.Il2CppObjectBaseToPtr(buffer), length);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021EC File Offset: 0x000003EC
		public static ushort Internal_GetChannelCountById(uint providerId)
		{
			return DSPSampleProviderInternal.Internal_GetChannelCountByIdDelegateField(providerId);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021FC File Offset: 0x000003FC
		public static uint Internal_GetSampleRateById(uint providerId)
		{
			return DSPSampleProviderInternal.Internal_GetSampleRateByIdDelegateField(providerId);
		}

		// Token: 0x04000001 RID: 1
		private static readonly DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderDelegate Internal_ReadUInt8FromSampleProviderDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadUInt8FromSampleProvider");

		// Token: 0x04000002 RID: 2
		private static readonly DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderDelegate Internal_ReadSInt16FromSampleProviderDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadSInt16FromSampleProvider");

		// Token: 0x04000003 RID: 3
		private static readonly DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderDelegate Internal_ReadFloatFromSampleProviderDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadFloatFromSampleProvider");

		// Token: 0x04000004 RID: 4
		private static readonly DSPSampleProviderInternal.Internal_GetChannelCountDelegate Internal_GetChannelCountDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_GetChannelCountDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_GetChannelCount");

		// Token: 0x04000005 RID: 5
		private static readonly DSPSampleProviderInternal.Internal_GetSampleRateDelegate Internal_GetSampleRateDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_GetSampleRateDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_GetSampleRate");

		// Token: 0x04000006 RID: 6
		private static readonly DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderByIdDelegate Internal_ReadUInt8FromSampleProviderByIdDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadUInt8FromSampleProviderByIdDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadUInt8FromSampleProviderById");

		// Token: 0x04000007 RID: 7
		private static readonly DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderByIdDelegate Internal_ReadSInt16FromSampleProviderByIdDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadSInt16FromSampleProviderByIdDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadSInt16FromSampleProviderById");

		// Token: 0x04000008 RID: 8
		private static readonly DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderByIdDelegate Internal_ReadFloatFromSampleProviderByIdDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_ReadFloatFromSampleProviderByIdDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_ReadFloatFromSampleProviderById");

		// Token: 0x04000009 RID: 9
		private static readonly DSPSampleProviderInternal.Internal_GetChannelCountByIdDelegate Internal_GetChannelCountByIdDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_GetChannelCountByIdDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_GetChannelCountById");

		// Token: 0x0400000A RID: 10
		private static readonly DSPSampleProviderInternal.Internal_GetSampleRateByIdDelegate Internal_GetSampleRateByIdDelegateField = IL2CPP.ResolveICall<DSPSampleProviderInternal.Internal_GetSampleRateByIdDelegate>("Unity.Audio.DSPSampleProviderInternal::Internal_GetSampleRateById");

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600000D RID: 13
		private delegate int Internal_ReadUInt8FromSampleProviderDelegate(IntPtr provider, int format, IntPtr buffer, int length);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600000F RID: 15
		private delegate int Internal_ReadSInt16FromSampleProviderDelegate(IntPtr provider, int format, IntPtr buffer, int length);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000011 RID: 17
		private delegate int Internal_ReadFloatFromSampleProviderDelegate(IntPtr provider, IntPtr buffer, int length);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000013 RID: 19
		private delegate ushort Internal_GetChannelCountDelegate(IntPtr provider);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000015 RID: 21
		private delegate uint Internal_GetSampleRateDelegate(IntPtr provider);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000017 RID: 23
		private delegate int Internal_ReadUInt8FromSampleProviderByIdDelegate(uint providerId, int format, IntPtr buffer, int length);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000019 RID: 25
		private delegate int Internal_ReadSInt16FromSampleProviderByIdDelegate(uint providerId, int format, IntPtr buffer, int length);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600001B RID: 27
		private delegate int Internal_ReadFloatFromSampleProviderByIdDelegate(uint providerId, IntPtr buffer, int length);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600001D RID: 29
		private delegate ushort Internal_GetChannelCountByIdDelegate(uint providerId);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600001F RID: 31
		private delegate uint Internal_GetSampleRateByIdDelegate(uint providerId);
	}
}
