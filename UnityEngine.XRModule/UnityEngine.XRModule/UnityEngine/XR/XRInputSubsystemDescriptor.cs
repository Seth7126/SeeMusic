using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.XR
{
	// Token: 0x0200006A RID: 106
	public class XRInputSubsystemDescriptor : IntegratedSubsystemDescriptor<XRInputSubsystem>
	{
		// Token: 0x060001EA RID: 490 RVA: 0x0000636C File Offset: 0x0000456C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172255, XrefRangeEnd = 1172258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRInputSubsystemDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRInputSubsystemDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRInputSubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000063B8 File Offset: 0x000045B8
		// Note: this type is marked as 'beforefieldinit'.
		static XRInputSubsystemDescriptor()
		{
			Il2CppClassPointerStore<XRInputSubsystemDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "XRInputSubsystemDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRInputSubsystemDescriptor>.NativeClassPtr);
			XRInputSubsystemDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRInputSubsystemDescriptor>.NativeClassPtr, 100663369);
			XRInputSubsystemDescriptor.get_disablesLegacyInputDelegateField = IL2CPP.ResolveICall<XRInputSubsystemDescriptor.get_disablesLegacyInputDelegate>("UnityEngine.XR.XRInputSubsystemDescriptor::get_disablesLegacyInput");
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000640B File Offset: 0x0000460B
		public XRInputSubsystemDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00006414 File Offset: 0x00004614
		public bool disablesLegacyInput
		{
			get
			{
				return XRInputSubsystemDescriptor.get_disablesLegacyInputDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000122 RID: 290
		private static readonly XRInputSubsystemDescriptor.get_disablesLegacyInputDelegate get_disablesLegacyInputDelegateField;

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x060001EF RID: 495
		private delegate bool get_disablesLegacyInputDelegate(IntPtr @this);
	}
}
