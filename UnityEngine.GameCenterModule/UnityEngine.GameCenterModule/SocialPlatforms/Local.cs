using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.SocialPlatforms.Impl;

namespace UnityEngine.SocialPlatforms
{
	// Token: 0x02000003 RID: 3
	public class Local
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002144 File Offset: 0x00000344
		public ILocalUser localUser
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002144 File Offset: 0x00000344
		public void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002144 File Offset: 0x00000344
		public void UnityEngine.SocialPlatforms.ISocialPlatform.LoadFriends(ILocalUser user, Action<bool> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002144 File Offset: 0x00000344
		public void LoadUsers(Il2CppStringArray userIDs, Action<Il2CppReferenceArray<IUserProfile>> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002144 File Offset: 0x00000344
		public void ReportProgress(string id, double progress, Action<bool> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002144 File Offset: 0x00000344
		public void LoadAchievementDescriptions(Action<Il2CppReferenceArray<IAchievementDescription>> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002144 File Offset: 0x00000344
		public void LoadAchievements(Action<Il2CppReferenceArray<IAchievement>> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002144 File Offset: 0x00000344
		public void ReportScore(long score, string board, Action<bool> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002144 File Offset: 0x00000344
		public void LoadScores(string leaderboardID, Action<Il2CppReferenceArray<IScore>> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002144 File Offset: 0x00000344
		public void UnityEngine.SocialPlatforms.ISocialPlatform.LoadScores(ILeaderboard board, Action<bool> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002154 File Offset: 0x00000354
		public bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board)
		{
			bool flag = !this.VerifyUser();
			return !flag && board.Cast<UnityEngine.SocialPlatforms.Impl.Leaderboard>().loading;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002144 File Offset: 0x00000344
		public void SortScores(UnityEngine.SocialPlatforms.Impl.Leaderboard board)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002184 File Offset: 0x00000384
		public void SetLocalPlayerScore(UnityEngine.SocialPlatforms.Impl.Leaderboard board)
		{
			Il2CppReferenceArray<IScore> scores = board.scores;
			for (int i = 0; i < scores.Length; i++)
			{
				UnityEngine.SocialPlatforms.Impl.Score score = scores[i].Cast<UnityEngine.SocialPlatforms.Impl.Score>();
				bool flag = score.userID == this.localUser.id;
				if (flag)
				{
					board.SetLocalUserScore(score);
					break;
				}
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000021D8 File Offset: 0x000003D8
		public void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI not implemented");
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000021E6 File Offset: 0x000003E6
		public void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI not implemented");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000021F4 File Offset: 0x000003F4
		public ILeaderboard CreateLeaderboard()
		{
			return new UnityEngine.SocialPlatforms.Impl.Leaderboard();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002210 File Offset: 0x00000410
		public IAchievement CreateAchievement()
		{
			return new UnityEngine.SocialPlatforms.Impl.Achievement();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000222C File Offset: 0x0000042C
		public bool VerifyUser()
		{
			bool flag = !this.localUser.authenticated;
			bool flag2;
			if (flag)
			{
				Debug.LogError("Must authenticate first");
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002144 File Offset: 0x00000344
		public void PopulateStaticData()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002264 File Offset: 0x00000464
		public Texture2D CreateDummyTexture(int width, int height)
		{
			Texture2D texture2D = new Texture2D(width, height);
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					Color color = (((j & i) > 0) ? Color.white : Color.gray);
					texture2D.SetPixel(j, i, color);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		// Token: 0x02000004 RID: 4
		public sealed class <>c__DisplayClass10_0
		{
		}

		// Token: 0x02000005 RID: 5
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
