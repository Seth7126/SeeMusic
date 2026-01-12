using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000160 RID: 352
	public class IVolume : Il2CppObjectBase
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x00054A78 File Offset: 0x00052C78
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x00054AD4 File Offset: 0x00052CD4
		public unsafe virtual bool isGlobal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVolume.NativeMethodInfoPtr_get_isGlobal_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVolume.NativeMethodInfoPtr_set_isGlobal_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x00054B34 File Offset: 0x00052D34
		public unsafe virtual List<Collider> colliders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVolume.NativeMethodInfoPtr_get_colliders_Public_Abstract_Virtual_New_get_List_1_Collider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Collider>>(intPtr3) : null;
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00054B98 File Offset: 0x00052D98
		// Note: this type is marked as 'beforefieldinit'.
		static IVolume()
		{
			Il2CppClassPointerStore<IVolume>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "IVolume");
			IVolume.NativeMethodInfoPtr_get_isGlobal_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVolume>.NativeClassPtr, 100665152);
			IVolume.NativeMethodInfoPtr_set_isGlobal_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVolume>.NativeClassPtr, 100665153);
			IVolume.NativeMethodInfoPtr_get_colliders_Public_Abstract_Virtual_New_get_List_1_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVolume>.NativeClassPtr, 100665154);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000252AE File Offset: 0x000234AE
		public IVolume(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeMethodInfoPtr_get_isGlobal_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_set_isGlobal_Public_Abstract_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_get_colliders_Public_Abstract_Virtual_New_get_List_1_Collider_0;
	}
}
