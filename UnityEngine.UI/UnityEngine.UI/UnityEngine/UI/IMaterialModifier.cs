using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UI
{
	// Token: 0x02000059 RID: 89
	public class IMaterialModifier : Il2CppObjectBase
	{
		// Token: 0x0600062A RID: 1578 RVA: 0x000203B4 File Offset: 0x0001E5B4
		[CallerCount(0)]
		public unsafe virtual Material GetModifiedMaterial(Material baseMaterial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMaterialModifier.NativeMethodInfoPtr_GetModifiedMaterial_Public_Abstract_Virtual_New_Material_Material_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0002042C File Offset: 0x0001E62C
		// Note: this type is marked as 'beforefieldinit'.
		static IMaterialModifier()
		{
			Il2CppClassPointerStore<IMaterialModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "IMaterialModifier");
			IMaterialModifier.NativeMethodInfoPtr_GetModifiedMaterial_Public_Abstract_Virtual_New_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMaterialModifier>.NativeClassPtr, 100664154);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00003366 File Offset: 0x00001566
		public IMaterialModifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeMethodInfoPtr_GetModifiedMaterial_Public_Abstract_Virtual_New_Material_Material_0;
	}
}
