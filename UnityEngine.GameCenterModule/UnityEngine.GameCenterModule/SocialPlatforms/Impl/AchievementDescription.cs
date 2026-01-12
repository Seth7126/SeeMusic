using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.SocialPlatforms.Impl
{
	// Token: 0x02000015 RID: 21
	public class AchievementDescription
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002430 File Offset: 0x00000630
		public override string ToString()
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(11L);
			il2CppReferenceArray[0] = this.id;
			il2CppReferenceArray[1] = " - ";
			il2CppReferenceArray[2] = this.title;
			il2CppReferenceArray[3] = " - ";
			il2CppReferenceArray[4] = this.achievedDescription;
			il2CppReferenceArray[5] = " - ";
			il2CppReferenceArray[6] = this.unachievedDescription;
			il2CppReferenceArray[7] = " - ";
			il2CppReferenceArray[8] = this.points.ToString();
			il2CppReferenceArray[9] = " - ";
			il2CppReferenceArray[10] = this.hidden.ToString();
			return string.Concat(il2CppReferenceArray);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002144 File Offset: 0x00000344
		public void SetImage(Texture2D image)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002144 File Offset: 0x00000344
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002144 File Offset: 0x00000344
		public string title
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002144 File Offset: 0x00000344
		public Texture2D image
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002144 File Offset: 0x00000344
		public string achievedDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002144 File Offset: 0x00000344
		public string unachievedDescription
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002144 File Offset: 0x00000344
		public bool hidden
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002144 File Offset: 0x00000344
		public int points
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
