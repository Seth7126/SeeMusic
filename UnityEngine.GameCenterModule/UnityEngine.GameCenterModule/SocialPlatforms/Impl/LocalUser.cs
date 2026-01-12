using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.SocialPlatforms.Impl
{
	// Token: 0x02000012 RID: 18
	public class LocalUser : UserProfile
	{
		// Token: 0x06000025 RID: 37 RVA: 0x000022E7 File Offset: 0x000004E7
		public void Authenticate(Action<bool> callback)
		{
			ActivePlatform.Instance.Authenticate(this, callback);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000022F7 File Offset: 0x000004F7
		public void LoadFriends(Action<bool> callback)
		{
			ActivePlatform.Instance.LoadFriends(this, callback);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002144 File Offset: 0x00000344
		public void SetFriends(Il2CppReferenceArray<IUserProfile> friends)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002144 File Offset: 0x00000344
		public void SetAuthenticated(bool value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002144 File Offset: 0x00000344
		public void SetUnderage(bool value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002144 File Offset: 0x00000344
		public Il2CppReferenceArray<IUserProfile> friends
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002144 File Offset: 0x00000344
		public bool authenticated
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002144 File Offset: 0x00000344
		public bool underage
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
