using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Unity.Burst.LowLevel
{
	// Token: 0x020000B8 RID: 184
	public static class BurstCompilerService : global::Il2CppSystem.Object
	{
		// Token: 0x06000334 RID: 820 RVA: 0x0000C370 File Offset: 0x0000A570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749417, RefRangeEnd = 749418, XrefRangeStart = 749415, XrefRangeEnd = 749417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* GetOrCreateSharedMemory(ref global::UnityEngine.Hash128 key, uint size_of, uint alignment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size_of;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerService.NativeMethodInfoPtr_GetOrCreateSharedMemory_Public_Static_ptr_Void_byref_Hash128_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 749420, RefRangeEnd = 749421, XrefRangeStart = 749418, XrefRangeEnd = 749420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Log(void* userData, BurstCompilerService.BurstLogType logType, byte* message, byte* filename, int lineNumber)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(userData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filename);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerService.NativeMethodInfoPtr_Log_Public_Static_Void_ptr_Void_BurstLogType_ptr_Byte_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000C490 File Offset: 0x0000A690
		// Note: this type is marked as 'beforefieldinit'.
		static BurstCompilerService()
		{
			Il2CppClassPointerStore<BurstCompilerService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Burst.LowLevel", "BurstCompilerService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstCompilerService>.NativeClassPtr);
			BurstCompilerService.NativeMethodInfoPtr_GetOrCreateSharedMemory_Public_Static_ptr_Void_byref_Hash128_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerService>.NativeClassPtr, 100663502);
			BurstCompilerService.NativeMethodInfoPtr_Log_Public_Static_Void_ptr_Void_BurstLogType_ptr_Byte_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerService>.NativeClassPtr, 100663503);
			BurstCompilerService.GetDisassemblyDelegateField = IL2CPP.ResolveICall<BurstCompilerService.GetDisassemblyDelegate>("Unity.Burst.LowLevel.BurstCompilerService::GetDisassembly");
			BurstCompilerService.CompileAsyncDelegateMethodDelegateField = IL2CPP.ResolveICall<BurstCompilerService.CompileAsyncDelegateMethodDelegate>("Unity.Burst.LowLevel.BurstCompilerService::CompileAsyncDelegateMethod");
			BurstCompilerService.GetAsyncCompiledAsyncDelegateMethodDelegateField = IL2CPP.ResolveICall<BurstCompilerService.GetAsyncCompiledAsyncDelegateMethodDelegate>("Unity.Burst.LowLevel.BurstCompilerService::GetAsyncCompiledAsyncDelegateMethod");
			BurstCompilerService.GetMethodSignatureDelegateField = IL2CPP.ResolveICall<BurstCompilerService.GetMethodSignatureDelegate>("Unity.Burst.LowLevel.BurstCompilerService::GetMethodSignature");
			BurstCompilerService.get_IsInitializedDelegateField = IL2CPP.ResolveICall<BurstCompilerService.get_IsInitializedDelegate>("Unity.Burst.LowLevel.BurstCompilerService::get_IsInitialized");
			BurstCompilerService.SetCurrentExecutionModeDelegateField = IL2CPP.ResolveICall<BurstCompilerService.SetCurrentExecutionModeDelegate>("Unity.Burst.LowLevel.BurstCompilerService::SetCurrentExecutionMode");
			BurstCompilerService.GetCurrentExecutionModeDelegateField = IL2CPP.ResolveICall<BurstCompilerService.GetCurrentExecutionModeDelegate>("Unity.Burst.LowLevel.BurstCompilerService::GetCurrentExecutionMode");
			BurstCompilerService.LoadBurstLibraryDelegateField = IL2CPP.ResolveICall<BurstCompilerService.LoadBurstLibraryDelegate>("Unity.Burst.LowLevel.BurstCompilerService::LoadBurstLibrary");
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000039F2 File Offset: 0x00001BF2
		public BurstCompilerService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000C560 File Offset: 0x0000A760
		public static string GetDisassembly(MethodInfo m, string compilerOptions)
		{
			IntPtr intPtr = BurstCompilerService.GetDisassemblyDelegateField(IL2CPP.Il2CppObjectBaseToPtr(m), IL2CPP.ManagedStringToIl2Cpp(compilerOptions));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000C596 File Offset: 0x0000A796
		public static int CompileAsyncDelegateMethod(global::Il2CppSystem.Object delegateMethod, string compilerOptions)
		{
			return BurstCompilerService.CompileAsyncDelegateMethodDelegateField(IL2CPP.Il2CppObjectBaseToPtr(delegateMethod), IL2CPP.ManagedStringToIl2Cpp(compilerOptions));
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000C5B4 File Offset: 0x0000A7B4
		public unsafe static void* GetAsyncCompiledAsyncDelegateMethod(int userID)
		{
			IntPtr intPtr = BurstCompilerService.GetAsyncCompiledAsyncDelegateMethodDelegateField(userID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		public static string GetMethodSignature(MethodInfo method)
		{
			IntPtr intPtr = BurstCompilerService.GetMethodSignatureDelegateField(IL2CPP.Il2CppObjectBaseToPtr(method));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000C615 File Offset: 0x0000A815
		public static bool IsInitialized
		{
			get
			{
				return BurstCompilerService.get_IsInitializedDelegateField();
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000C621 File Offset: 0x0000A821
		public static void SetCurrentExecutionMode(uint environment)
		{
			BurstCompilerService.SetCurrentExecutionModeDelegateField(environment);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000C631 File Offset: 0x0000A831
		public static uint GetCurrentExecutionMode()
		{
			return BurstCompilerService.GetCurrentExecutionModeDelegateField();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000C63D File Offset: 0x0000A83D
		public static bool LoadBurstLibrary(string fullPathToLibBurstGenerated)
		{
			return BurstCompilerService.LoadBurstLibraryDelegateField(IL2CPP.ManagedStringToIl2Cpp(fullPathToLibBurstGenerated));
		}

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateSharedMemory_Public_Static_ptr_Void_byref_Hash128_UInt32_UInt32_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_ptr_Void_BurstLogType_ptr_Byte_ptr_Byte_Int32_0;

		// Token: 0x04000202 RID: 514
		private static readonly BurstCompilerService.GetDisassemblyDelegate GetDisassemblyDelegateField;

		// Token: 0x04000203 RID: 515
		private static readonly BurstCompilerService.CompileAsyncDelegateMethodDelegate CompileAsyncDelegateMethodDelegateField;

		// Token: 0x04000204 RID: 516
		private static readonly BurstCompilerService.GetAsyncCompiledAsyncDelegateMethodDelegate GetAsyncCompiledAsyncDelegateMethodDelegateField;

		// Token: 0x04000205 RID: 517
		private static readonly BurstCompilerService.GetMethodSignatureDelegate GetMethodSignatureDelegateField;

		// Token: 0x04000206 RID: 518
		private static readonly BurstCompilerService.get_IsInitializedDelegate get_IsInitializedDelegateField;

		// Token: 0x04000207 RID: 519
		private static readonly BurstCompilerService.SetCurrentExecutionModeDelegate SetCurrentExecutionModeDelegateField;

		// Token: 0x04000208 RID: 520
		private static readonly BurstCompilerService.GetCurrentExecutionModeDelegate GetCurrentExecutionModeDelegateField;

		// Token: 0x04000209 RID: 521
		private static readonly BurstCompilerService.LoadBurstLibraryDelegate LoadBurstLibraryDelegateField;

		// Token: 0x020000B9 RID: 185
		public enum BurstLogType
		{
			// Token: 0x0400020B RID: 523
			Info,
			// Token: 0x0400020C RID: 524
			Warning,
			// Token: 0x0400020D RID: 525
			Error
		}

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x06000341 RID: 833
		private delegate IntPtr GetDisassemblyDelegate(IntPtr m, IntPtr compilerOptions);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x06000343 RID: 835
		private delegate int CompileAsyncDelegateMethodDelegate(IntPtr delegateMethod, IntPtr compilerOptions);

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x06000345 RID: 837
		private delegate IntPtr GetAsyncCompiledAsyncDelegateMethodDelegate(int userID);

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x06000347 RID: 839
		private delegate IntPtr GetMethodSignatureDelegate(IntPtr method);

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x06000349 RID: 841
		private delegate bool get_IsInitializedDelegate();

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x0600034B RID: 843
		private delegate void SetCurrentExecutionModeDelegate(uint environment);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x0600034D RID: 845
		private delegate uint GetCurrentExecutionModeDelegate();

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x0600034F RID: 847
		private delegate bool LoadBurstLibraryDelegate(IntPtr fullPathToLibBurstGenerated);
	}
}
