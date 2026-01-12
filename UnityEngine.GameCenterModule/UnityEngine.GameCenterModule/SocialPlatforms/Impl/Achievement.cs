using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.SocialPlatforms.Impl
{
	// Token: 0x02000014 RID: 20
	public class Achievement
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002388 File Offset: 0x00000588
		public override string ToString()
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(9L);
			il2CppReferenceArray[0] = this.id;
			il2CppReferenceArray[1] = " - ";
			il2CppReferenceArray[2] = this.percentCompleted.ToString();
			il2CppReferenceArray[3] = " - ";
			il2CppReferenceArray[4] = this.completed.ToString();
			il2CppReferenceArray[5] = " - ";
			il2CppReferenceArray[6] = this.hidden.ToString();
			il2CppReferenceArray[7] = " - ";
			il2CppReferenceArray[8] = this.lastReportedDate.ToString();
			return string.Concat(il2CppReferenceArray);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002414 File Offset: 0x00000614
		public void ReportProgress(Action<bool> callback)
		{
			ActivePlatform.Instance.ReportProgress(this.id, this.percentCompleted, callback);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002144 File Offset: 0x00000344
		public void SetCompleted(bool value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002144 File Offset: 0x00000344
		public void SetHidden(bool value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002144 File Offset: 0x00000344
		public void SetLastReportedDate(DateTime date)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002144 File Offset: 0x00000344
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002144 File Offset: 0x00000344
		public double percentCompleted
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002144 File Offset: 0x00000344
		public bool completed
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002144 File Offset: 0x00000344
		public bool hidden
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002144 File Offset: 0x00000344
		public DateTime lastReportedDate
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
