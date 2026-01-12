using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.SocialPlatforms.Impl
{
	// Token: 0x02000017 RID: 23
	public class Leaderboard
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002144 File Offset: 0x00000344
		public void SetUserFilter(Il2CppStringArray userIDs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002144 File Offset: 0x00000344
		public override string ToString()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000024DA File Offset: 0x000006DA
		public void LoadScores(Action<bool> callback)
		{
			ActivePlatform.Instance.LoadScores(this, callback);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000024EC File Offset: 0x000006EC
		public bool loading
		{
			get
			{
				return ActivePlatform.Instance.GetLoading(this);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002144 File Offset: 0x00000344
		public void SetLocalUserScore(IScore score)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002144 File Offset: 0x00000344
		public void SetMaxRange(uint maxRange)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002144 File Offset: 0x00000344
		public void SetScores(Il2CppReferenceArray<IScore> scores)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002144 File Offset: 0x00000344
		public void SetTitle(string title)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002144 File Offset: 0x00000344
		public Il2CppStringArray GetUserFilter()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00002144 File Offset: 0x00000344
		public string id
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002144 File Offset: 0x00000344
		public UserScope userScope
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00002144 File Offset: 0x00000344
		public Range range
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002144 File Offset: 0x00000344
		public TimeScope timeScope
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002144 File Offset: 0x00000344
		public IScore localUserScore
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002144 File Offset: 0x00000344
		public uint maxRange
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002144 File Offset: 0x00000344
		public Il2CppReferenceArray<IScore> scores
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002144 File Offset: 0x00000344
		public string title
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
