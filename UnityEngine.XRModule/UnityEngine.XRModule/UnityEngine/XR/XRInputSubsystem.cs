using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.XR
{
	// Token: 0x02000062 RID: 98
	public class XRInputSubsystem : IntegratedSubsystem<XRInputSubsystemDescriptor>
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00006010 File Offset: 0x00004210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172240, XrefRangeEnd = 1172246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeTrackingOriginUpdatedEvent(IntPtr internalPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref internalPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRInputSubsystem.NativeMethodInfoPtr_InvokeTrackingOriginUpdatedEvent_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00006058 File Offset: 0x00004258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172246, XrefRangeEnd = 1172252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeBoundaryChangedEvent(IntPtr internalPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref internalPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRInputSubsystem.NativeMethodInfoPtr_InvokeBoundaryChangedEvent_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000060A0 File Offset: 0x000042A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172252, XrefRangeEnd = 1172255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRInputSubsystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRInputSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000060EC File Offset: 0x000042EC
		// Note: this type is marked as 'beforefieldinit'.
		static XRInputSubsystem()
		{
			Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRInputSubsystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr);
			XRInputSubsystem.NativeFieldInfoPtr_trackingOriginUpdated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr, "trackingOriginUpdated");
			XRInputSubsystem.NativeFieldInfoPtr_boundaryChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr, "boundaryChanged");
			XRInputSubsystem.NativeMethodInfoPtr_InvokeTrackingOriginUpdatedEvent_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr, 100663366);
			XRInputSubsystem.NativeMethodInfoPtr_InvokeBoundaryChangedEvent_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr, 100663367);
			XRInputSubsystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRInputSubsystem>.NativeClassPtr, 100663368);
			XRInputSubsystem.GetIndexDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.GetIndexDelegate>("UnityEngine.XR.XRInputSubsystem::GetIndex");
			XRInputSubsystem.TryRecenterDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.TryRecenterDelegate>("UnityEngine.XR.XRInputSubsystem::TryRecenter");
			XRInputSubsystem.TrySetTrackingOriginModeDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.TrySetTrackingOriginModeDelegate>("UnityEngine.XR.XRInputSubsystem::TrySetTrackingOriginMode");
			XRInputSubsystem.GetTrackingOriginModeDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.GetTrackingOriginModeDelegate>("UnityEngine.XR.XRInputSubsystem::GetTrackingOriginMode");
			XRInputSubsystem.GetSupportedTrackingOriginModesDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.GetSupportedTrackingOriginModesDelegate>("UnityEngine.XR.XRInputSubsystem::GetSupportedTrackingOriginModes");
			XRInputSubsystem.TryGetBoundaryPoints_AsListDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.TryGetBoundaryPoints_AsListDelegate>("UnityEngine.XR.XRInputSubsystem::TryGetBoundaryPoints_AsList");
			XRInputSubsystem.TryGetDeviceIds_AsListDelegateField = IL2CPP.ResolveICall<XRInputSubsystem.TryGetDeviceIds_AsListDelegate>("UnityEngine.XR.XRInputSubsystem::TryGetDeviceIds_AsList");
		}

		// Token: 0x060001CA RID: 458 RVA: 0x000061E9 File Offset: 0x000043E9
		public XRInputSubsystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001CB RID: 459 RVA: 0x000061F4 File Offset: 0x000043F4
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00006228 File Offset: 0x00004428
		public unsafe Action<XRInputSubsystem> trackingOriginUpdated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRInputSubsystem.NativeFieldInfoPtr_trackingOriginUpdated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRInputSubsystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRInputSubsystem.NativeFieldInfoPtr_trackingOriginUpdated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00006250 File Offset: 0x00004450
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00006284 File Offset: 0x00004484
		public unsafe Action<XRInputSubsystem> boundaryChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRInputSubsystem.NativeFieldInfoPtr_boundaryChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<XRInputSubsystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRInputSubsystem.NativeFieldInfoPtr_boundaryChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000062A9 File Offset: 0x000044A9
		public uint GetIndex()
		{
			return XRInputSubsystem.GetIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x000062BB File Offset: 0x000044BB
		public bool TryRecenter()
		{
			return XRInputSubsystem.TryRecenterDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002541 File Offset: 0x00000741
		public bool TryGetInputDevices(List<InputDevice> devices)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000062CD File Offset: 0x000044CD
		public bool TrySetTrackingOriginMode(TrackingOriginModeFlags origin)
		{
			return XRInputSubsystem.TrySetTrackingOriginModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), origin);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000062E3 File Offset: 0x000044E3
		public TrackingOriginModeFlags GetTrackingOriginMode()
		{
			return XRInputSubsystem.GetTrackingOriginModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000062F5 File Offset: 0x000044F5
		public TrackingOriginModeFlags GetSupportedTrackingOriginModes()
		{
			return XRInputSubsystem.GetSupportedTrackingOriginModesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00006308 File Offset: 0x00004508
		public bool TryGetBoundaryPoints(List<Vector3> boundaryPoints)
		{
			bool flag = boundaryPoints == null;
			if (flag)
			{
				throw new ArgumentNullException("boundaryPoints");
			}
			return this.TryGetBoundaryPoints_AsList(boundaryPoints);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00006334 File Offset: 0x00004534
		public bool TryGetBoundaryPoints_AsList(List<Vector3> boundaryPoints)
		{
			return XRInputSubsystem.TryGetBoundaryPoints_AsListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(boundaryPoints));
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002541 File Offset: 0x00000741
		public void add_trackingOriginUpdated(Action<XRInputSubsystem> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00002541 File Offset: 0x00000741
		public void remove_trackingOriginUpdated(Action<XRInputSubsystem> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002541 File Offset: 0x00000741
		public void add_boundaryChanged(Action<XRInputSubsystem> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002541 File Offset: 0x00000741
		public void remove_boundaryChanged(Action<XRInputSubsystem> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000634F File Offset: 0x0000454F
		public void TryGetDeviceIds_AsList(List<ulong> deviceIds)
		{
			XRInputSubsystem.TryGetDeviceIds_AsListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(deviceIds));
		}

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeFieldInfoPtr_trackingOriginUpdated;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeFieldInfoPtr_boundaryChanged;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_InvokeTrackingOriginUpdatedEvent_Private_Static_Void_IntPtr_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_InvokeBoundaryChangedEvent_Private_Static_Void_IntPtr_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400011A RID: 282
		private static readonly XRInputSubsystem.GetIndexDelegate GetIndexDelegateField;

		// Token: 0x0400011B RID: 283
		private static readonly XRInputSubsystem.TryRecenterDelegate TryRecenterDelegateField;

		// Token: 0x0400011C RID: 284
		private static readonly XRInputSubsystem.TrySetTrackingOriginModeDelegate TrySetTrackingOriginModeDelegateField;

		// Token: 0x0400011D RID: 285
		private static readonly XRInputSubsystem.GetTrackingOriginModeDelegate GetTrackingOriginModeDelegateField;

		// Token: 0x0400011E RID: 286
		private static readonly XRInputSubsystem.GetSupportedTrackingOriginModesDelegate GetSupportedTrackingOriginModesDelegateField;

		// Token: 0x0400011F RID: 287
		private static readonly XRInputSubsystem.TryGetBoundaryPoints_AsListDelegate TryGetBoundaryPoints_AsListDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly XRInputSubsystem.TryGetDeviceIds_AsListDelegate TryGetDeviceIds_AsListDelegateField;

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060001DD RID: 477
		private delegate uint GetIndexDelegate(IntPtr @this);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060001DF RID: 479
		private delegate bool TryRecenterDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x060001E1 RID: 481
		private delegate bool TrySetTrackingOriginModeDelegate(IntPtr @this, TrackingOriginModeFlags origin);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x060001E3 RID: 483
		private delegate TrackingOriginModeFlags GetTrackingOriginModeDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x060001E5 RID: 485
		private delegate TrackingOriginModeFlags GetSupportedTrackingOriginModesDelegate(IntPtr @this);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x060001E7 RID: 487
		private delegate bool TryGetBoundaryPoints_AsListDelegate(IntPtr @this, IntPtr boundaryPoints);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x060001E9 RID: 489
		private delegate void TryGetDeviceIds_AsListDelegate(IntPtr @this, IntPtr deviceIds);
	}
}
