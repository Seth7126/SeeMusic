using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x02000449 RID: 1097
	public class LeaseManager : Object
	{
		// Token: 0x060035B4 RID: 13748 RVA: 0x0012C460 File Offset: 0x0012A660
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1322120, RefRangeEnd = 1322121, XrefRangeStart = 1322115, XrefRangeEnd = 1322120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPollTime(TimeSpan timeSpan)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSpan;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr_SetPollTime_Public_Void_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x0012C4B4 File Offset: 0x0012A6B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1322147, RefRangeEnd = 1322149, XrefRangeStart = 1322121, XrefRangeEnd = 1322147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrackLifetime(ServerIdentity identity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr_TrackLifetime_Public_Void_ServerIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x0012C510 File Offset: 0x0012A710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322149, XrefRangeEnd = 1322172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartManager()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr_StartManager_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x0012C554 File Offset: 0x0012A754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322172, XrefRangeEnd = 1322174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopManager()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr_StopManager_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x0012C598 File Offset: 0x0012A798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322174, XrefRangeEnd = 1322185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ManageLeases(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr_ManageLeases_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x0012C5F4 File Offset: 0x0012A7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1322185, XrefRangeEnd = 1322192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeaseManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaseManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035BA RID: 13754 RVA: 0x0012C640 File Offset: 0x0012A840
		// Note: this type is marked as 'beforefieldinit'.
		static LeaseManager()
		{
			Il2CppClassPointerStore<LeaseManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "LeaseManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr);
			LeaseManager.NativeFieldInfoPtr__objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, "_objects");
			LeaseManager.NativeFieldInfoPtr__timer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, "_timer");
			LeaseManager.NativeMethodInfoPtr_SetPollTime_Public_Void_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670835);
			LeaseManager.NativeMethodInfoPtr_TrackLifetime_Public_Void_ServerIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670836);
			LeaseManager.NativeMethodInfoPtr_StartManager_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670837);
			LeaseManager.NativeMethodInfoPtr_StopManager_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670838);
			LeaseManager.NativeMethodInfoPtr_ManageLeases_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670839);
			LeaseManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaseManager>.NativeClassPtr, 100670840);
		}

		// Token: 0x060035BB RID: 13755 RVA: 0x0000215C File Offset: 0x0000035C
		public LeaseManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x0012C710 File Offset: 0x0012A910
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x0012C744 File Offset: 0x0012A944
		public unsafe ArrayList _objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaseManager.NativeFieldInfoPtr__objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaseManager.NativeFieldInfoPtr__objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x0012C76C File Offset: 0x0012A96C
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x0012C7A0 File Offset: 0x0012A9A0
		public unsafe Timer _timer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaseManager.NativeFieldInfoPtr__timer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Timer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaseManager.NativeFieldInfoPtr__timer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002EB6 RID: 11958
		private static readonly IntPtr NativeFieldInfoPtr__objects;

		// Token: 0x04002EB7 RID: 11959
		private static readonly IntPtr NativeFieldInfoPtr__timer;

		// Token: 0x04002EB8 RID: 11960
		private static readonly IntPtr NativeMethodInfoPtr_SetPollTime_Public_Void_TimeSpan_0;

		// Token: 0x04002EB9 RID: 11961
		private static readonly IntPtr NativeMethodInfoPtr_TrackLifetime_Public_Void_ServerIdentity_0;

		// Token: 0x04002EBA RID: 11962
		private static readonly IntPtr NativeMethodInfoPtr_StartManager_Public_Void_0;

		// Token: 0x04002EBB RID: 11963
		private static readonly IntPtr NativeMethodInfoPtr_StopManager_Public_Void_0;

		// Token: 0x04002EBC RID: 11964
		private static readonly IntPtr NativeMethodInfoPtr_ManageLeases_Public_Void_Object_0;

		// Token: 0x04002EBD RID: 11965
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
