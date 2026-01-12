using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000084 RID: 132
	public class BaseVertexEffect : Object
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00030F78 File Offset: 0x0002F178
		[CallerCount(0)]
		public unsafe virtual void ModifyVertices(List<UIVertex> vertices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVertexEffect.NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00030FDC File Offset: 0x0002F1DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseVertexEffect()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVertexEffect>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVertexEffect.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00031028 File Offset: 0x0002F228
		// Note: this type is marked as 'beforefieldinit'.
		static BaseVertexEffect()
		{
			Il2CppClassPointerStore<BaseVertexEffect>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "BaseVertexEffect");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVertexEffect>.NativeClassPtr);
			BaseVertexEffect.NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVertexEffect>.NativeClassPtr, 100664610);
			BaseVertexEffect.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVertexEffect>.NativeClassPtr, 100664611);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x000025B8 File Offset: 0x000007B8
		public BaseVertexEffect(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
