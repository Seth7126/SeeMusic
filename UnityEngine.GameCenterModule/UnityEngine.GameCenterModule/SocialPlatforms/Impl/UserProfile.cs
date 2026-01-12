using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.SocialPlatforms.Impl
{
	// Token: 0x02000013 RID: 19
	public class UserProfile
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002308 File Offset: 0x00000508
		public override string ToString()
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(7L);
			il2CppReferenceArray[0] = this.id;
			il2CppReferenceArray[1] = " - ";
			il2CppReferenceArray[2] = this.userName;
			il2CppReferenceArray[3] = " - ";
			il2CppReferenceArray[4] = this.isFriend.ToString();
			il2CppReferenceArray[5] = " - ";
			il2CppReferenceArray[6] = this.state.ToString();
			return string.Concat(il2CppReferenceArray);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002144 File Offset: 0x00000344
		public void SetUserName(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002144 File Offset: 0x00000344
		public void SetUserID(string id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002144 File Offset: 0x00000344
		public void SetLegacyUserID(string id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002144 File Offset: 0x00000344
		public void SetUserGameID(string id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002144 File Offset: 0x00000344
		public void SetImage(Texture2D image)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002144 File Offset: 0x00000344
		public void SetIsFriend(bool value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002144 File Offset: 0x00000344
		public void SetState(UserState state)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002144 File Offset: 0x00000344
		public string userName
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002144 File Offset: 0x00000344
		public string id
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002378 File Offset: 0x00000578
		public string legacyId
		{
			get
			{
				throw new NotSupportedException("legacyId returns playerID from GKPlayer, which became obsolete in iOS 12.4 . id returns playerID for devices running versions before iOS 12.4, and the newer teamPlayerID for later versions. Please use IUserProfile.id or UserProfile.id instead");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002144 File Offset: 0x00000344
		public string gameId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002144 File Offset: 0x00000344
		public bool isFriend
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002144 File Offset: 0x00000344
		public UserState state
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002144 File Offset: 0x00000344
		public Texture2D image
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
