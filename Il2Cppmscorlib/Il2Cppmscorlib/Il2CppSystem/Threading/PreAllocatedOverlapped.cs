using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000276 RID: 630
	public sealed class PreAllocatedOverlapped : Object
	{
		// Token: 0x06001E9B RID: 7835 RVA: 0x000B5068 File Offset: 0x000B3268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290618, XrefRangeEnd = 1290624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreAllocatedOverlapped.NativeMethodInfoPtr_Release_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x000B50AC File Offset: 0x000B32AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290624, XrefRangeEnd = 1290634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreAllocatedOverlapped.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x000B50F0 File Offset: 0x000B32F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290634, XrefRangeEnd = 1290637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Threading_IDeferredDisposable_OnFinalRelease(bool disposed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreAllocatedOverlapped.NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x000B5144 File Offset: 0x000B3344
		// Note: this type is marked as 'beforefieldinit'.
		static PreAllocatedOverlapped()
		{
			Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "PreAllocatedOverlapped");
			PreAllocatedOverlapped.NativeFieldInfoPtr__overlapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr, "_overlapped");
			PreAllocatedOverlapped.NativeFieldInfoPtr__lifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr, "_lifetime");
			PreAllocatedOverlapped.NativeMethodInfoPtr_Release_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr, 100667959);
			PreAllocatedOverlapped.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr, 100667960);
			PreAllocatedOverlapped.NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreAllocatedOverlapped>.NativeClassPtr, 100667961);
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0000215C File Offset: 0x0000035C
		public PreAllocatedOverlapped(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000B51D0 File Offset: 0x000B33D0
		// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x000B5204 File Offset: 0x000B3404
		public unsafe Win32ThreadPoolNativeOverlapped* _overlapped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreAllocatedOverlapped.NativeFieldInfoPtr__overlapped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreAllocatedOverlapped.NativeFieldInfoPtr__overlapped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000B522C File Offset: 0x000B342C
		// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000B525E File Offset: 0x000B345E
		public DeferredDisposableLifetime<PreAllocatedOverlapped> _lifetime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreAllocatedOverlapped.NativeFieldInfoPtr__lifetime);
				return new DeferredDisposableLifetime<PreAllocatedOverlapped>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DeferredDisposableLifetime<PreAllocatedOverlapped>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PreAllocatedOverlapped.NativeFieldInfoPtr__lifetime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DeferredDisposableLifetime<PreAllocatedOverlapped>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04001DA2 RID: 7586
		private static readonly IntPtr NativeFieldInfoPtr__overlapped;

		// Token: 0x04001DA3 RID: 7587
		private static readonly IntPtr NativeFieldInfoPtr__lifetime;

		// Token: 0x04001DA4 RID: 7588
		private static readonly IntPtr NativeMethodInfoPtr_Release_Internal_Void_0;

		// Token: 0x04001DA5 RID: 7589
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DA6 RID: 7590
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0;
	}
}
