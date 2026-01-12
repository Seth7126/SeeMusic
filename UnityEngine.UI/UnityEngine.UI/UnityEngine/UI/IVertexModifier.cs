using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000086 RID: 134
	public class IVertexModifier : Il2CppObjectBase
	{
		// Token: 0x06000988 RID: 2440 RVA: 0x00031408 File Offset: 0x0002F608
		[CallerCount(0)]
		public unsafe virtual void ModifyVertices(List<UIVertex> verts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(verts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVertexModifier.NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0003146C File Offset: 0x0002F66C
		// Note: this type is marked as 'beforefieldinit'.
		static IVertexModifier()
		{
			Il2CppClassPointerStore<IVertexModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "IVertexModifier");
			IVertexModifier.NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVertexModifier>.NativeClassPtr, 100664619);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00003366 File Offset: 0x00001566
		public IVertexModifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr_ModifyVertices_Public_Abstract_Virtual_New_Void_List_1_UIVertex_0;
	}
}
