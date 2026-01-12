using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.XR
{
	// Token: 0x0200005E RID: 94
	public class XRDisplaySubsystemDescriptor : IntegratedSubsystemDescriptor<XRDisplaySubsystem>
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00005F14 File Offset: 0x00004114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172237, XrefRangeEnd = 1172240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRDisplaySubsystemDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRDisplaySubsystemDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDisplaySubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00005F60 File Offset: 0x00004160
		// Note: this type is marked as 'beforefieldinit'.
		static XRDisplaySubsystemDescriptor()
		{
			Il2CppClassPointerStore<XRDisplaySubsystemDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRDisplaySubsystemDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDisplaySubsystemDescriptor>.NativeClassPtr);
			XRDisplaySubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDisplaySubsystemDescriptor>.NativeClassPtr, 100663365);
			XRDisplaySubsystemDescriptor.get_disablesLegacyVrDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystemDescriptor.get_disablesLegacyVrDelegate>("UnityEngine.XR.XRDisplaySubsystemDescriptor::get_disablesLegacyVr");
			XRDisplaySubsystemDescriptor.get_enableBackBufferMSAADelegateField = IL2CPP.ResolveICall<XRDisplaySubsystemDescriptor.get_enableBackBufferMSAADelegate>("UnityEngine.XR.XRDisplaySubsystemDescriptor::get_enableBackBufferMSAA");
			XRDisplaySubsystemDescriptor.GetAvailableMirrorBlitModeCountDelegateField = IL2CPP.ResolveICall<XRDisplaySubsystemDescriptor.GetAvailableMirrorBlitModeCountDelegate>("UnityEngine.XR.XRDisplaySubsystemDescriptor::GetAvailableMirrorBlitModeCount");
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00005FD1 File Offset: 0x000041D1
		public XRDisplaySubsystemDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00005FDA File Offset: 0x000041DA
		public bool disablesLegacyVr
		{
			get
			{
				return XRDisplaySubsystemDescriptor.get_disablesLegacyVrDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00005FEC File Offset: 0x000041EC
		public bool enableBackBufferMSAA
		{
			get
			{
				return XRDisplaySubsystemDescriptor.get_enableBackBufferMSAADelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00005FFE File Offset: 0x000041FE
		public int GetAvailableMirrorBlitModeCount()
		{
			return XRDisplaySubsystemDescriptor.GetAvailableMirrorBlitModeCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000112 RID: 274
		private static readonly XRDisplaySubsystemDescriptor.get_disablesLegacyVrDelegate get_disablesLegacyVrDelegateField;

		// Token: 0x04000113 RID: 275
		private static readonly XRDisplaySubsystemDescriptor.get_enableBackBufferMSAADelegate get_enableBackBufferMSAADelegateField;

		// Token: 0x04000114 RID: 276
		private static readonly XRDisplaySubsystemDescriptor.GetAvailableMirrorBlitModeCountDelegate GetAvailableMirrorBlitModeCountDelegateField;

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x060001C1 RID: 449
		private delegate bool get_disablesLegacyVrDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x060001C3 RID: 451
		private delegate bool get_enableBackBufferMSAADelegate(IntPtr @this);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x060001C5 RID: 453
		private delegate int GetAvailableMirrorBlitModeCountDelegate(IntPtr @this);
	}
}
