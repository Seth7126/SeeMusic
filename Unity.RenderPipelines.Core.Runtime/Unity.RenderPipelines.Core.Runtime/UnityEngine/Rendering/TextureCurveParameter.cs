using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200015D RID: 349
	[Serializable]
	public class TextureCurveParameter : VolumeParameter<TextureCurve>
	{
		// Token: 0x06001135 RID: 4405 RVA: 0x00054658 File Offset: 0x00052858
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 937306, RefRangeEnd = 937314, XrefRangeStart = 937303, XrefRangeEnd = 937306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureCurveParameter(TextureCurve value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureCurveParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureCurveParameter.NativeMethodInfoPtr__ctor_Public_Void_TextureCurve_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000546D0 File Offset: 0x000528D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 937314, XrefRangeEnd = 937320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextureCurveParameter.NativeMethodInfoPtr_Release_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00054720 File Offset: 0x00052920
		// Note: this type is marked as 'beforefieldinit'.
		static TextureCurveParameter()
		{
			Il2CppClassPointerStore<TextureCurveParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "TextureCurveParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureCurveParameter>.NativeClassPtr);
			TextureCurveParameter.NativeMethodInfoPtr__ctor_Public_Void_TextureCurve_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureCurveParameter>.NativeClassPtr, 100665146);
			TextureCurveParameter.NativeMethodInfoPtr_Release_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureCurveParameter>.NativeClassPtr, 100665147);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00054778 File Offset: 0x00052978
		public TextureCurveParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureCurve_Boolean_0;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Virtual_Void_0;
	}
}
