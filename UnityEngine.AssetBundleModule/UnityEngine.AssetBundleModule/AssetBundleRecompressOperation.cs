using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000018 RID: 24
	public class AssetBundleRecompressOperation : AsyncOperation
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00002F80 File Offset: 0x00001180
		// Note: this type is marked as 'beforefieldinit'.
		static AssetBundleRecompressOperation()
		{
			Il2CppClassPointerStore<AssetBundleRecompressOperation>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AssetBundleModule.dll", "UnityEngine", "AssetBundleRecompressOperation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AssetBundleRecompressOperation>.NativeClassPtr);
			AssetBundleRecompressOperation.get_humanReadableResultDelegateField = IL2CPP.ResolveICall<AssetBundleRecompressOperation.get_humanReadableResultDelegate>("UnityEngine.AssetBundleRecompressOperation::get_humanReadableResult");
			AssetBundleRecompressOperation.get_inputPathDelegateField = IL2CPP.ResolveICall<AssetBundleRecompressOperation.get_inputPathDelegate>("UnityEngine.AssetBundleRecompressOperation::get_inputPath");
			AssetBundleRecompressOperation.get_outputPathDelegateField = IL2CPP.ResolveICall<AssetBundleRecompressOperation.get_outputPathDelegate>("UnityEngine.AssetBundleRecompressOperation::get_outputPath");
			AssetBundleRecompressOperation.get_resultDelegateField = IL2CPP.ResolveICall<AssetBundleRecompressOperation.get_resultDelegate>("UnityEngine.AssetBundleRecompressOperation::get_result");
			AssetBundleRecompressOperation.get_successDelegateField = IL2CPP.ResolveICall<AssetBundleRecompressOperation.get_successDelegate>("UnityEngine.AssetBundleRecompressOperation::get_success");
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002F1E File Offset: 0x0000111E
		public AssetBundleRecompressOperation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002FFC File Offset: 0x000011FC
		public string humanReadableResult
		{
			get
			{
				IntPtr intPtr = AssetBundleRecompressOperation.get_humanReadableResultDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003028 File Offset: 0x00001228
		public string inputPath
		{
			get
			{
				IntPtr intPtr = AssetBundleRecompressOperation.get_inputPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003054 File Offset: 0x00001254
		public string outputPath
		{
			get
			{
				IntPtr intPtr = AssetBundleRecompressOperation.get_outputPathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000307E File Offset: 0x0000127E
		public AssetBundleLoadResult result
		{
			get
			{
				return AssetBundleRecompressOperation.get_resultDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003090 File Offset: 0x00001290
		public bool success
		{
			get
			{
				return AssetBundleRecompressOperation.get_successDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0400001B RID: 27
		private static readonly AssetBundleRecompressOperation.get_humanReadableResultDelegate get_humanReadableResultDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly AssetBundleRecompressOperation.get_inputPathDelegate get_inputPathDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly AssetBundleRecompressOperation.get_outputPathDelegate get_outputPathDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly AssetBundleRecompressOperation.get_resultDelegate get_resultDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly AssetBundleRecompressOperation.get_successDelegate get_successDelegateField;

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600007B RID: 123
		private delegate IntPtr get_humanReadableResultDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600007D RID: 125
		private delegate IntPtr get_inputPathDelegate(IntPtr @this);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600007F RID: 127
		private delegate IntPtr get_outputPathDelegate(IntPtr @this);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000081 RID: 129
		private delegate AssetBundleLoadResult get_resultDelegate(IntPtr @this);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000083 RID: 131
		private delegate bool get_successDelegate(IntPtr @this);
	}
}
