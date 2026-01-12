using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000011 RID: 17
	public class UnityServicesInitializationChecker : Object
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00003D74 File Offset: 0x00001F74
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityServicesInitializationChecker(ILogger logger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializationChecker.NativeMethodInfoPtr__ctor_Public_Void_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003DD8 File Offset: 0x00001FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158165, XrefRangeEnd = 1158173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CheckAndLogWarning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializationChecker.NativeMethodInfoPtr_CheckAndLogWarning_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003E1C File Offset: 0x0000201C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158185, RefRangeEnd = 1158186, XrefRangeStart = 1158173, XrefRangeEnd = 1158185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsUninitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializationChecker.NativeMethodInfoPtr_IsUninitialized_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003E6C File Offset: 0x0000206C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158186, XrefRangeEnd = 1158193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogWarning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializationChecker.NativeMethodInfoPtr_LogWarning_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003EB0 File Offset: 0x000020B0
		// Note: this type is marked as 'beforefieldinit'.
		static UnityServicesInitializationChecker()
		{
			Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "UnityServicesInitializationChecker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr);
			UnityServicesInitializationChecker.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr, "m_Logger");
			UnityServicesInitializationChecker.NativeMethodInfoPtr__ctor_Public_Void_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr, 100663340);
			UnityServicesInitializationChecker.NativeMethodInfoPtr_CheckAndLogWarning_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr, 100663341);
			UnityServicesInitializationChecker.NativeMethodInfoPtr_IsUninitialized_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr, 100663342);
			UnityServicesInitializationChecker.NativeMethodInfoPtr_LogWarning_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializationChecker>.NativeClassPtr, 100663343);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000027B0 File Offset: 0x000009B0
		public UnityServicesInitializationChecker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003F44 File Offset: 0x00002144
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003F78 File Offset: 0x00002178
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializationChecker.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializationChecker.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILogger_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_CheckAndLogWarning_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_IsUninitialized_Private_Boolean_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_LogWarning_Private_Void_0;
	}
}
