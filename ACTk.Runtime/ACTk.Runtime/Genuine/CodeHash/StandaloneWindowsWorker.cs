using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000035 RID: 53
	public class StandaloneWindowsWorker : BaseWorker
	{
		// Token: 0x0600047F RID: 1151 RVA: 0x0001BC74 File Offset: 0x00019E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098473, RefRangeEnd = 1098474, XrefRangeStart = 1098400, XrefRangeEnd = 1098473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BuildHashes GetBuildHashes(string buildPath, Il2CppReferenceArray<FileFilter> fileFilters, SHA1Wrapper sha1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(buildPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fileFilters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sha1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandaloneWindowsWorker.NativeMethodInfoPtr_GetBuildHashes_Public_Static_BuildHashes_String_Il2CppReferenceArray_1_FileFilter_SHA1Wrapper_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BuildHashes>(intPtr3) : null;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001BD04 File Offset: 0x00019F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098474, XrefRangeEnd = 1098502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StandaloneWindowsWorker.NativeMethodInfoPtr_Execute_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001BD54 File Offset: 0x00019F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098502, XrefRangeEnd = 1098558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateHashThread(Object folder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(folder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandaloneWindowsWorker.NativeMethodInfoPtr_GenerateHashThread_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001BDB0 File Offset: 0x00019FB0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StandaloneWindowsWorker()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandaloneWindowsWorker.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001BDFC File Offset: 0x00019FFC
		// Note: this type is marked as 'beforefieldinit'.
		static StandaloneWindowsWorker()
		{
			Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "StandaloneWindowsWorker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr);
			StandaloneWindowsWorker.NativeMethodInfoPtr_GetBuildHashes_Public_Static_BuildHashes_String_Il2CppReferenceArray_1_FileFilter_SHA1Wrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr, 100664183);
			StandaloneWindowsWorker.NativeMethodInfoPtr_Execute_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr, 100664184);
			StandaloneWindowsWorker.NativeMethodInfoPtr_GenerateHashThread_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr, 100664185);
			StandaloneWindowsWorker.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandaloneWindowsWorker>.NativeClassPtr, 100664186);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001BE7C File Offset: 0x0001A07C
		public StandaloneWindowsWorker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeMethodInfoPtr_GetBuildHashes_Public_Static_BuildHashes_String_Il2CppReferenceArray_1_FileFilter_SHA1Wrapper_0;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_0;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeMethodInfoPtr_GenerateHashThread_Private_Void_Object_0;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
