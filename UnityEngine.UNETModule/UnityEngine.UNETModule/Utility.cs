using System;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking
{
	// Token: 0x02000089 RID: 137
	public class Utility
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00003920 File Offset: 0x00001B20
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00003908 File Offset: 0x00001B08
		public static bool useRandomSourceID
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00003934 File Offset: 0x00001B34
		public static UnityEngine.Networking.Types.SourceID GetSourceID()
		{
			return (UnityEngine.Networking.Types.SourceID)((long)SystemInfo.deviceUniqueIdentifier.GetHashCode());
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00003908 File Offset: 0x00001B08
		public static void SetAppID(UnityEngine.Networking.Types.AppID newAppID)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00003954 File Offset: 0x00001B54
		public static UnityEngine.Networking.Types.AppID GetAppID()
		{
			return UnityEngine.Networking.Types.AppID.Invalid;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		public static void SetAccessTokenForNetwork(UnityEngine.Networking.Types.NetworkID netId, UnityEngine.Networking.Types.NetworkAccessToken accessToken)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		public static UnityEngine.Networking.Types.NetworkAccessToken GetAccessTokenForNetwork(UnityEngine.Networking.Types.NetworkID netId)
		{
			throw new NotSupportedException("Method unstripping failed");
		}
	}
}
