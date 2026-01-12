using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking.Match
{
	// Token: 0x02000091 RID: 145
	public abstract class Request
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		public int version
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
		public UnityEngine.Networking.Types.SourceID sourceId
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		public string projectId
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00002050 File Offset: 0x00000250
		public UnityEngine.Networking.Types.AppID appId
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
		public string accessTokenString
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
		public int domain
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

		// Token: 0x06000222 RID: 546 RVA: 0x00003968 File Offset: 0x00001B68
		public virtual bool IsValid()
		{
			return this.sourceId != UnityEngine.Networking.Types.SourceID.Invalid;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00003988 File Offset: 0x00001B88
		public override string ToString()
		{
			string text = "[{0}]-SourceID:0x{1},projectId:{2},accessTokenString.IsEmpty:{3},domain:{4}";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(5L);
			il2CppReferenceArray[0] = base.ToString();
			il2CppReferenceArray[1] = this.sourceId.ToString("X");
			il2CppReferenceArray[2] = this.projectId;
			il2CppReferenceArray[3] = string.IsNullOrEmpty(this.accessTokenString);
			il2CppReferenceArray[4] = this.domain;
			return UnityString.Format(text, il2CppReferenceArray);
		}
	}
}
