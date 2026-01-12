using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Android
{
	// Token: 0x0200005D RID: 93
	public class DownloadAssetPackAsyncOperation : CustomYieldInstruction
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000D849 File Offset: 0x0000BA49
		public override bool keepWaiting
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000DA35 File Offset: 0x0000BC35
		public bool isDone
		{
			get
			{
				return !this.keepWaiting;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000D849 File Offset: 0x0000BA49
		public float progress
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000D849 File Offset: 0x0000BA49
		public Il2CppStringArray downloadedAssetPacks
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000D849 File Offset: 0x0000BA49
		public Il2CppStringArray downloadFailedAssetPacks
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000D849 File Offset: 0x0000BA49
		public void OnUpdate(AndroidAssetPackInfo info)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0200005E RID: 94
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
