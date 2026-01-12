using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace NatML.Features
{
	// Token: 0x0200002A RID: 42
	public class IMLEdgeFeature : Il2CppObjectBase
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x0000A4A8 File Offset: 0x000086A8
		[CallerCount(0)]
		public unsafe virtual MLEdgeFeature Create(MLFeatureType featureType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(featureType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMLEdgeFeature.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLEdgeFeature_MLFeatureType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000A51A File Offset: 0x0000871A
		// Note: this type is marked as 'beforefieldinit'.
		static IMLEdgeFeature()
		{
			Il2CppClassPointerStore<IMLEdgeFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "IMLEdgeFeature");
			IMLEdgeFeature.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLEdgeFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMLEdgeFeature>.NativeClassPtr, 100663474);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002501 File Offset: 0x00000701
		public IMLEdgeFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_MLEdgeFeature_MLFeatureType_0;
	}
}
